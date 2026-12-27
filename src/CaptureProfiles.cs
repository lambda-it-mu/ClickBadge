using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Security.Cryptography;

// One override per CSV row. Empty follows the source, "-" explicitly opts out.
// A local token distinguishes copies even when their rules share a preference tag.
static class CaptureProfiles {
    internal const string FileName="Profils.cgsel",None="-";
    static readonly byte[] Purpose=Encoding.UTF8.GetBytes("CaptureGuide.capture.profiles.v1");
    internal static string Key(OcrProfile profile){
        return profile==null?None:profile.LocalToken+profile.PreferenceTag;
    }
    static string CsvToken(string folder){
        using(var file=File.OpenRead(Path.Combine(folder,"Etapes.csv")))
        using(var sha=SHA256.Create())return Convert.ToBase64String(sha.ComputeHash(file));
    }
    internal static string[] Read(string folder,int count){
        var file=new FileInfo(Path.Combine(folder,FileName));
        if(!file.Exists)return null;
        if(file.Length>4096L+90L*count||(file.Attributes&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException();
        var plain=ProtectedData.Unprotect(File.ReadAllBytes(file.FullName),Purpose,DataProtectionScope.CurrentUser);
        var lines=Encoding.ASCII.GetString(plain).Split('\n');
        if(lines.Length!=count+1||lines[0]!=CsvToken(folder))throw new InvalidDataException();
        var ids=lines.Skip(1).ToArray();
        foreach(var id in ids){
            if(id!=""&&id!=None&&(id.Length!=88||Convert.FromBase64String(id.Substring(0,44)).Length!=32||
                Convert.FromBase64String(id.Substring(44)).Length!=32))throw new InvalidDataException();
        }
        return ids;
    }
    // Called only inside the new staging directory, after the output CSV has been closed.
    internal static void Save(string stage,string[] ids){
        if(!ids.Any(id=>id!=""))return;
        var plain=Encoding.ASCII.GetBytes(CsvToken(stage)+"\n"+String.Join("\n",ids));
        var blob=ProtectedData.Protect(plain,Purpose,DataProtectionScope.CurrentUser);
        using(var stream=new FileStream(Path.Combine(stage,FileName),FileMode.CreateNew,FileAccess.Write,FileShare.None))
            stream.Write(blob,0,blob.Length);
    }
    internal static PageProfile[] Resolve(ProfileStore store,PageProfile[] automatic,string[] ids){
        if(ids.Length!=automatic.Length)throw new ArgumentException();
        var result=(PageProfile[])automatic.Clone();
        if(!ids.Any(id=>id!=""))return result;
        var wanted=new HashSet<string>(ids.Where(id=>id!=""&&id!=None));
        var known=new Dictionary<string,OcrProfile>();
        // One scan per batch. Do not guess by name or by shared rule keys.
        // If a file was copied outside the manager, duplicate IDs are ambiguous.
        if(wanted.Count!=0)foreach(string name in store.Names()){
            OcrProfile profile;
            try{profile=store.Load(name);}
            catch(IOException){continue;}
            catch(UnauthorizedAccessException){continue;}
            catch(CryptographicException){continue;}
            catch(InvalidDataException){continue;}
            catch(FormatException){continue;}
            catch(ArgumentException){continue;}
            string key=Key(profile);
            if(wanted.Contains(key))known[key]=known.ContainsKey(key)?null:profile;
        }
        var none=new PageProfile(null,I18n.T("Manuel"));
        for(int i=0;i<ids.Length;i++){
            string id=ids[i];
            if(id=="")continue;
            if(id==None){result[i]=none;continue;}
            OcrProfile profile;
            result[i]=known.TryGetValue(id,out profile)&&profile!=null?new PageProfile(profile,I18n.T("Manuel")):
                new PageProfile(automatic[i].Profile,automatic[i].Reason,I18n.T("Profil manuel indisponible"));
        }
        return result;
    }
}
