using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using System.Collections.Generic;
using System.Text.RegularExpressions;

// Exact keys. Never match against titles, URL suffixes or arbitrary page text.
sealed class SourceLink {
    public readonly string Key,Name,Tag;
    public bool Web {get{return Key.StartsWith("web:",StringComparison.Ordinal);}}
    public string Target {get{return Key.Substring(4);}}
    public SourceLink(string key,string name,string tag){Key=key;Name=name;Tag=tag;}
    public static string App(string raw){
        string value=(raw??"").Trim().ToLowerInvariant();
        if(value.EndsWith(".exe",StringComparison.Ordinal))value=value.Substring(0,value.Length-4);
        if(value.Length==0||value.Length>250||value!=value.Trim()||value.EndsWith(".")||
            value.IndexOfAny(Path.GetInvalidFileNameChars())>=0||value.Any(Char.IsControl))return null;
        return "app:"+value+".exe";
    }
    public static string Site(string raw){
        string value=(raw??"").Trim();
        if(value.Length==0||value.Length>8192||value.Contains("\\")||value.Any(Char.IsControl))return null;
        if(!value.Contains("://"))value="https://"+value;
        Uri uri;
        if(!Uri.TryCreate(value,UriKind.Absolute,out uri)||(uri.Scheme!="https"&&uri.Scheme!="http")||uri.UserInfo!=""||
            (uri.HostNameType!=UriHostNameType.Dns&&uri.HostNameType!=UriHostNameType.IPv4&&uri.HostNameType!=UriHostNameType.IPv6))return null;
        try{
            string host=uri.IdnHost.ToLowerInvariant().TrimEnd('.');
            if(uri.HostNameType==UriHostNameType.IPv6){
                System.Net.IPAddress ip;
                if(host.Contains("%")||!System.Net.IPAddress.TryParse(host.Trim('[',']'),out ip))return null;
                return "web:["+ip+"]";
            }
            if(host.Length>253||host.Split('.').Any(p=>p.Length==0||p.Length>63||!Regex.IsMatch(p,@"^[a-z0-9](?:[a-z0-9-]*[a-z0-9])?$")))return null;
            return "web:"+host;
        }catch(UriFormatException){return null;}
    }
    public static string Token(string key){
        if(key==null)return "";
        using(var hash=SHA256.Create())return Convert.ToBase64String(hash.ComputeHash(Encoding.UTF8.GetBytes(key)));
    }
}

sealed partial class ProfileStore {
    string LinkPath {get{return Path.Combine(folder,"associations.dat");}}
    static readonly byte[] LinkPurpose=Encoding.UTF8.GetBytes("CaptureGuide.OCR.links.v1");
    internal SourceLink[] Links(){
        var file=new FileInfo(LinkPath);
        if(!file.Exists)return new SourceLink[0];
        if(file.Length>1024*1024||(file.Attributes&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException();
        var data=ProtectedData.Unprotect(File.ReadAllBytes(LinkPath),LinkPurpose,DataProtectionScope.CurrentUser);
        var links=new List<SourceLink>();
        foreach(string row in Encoding.UTF8.GetString(data).Split('\n')){
            string[] parts=row.Split('\t');
            if(parts.Length!=3||!ValidName(parts[1])||parts[2].Length!=44)throw new InvalidDataException();
            links.Add(new SourceLink(parts[0],parts[1],parts[2]));
        }
        return links.ToArray();
    }
    void WriteLinks(SourceLink[] links){
        if(links.Length==0){File.Delete(LinkPath);return;}
        string rows=String.Join("\n",links.Select(x=>x.Key+"\t"+x.Name+"\t"+x.Tag));
        var blob=ProtectedData.Protect(Encoding.UTF8.GetBytes(rows),LinkPurpose,DataProtectionScope.CurrentUser);
        if(blob.Length>1024*1024)throw new InvalidDataException();
        WriteLocal(LinkPath,blob);
    }
    internal void UpdateLink(string key,SourceLink expected,OcrProfile profile){
        if(key==null||key.Length<5||key!=(key.StartsWith("web:",StringComparison.Ordinal)?
            SourceLink.Site(key.Substring(4)):SourceLink.App(key.Substring(4))))throw new ArgumentException();
        using(var gate=new FileStream(Path.Combine(folder,".lock"),FileMode.OpenOrCreate,FileAccess.Write,FileShare.None)){
            var links=Links().ToList();
            var existing=links.SingleOrDefault(x=>x.Key==key);
            if(expected==null?existing!=null:existing==null||expected.Key!=key||existing.Name!=expected.Name||existing.Tag!=expected.Tag)
                throw new IOException(I18n.T("Association modifiée dans une autre fenêtre."));
            if(existing!=null)links.Remove(existing);
            if(profile!=null){
                CheckCurrent(profile);
                links.Add(new SourceLink(key,profile.Name,profile.PreferenceTag));
            }
            WriteLinks(links.ToArray());
        }
    }
    // Called with the profile lock held. Restore the list if the file operation fails.
    void ChangeLinkedProfile(OcrProfile profile,string name,Action operation){
        var before=Links();
        if(!before.Any(x=>x.Name==profile.Name)){operation();return;}
        var after=before.Where(x=>x.Name!=profile.Name).ToList();
        if(name!=null)after.AddRange(before.Where(x=>x.Name==profile.Name&&x.Tag==profile.PreferenceTag)
            .Select(x=>new SourceLink(x.Key,name,x.Tag)));
        WriteLinks(after.ToArray());
        try{operation();}catch{WriteLinks(before);throw;}
    }
    // Resolve each distinct recorded site once, using one snapshot of the associations.
    internal PageProfile[] SelectPages(SessionSource source,int count){
        if(source==null){
            var single=LoadDefault();
            return Enumerable.Repeat(new PageProfile(single,single==null?I18n.T("Sans profil"):I18n.T("Profil par défaut")),count).ToArray();
        }
        var links=Links().ToDictionary(x=>SourceLink.Token(x.Key));
        var loaded=new Dictionary<string,OcrProfile>();
        SourceLink app;
        links.TryGetValue(source.Application,out app);
        if(app!=null&&app.Web)app=null;
        var fallback=new Lazy<OcrProfile>(LoadDefault);
        var resolved=new Dictionary<string,PageProfile>();
        var pages=new PageProfile[count];
        for(int i=0;i<count;i++){
            string token=source.SiteAt(i);
            PageProfile choice;
            if(!resolved.TryGetValue(token,out choice)){
                SourceLink site;
                links.TryGetValue(token,out site);
                if(site!=null&&!site.Web)site=null;
                string warning=token=="?"?I18n.T("Site non identifié"):token!=""&&site==null?I18n.T("Site dissocié"):"";
                choice=null;
                foreach(var link in new[]{site,app}){
                    if(link==null)continue;
                    OcrProfile profile;
                    if(!loaded.TryGetValue(link.Name,out profile)){
                        try{profile=Load(link.Name);}catch(Exception){profile=null;}
                        loaded.Add(link.Name,profile);
                    }
                    if(profile!=null&&profile.PreferenceTag==link.Tag){
                        choice=new PageProfile(profile,link.Web?I18n.T("Site associé"):I18n.T("Application associée"),warning);
                        break;
                    }
                    warning=I18n.T("Association indisponible");
                }
                if(choice==null){
                    OcrProfile profile;
                    try{profile=fallback.Value;}catch(Exception){profile=null;warning=I18n.T("Profil par défaut indisponible");}
                    choice=new PageProfile(profile,profile==null?I18n.T("Sans profil"):I18n.T("Profil par défaut"),warning);
                }
                resolved.Add(token,choice);
            }
            pages[i]=choice;
        }
        return pages;
    }
}

sealed class PageProfile {
    internal readonly OcrProfile Profile;
    internal readonly string Reason,Warning;
    internal string Name {get{return Profile==null?I18n.T("Sans profil"):Profile.Name;}}
    internal PageProfile(OcrProfile profile,string reason,string warning=""){
        Profile=profile;Reason=reason;Warning=warning;
    }
}

// One opaque token per captured step. No URL, window title, executable path or profile name.
sealed class SessionSource {
    internal const string FileName="Source.cgsrc";
    static readonly byte[] Purpose=Encoding.UTF8.GetBytes("CaptureGuide.capture.source.v1");
    internal readonly string Application;
    readonly List<string> sites=new List<string>();
    internal string SiteAt(int index){return sites[index];}
    internal bool Mixed {get{return sites.Any(x=>x!=sites[0]);}}
    internal SessionSource(string application){Application=application;}
    internal void Add(string site){sites.Add(site??"?");}
    internal void Save(string folder,bool[] keep=null){
        string plain=Application+"\n"+String.Join("\n",sites.Where((s,i)=>keep==null||keep[i]));
        byte[] blob=ProtectedData.Protect(Encoding.UTF8.GetBytes(plain),Purpose,DataProtectionScope.CurrentUser);
        string dest=Path.Combine(folder,FileName);
        string temp=Path.Combine(folder,Guid.NewGuid().ToString("N")+".tmp");
        try{
            using(var output=new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None))output.Write(blob,0,blob.Length);
            if(File.Exists(dest))File.Replace(temp,dest,null);else File.Move(temp,dest);
        }finally{if(File.Exists(temp))File.Delete(temp);}
    }
    internal static SessionSource Read(string folder,int count){
        var file=new FileInfo(Path.Combine(folder,FileName));
        if(!file.Exists)return null;
        if(file.Length>4096L+48L*count||(file.Attributes&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException();
        var blob=ProtectedData.Unprotect(File.ReadAllBytes(file.FullName),Purpose,DataProtectionScope.CurrentUser);
        string[] fields=Encoding.UTF8.GetString(blob).Split('\n');
        if(fields.Length!=count+1||fields[0].Length!=44||Convert.FromBase64String(fields[0]).Length!=32)throw new InvalidDataException();
        var source=new SessionSource(fields[0]);
        foreach(string field in fields.Skip(1)){
            if(field!=""&&field!="?"&&(field.Length!=44||Convert.FromBase64String(field).Length!=32))throw new InvalidDataException();
            source.Add(field);
        }
        return source;
    }
}
