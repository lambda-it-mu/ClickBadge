using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

// Stored inside the encrypted profile only. Scope + Id remain the keyed
// recognizer. The comparison tag allows independent profiles to be joined
// without writing the recognized text (except explicit literal searches).
sealed class ProfileRule {
    public readonly string Scope,Id,Kind,Tag,Term,Value;
    internal bool MatchCase {get{return OcrReport.IsExact(Kind);}}
    internal bool WholeWord {get{return OcrReport.IsWhole(Kind);}}
    public string Address {get{return Scope+Id;}}
    public ProfileRule(string scope,string id,string kind,string tag,string term,string value){
        Scope=scope;Id=id;Kind=kind;Tag=tag;Term=term;Value=value;
    }
    public static string CompareTag(string canonical){
        using(var hash=SHA256.Create())
            return Convert.ToBase64String(hash.ComputeHash(Encoding.UTF8.GetBytes("CaptureGuide.OCR.rule.v2\0"+canonical)));
    }
    public ProfileRule Identified(string kind,string canonical){
        return new ProfileRule(Scope,Id,kind,CompareTag(canonical),Term,Value);
    }
    public ProfileRule WithValue(string specified){
        return new ProfileRule(Scope,Id,Kind,Tag,Term,specified);
    }
}

sealed class OcrProfile {
    const int Version=2, LocalVersion=3, CaseExchange=4, CaseLocal=5, WholeExchange=6, WholeLocal=7, LanguageExchange=8, LanguageLocal=9, MaxRules=20000, MaxBytes=16*1024*1024;
    static readonly byte[] Purpose=Encoding.UTF8.GetBytes("CaptureGuide.OCR.profile.v1");
    readonly byte[] secret;
    readonly Dictionary<string,ProfileRule> rules=new Dictionary<string,ProfileRule>();
    readonly Dictionary<string,byte[]> scopes=new Dictionary<string,byte[]>();
    public readonly string Name;
    internal string Recognition {get;private set;}
    static string ValidateLanguage(string tag){
        if(tag==null||OcrLanguage.Same(tag,OcrLanguage.Auto)||tag.Length>85||tag!=""&&!Regex.IsMatch(tag,@"\A[A-Za-z]{2,8}(?:-[a-zA-Z0-9]{1,8})*\z"))
            throw new InvalidDataException();
        return tag;
    }
    // The local identity belongs to this copy, not its name, rules or export.
    internal string LocalToken {get;private set;}
    internal bool LegacyStorage {get;private set;}
    public readonly Guid Revision=Guid.NewGuid();
    public int Count {get{return rules.Count;}}
    // Stable across rule edits, unlike Revision. Never persist the profile key in preferences.
    internal string PreferenceTag {get{return Id(secret,"CaptureGuide.OCR.default.v1");}}
    public IEnumerable<ProfileRule> Rules {get{return rules.Values;}}
    public IEnumerable<string> Aliases {get{return Rules.Select(r=>r.Value);}}
    public IEnumerable<string> Terms {get{return Rules.Where(r=>r.Term.Length!=0).GroupBy(r=>OcrReport.CustomKey(r.Term,r.MatchCase,r.WholeWord)).Select(g=>g.First().Term);}}
    OcrProfile(string name,byte[] key){
        Name=name;secret=key;Recognition="";
        LocalToken=SourceLink.Token(Guid.NewGuid().ToString("N"));
    }
    static string Id(byte[] scope,string key){
        using(var mac=new HMACSHA256(scope))
            return Convert.ToBase64String(mac.ComputeHash(Encoding.UTF8.GetBytes(key)));
    }
    void Add(ProfileRule rule){
        if(!scopes.ContainsKey(rule.Scope))scopes.Add(rule.Scope,Convert.FromBase64String(rule.Scope));
        rules.Add(rule.Address,rule);
        if(Count>MaxRules||scopes.Count>256)throw new InvalidDataException(I18n.T("Profil trop volumineux."));
    }
    public IEnumerable<ProfileRule> Matches(OcrGroup group){
        foreach(var scope in scopes){
            ProfileRule rule;
            if(rules.TryGetValue(scope.Key+Id(scope.Value,group.Key),out rule))yield return rule;
        }
    }
    public bool TryMatch(OcrGroup group,out string text){
        var choices=Matches(group).Select(r=>r.Value).Distinct(StringComparer.Ordinal).ToArray();
        text=choices.Length==0?null:choices.Length==1?choices[0]:"";
        return choices.Length!=0;
    }
    internal ProfileRule NewRule(OcrGroup source,string value){
        return new ProfileRule(Convert.ToBase64String(secret),Id(secret,source.Key),source.Kind,
            ProfileRule.CompareTag(source.Key),OcrReport.IsLiteral(source.Kind)?source.Original:"",value);
    }
    internal OcrProfile Edited(IEnumerable<ProfileRule> items,string name=null,string recognition=null){
        var result=new OcrProfile(name??Name,secret){Recognition=ValidateLanguage(recognition??Recognition)};
        if(name==null)result.LocalToken=LocalToken; // Explicit name means a new duplicate.
        foreach(var rule in items)result.Add(rule);
        return result;
    }
    public static OcrProfile FromRules(string name,IEnumerable<ProfileRule> items,string recognition=""){
        var key=new byte[32];
        using(var rng=RandomNumberGenerator.Create())rng.GetBytes(key);
        var profile=new OcrProfile(name,key){Recognition=ValidateLanguage(recognition)};
        foreach(var item in items)profile.Add(item);
        return profile;
    }
    public static OcrProfile Collect(string name,OcrProfile previous,IEnumerable<OcrGroup> groups){
        byte[] key=new byte[32];
        if(previous==null){using(var rng=RandomNumberGenerator.Create())rng.GetBytes(key);}
        else Array.Copy(previous.secret,key,key.Length);
        var result=new OcrProfile(name,key);
        if(previous!=null){result.LocalToken=previous.LocalToken;result.Recognition=previous.Recognition;}
        var keep=previous==null?new Dictionary<string,ProfileRule>():previous.Rules.ToDictionary(r=>r.Address);
        foreach(var group in groups){
            var existing=previous==null?new ProfileRule[0]:previous.Matches(group).ToArray();
            foreach(var old in existing)keep.Remove(old.Address);
            if(!group.Enabled)continue;
            if(group.PendingChoice)throw new InvalidOperationException(I18n.T("Choisissez une valeur pour chaque conflit."));
            var scope=existing.Length>0?existing[0].Scope:Convert.ToBase64String(key);
            var id=existing.Length>0?existing[0].Id:Id(key,group.Key);
            var rule=new ProfileRule(scope,id,group.Kind,ProfileRule.CompareTag(group.Key),
                OcrReport.IsLiteral(group.Kind)?group.Original:"",group.Substitute);
            keep[rule.Address]=rule;
        }
        foreach(var rule in keep.Values)result.Add(rule);
        if(result.Count<1)throw new InvalidDataException();
        return result;
    }
    // Use the earliest format that represents all rules and the optional recognition language.
    // Only local files carry the stable token. Older readers must reject unsupported rules.
    internal byte[] Serialize(bool local=false){
        using(var data=new MemoryStream())
        using(var writer=new BinaryWriter(data,Encoding.UTF8)){
            try{
                bool exact=Rules.Any(r=>r.MatchCase);
                writer.Write(Recognition!=""?(local?LanguageLocal:LanguageExchange):Rules.Any(r=>r.WholeWord)?(local?WholeLocal:WholeExchange):exact?(local?CaseLocal:CaseExchange):(local?LocalVersion:Version));
                writer.Write(Revision.ToByteArray());writer.Write(secret);
                if(local)writer.Write(Convert.FromBase64String(LocalToken));
                if(Recognition!="")writer.Write(Recognition);
                writer.Write(Count);
                foreach(var rule in Rules){
                    writer.Write(rule.Id);writer.Write(rule.Value);writer.Write(rule.Term);
                    writer.Write(rule.Scope);writer.Write(rule.Kind);writer.Write(rule.Tag);
                }
                writer.Flush();
                if(data.Length>MaxBytes)throw new InvalidDataException();
                return data.ToArray();
            }finally{Array.Clear(data.GetBuffer(),0,(int)data.Length);}
        }
    }
    public byte[] Encode(){
        var plain=Serialize(true);
        try{
            byte[] blob=ProtectedData.Protect(plain,Purpose,DataProtectionScope.CurrentUser);
            if(blob.Length>MaxBytes)throw new InvalidDataException();
            return blob;
        }finally{Array.Clear(plain,0,plain.Length);}
    }
    public static OcrProfile Read(string name,string path){
        if(new FileInfo(path).Length>MaxBytes)throw new InvalidDataException();
        var plain=ProtectedData.Unprotect(File.ReadAllBytes(path),Purpose,DataProtectionScope.CurrentUser);
        try{return Parse(name,plain,false);}
        finally{Array.Clear(plain,0,plain.Length);}
    }
    internal static OcrProfile Parse(string name,byte[] plain,bool imported){
        if(plain.Length>MaxBytes)throw new InvalidDataException();
            using(var data=new MemoryStream(plain,false))
            using(var reader=new BinaryReader(data,new UTF8Encoding(false,true))){
                int version=reader.ReadInt32();
                bool hasLanguage=version==LanguageLocal||version==LanguageExchange;
                bool wholeFormat=hasLanguage||version==WholeExchange||version==WholeLocal;
                bool hasToken=version==LanguageLocal||version==WholeLocal||version==LocalVersion||version==CaseLocal;
                bool caseFormat=wholeFormat||version==CaseLocal||version==CaseExchange;
                if(version!=1&&version!=Version&&version!=CaseExchange&&version!=WholeExchange&&version!=LanguageExchange&&!(hasToken&&!imported))throw new InvalidDataException();
                var revision=new Guid(reader.ReadBytes(16));
                var key=reader.ReadBytes(32);
                var token=hasToken?reader.ReadBytes(32):null;
                if(token!=null&&token.Length!=32)throw new InvalidDataException();
                string language=hasLanguage?ValidateLanguage(reader.ReadString()):"";
                if(hasLanguage&&language=="")throw new InvalidDataException();
                int count=reader.ReadInt32();
                if(key.Length!=32||count<0||(count==0&&(imported||version==1))||count>MaxRules)throw new InvalidDataException();
                var profile=new OcrProfile(name,key,imported?Guid.NewGuid():revision){Recognition=language};
                if(!imported){
                    // A profile without a stored token uses the uppercase name as its identity source.
                    profile.LegacyStorage=token==null;
                    profile.LocalToken=token==null?SourceLink.Token(name.ToUpperInvariant()):Convert.ToBase64String(token);
                }
                for(int i=0;i<count;i++){
                    string id=reader.ReadString(),value=reader.ReadString(),term=reader.ReadString();
                    if(id.Length!=44||Convert.FromBase64String(id).Length!=32||value.Length>512||term.Length>4096||term.Contains(";"))
                        throw new InvalidDataException();
                    if(imported&&(value.Any(Char.IsControl)||term.Any(Char.IsControl)))throw new InvalidDataException();
                    string scope=version==1?Convert.ToBase64String(key):reader.ReadString();
                    string kind=version==1?"Ancienne règle":reader.ReadString();
                    string tag=version==1?"":reader.ReadString();
                    if(scope.Length!=44||Convert.FromBase64String(scope).Length!=32||
                        kind.Length>40||kind.Any(Char.IsControl)||(tag!=""&&(tag.Length!=44||Convert.FromBase64String(tag).Length!=32)))
                        throw new InvalidDataException();
                    var rule=new ProfileRule(scope,id,kind,tag,term,value);
                    if(rule.WholeWord&&(!wholeFormat||String.IsNullOrWhiteSpace(term)))throw new InvalidDataException();
                    if(rule.MatchCase&&(!caseFormat||String.IsNullOrWhiteSpace(term)))throw new InvalidDataException();
                    if(term.Length>0){
                        string canonical=OcrReport.CustomKey(term,rule.MatchCase,rule.WholeWord);
                        if(Id(Convert.FromBase64String(scope),canonical)!=id)throw new InvalidDataException();
                        rule=rule.Identified(OcrReport.LiteralType(rule.MatchCase,rule.WholeWord),canonical);
                    }
                    profile.Add(rule);
                }
                if(data.Position!=data.Length)throw new InvalidDataException();
                return profile;
            }
    }
    OcrProfile(string name,byte[] key,Guid revision):this(name,key){Revision=revision;}
}

sealed partial class ProfileStore {
    const string Extension=".cgocr";
    readonly string folder;
    public ProfileStore():this(Path.Combine(LocalPreference.Folder,"ProfilsOCR")){}
    internal ProfileStore(string directory){folder=Path.GetFullPath(directory);}
    // The reserved name is part of the original profile format.
    internal static bool ReservedName(string name){
        return String.Equals(name,"Sans profil",StringComparison.OrdinalIgnoreCase);
    }
    internal static bool ValidName(string name){
        return !String.IsNullOrWhiteSpace(name)&&name.Length<=64&&name==name.Trim()&&
            Regex.IsMatch(name,@"\A[\p{L}\p{N}][\p{L}\p{N} _-]*\z")&&
            !Regex.IsMatch(name,@"^(CON|PRN|AUX|NUL|COM\d|LPT\d)$",RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);
    }
    string PathFor(string name){
        if(!ValidName(name))throw new ArgumentException();
        return Path.Combine(folder,name+Extension);
    }
    public string[] Names(){
        if(!Directory.Exists(folder))return new string[0];
        return Directory.GetFiles(folder,"*"+Extension).Select(path=>Path.GetFileNameWithoutExtension(path))
            .Where(ValidName).OrderBy(n=>n,StringComparer.CurrentCultureIgnoreCase).ToArray();
    }
    public OcrProfile Load(string name){
        string path=PathFor(name);
        if((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw new IOException();
        return OcrProfile.Read(name,path);
    }
    string DefaultPath {get{return Path.Combine(folder,"default.dat");}}
    static readonly byte[] DefaultPurpose=Encoding.UTF8.GetBytes("CaptureGuide.OCR.default.v1");
    // Local to the Windows account. No preference travels in an exported profile.
    string[] ReadPreference(){
        var file=new FileInfo(DefaultPath);
        if(!file.Exists)return null;
        if(file.Length>4096||(file.Attributes&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException();
        var bytes=ProtectedData.Unprotect(File.ReadAllBytes(file.FullName),DefaultPurpose,DataProtectionScope.CurrentUser);
        var parts=Encoding.UTF8.GetString(bytes).Split('\n');
        if(parts.Length!=2||!ValidName(parts[0])||parts[1].Length!=44)throw new InvalidDataException();
        return parts;
    }
    public OcrProfile LoadDefault(){
        var parts=ReadPreference();
        if(parts==null)return null;
        var profile=Load(parts[0]);
        if(profile.PreferenceTag!=parts[1])throw new InvalidDataException();
        return profile;
    }
    void WritePreference(string name,string tag){
        var blob=ProtectedData.Protect(Encoding.UTF8.GetBytes(name+"\n"+tag),DefaultPurpose,DataProtectionScope.CurrentUser);
        WriteLocal(DefaultPath,blob);
    }
    void WriteLocal(string target,byte[] blob){
        string temporary=Path.Combine(folder,Guid.NewGuid().ToString("N")+".tmp");
        try{
            using(var file=new FileStream(temporary,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
                file.Write(blob,0,blob.Length);file.Flush(true);
            }
            if(File.Exists(target))File.Replace(temporary,target,null);
            else File.Move(temporary,target);
        }finally{if(File.Exists(temporary))File.Delete(temporary);}
    }
    public void SetDefault(OcrProfile profile){
        if(profile==null&&!Directory.Exists(folder))return;
        using(var gate=new FileStream(Path.Combine(folder,".lock"),FileMode.OpenOrCreate,FileAccess.Write,FileShare.None)){
            if(profile==null){File.Delete(DefaultPath);return;}
            CheckCurrent(profile);
            WritePreference(profile.Name,profile.PreferenceTag);
        }
    }
    bool IsDefault(OcrProfile profile){
        try{
            var parts=ReadPreference();
            return parts!=null&&parts[0]==profile.Name&&parts[1]==profile.PreferenceTag;
        }catch(CryptographicException){return false;}
        catch(InvalidDataException){return false;}
    }
    public OcrProfile Save(string name,OcrProfile previous,IEnumerable<OcrGroup> groups,string recognition=""){
        if(previous!=null&&previous.Name!=name)throw new ArgumentException();
        var result=OcrProfile.Collect(name,previous,groups);
        if(previous==null&&recognition!="")result=result.Edited(result.Rules,null,recognition);
        return Store(result,previous);
    }
    public OcrProfile Import(string path,string password,string name){
        if(!ValidName(name)||ProfileStore.ReservedName(name))throw new ArgumentException();
        return Store(ProfileExchange.Open(path,password,name),null);
    }
    internal OcrProfile SaveRules(OcrProfile draft,OcrProfile previous){
        if(!ValidName(draft.Name)||ProfileStore.ReservedName(draft.Name)||
            (previous!=null&&previous.Name!=draft.Name)||(previous==null&&draft.Count==0))throw new ArgumentException();
        return Store(draft,previous);
    }
    public OcrProfile SaveMerge(string name,MergePlan plan){
        if(!ValidName(name)||ProfileStore.ReservedName(name))throw new ArgumentException();
        return Store(plan.Build(name),null,plan);
    }
    void CheckCurrent(OcrProfile profile){
        // A case-only rename also invalidates the old selection on Windows.
        if(!Names().Contains(profile.Name,StringComparer.Ordinal)||Load(profile.Name).Revision!=profile.Revision)
            throw new IOException(I18n.T("Le profil a changé. Rechargez la liste."));
    }
    internal static bool Available(string name,string[] names,string renaming=null){
        return ValidName(name)&&!ProfileStore.ReservedName(name)&&name!=renaming&&
            !names.Any(n=>n!=renaming&&String.Equals(n,name,StringComparison.OrdinalIgnoreCase));
    }
    public void Rename(OcrProfile profile,string name){
        using(var gate=new FileStream(Path.Combine(folder,".lock"),FileMode.OpenOrCreate,FileAccess.Write,FileShare.None)){
            CheckCurrent(profile);
            if(!Available(name,Names(),profile.Name))throw new ArgumentException();
            // Persist the name-derived identity before moving the file so session links remain valid.
            if(profile.LegacyStorage)WriteLocal(PathFor(profile.Name),profile.Encode());
            bool selected=IsDefault(profile);
            ChangeLinkedProfile(profile,name,()=>{
                File.Move(PathFor(profile.Name),PathFor(name));
                if(selected){
                    try{WritePreference(name,profile.PreferenceTag);}
                    catch{File.Move(PathFor(name),PathFor(profile.Name));throw;}
                }
            });
        }
    }
    public OcrProfile Duplicate(OcrProfile profile,string name){
        if(!ValidName(name))throw new ArgumentException();
        return Store(profile.Edited(profile.Rules,name),null,null,profile);
    }
    OcrProfile Store(OcrProfile profile,OcrProfile previous,MergePlan plan=null,OcrProfile copySource=null){
        string name=profile.Name,target=PathFor(name);
        var blob=profile.Encode();
        Directory.CreateDirectory(folder);
        string temporary=Path.Combine(folder,Guid.NewGuid().ToString("N")+".tmp");
        // Serialize competing instances and check the revision before replacing.
        using(var gate=new FileStream(Path.Combine(folder,".lock"),FileMode.OpenOrCreate,FileAccess.Write,FileShare.None)){
            if(previous!=null)CheckCurrent(previous);
            if(copySource!=null){
                CheckCurrent(copySource);
                if(!Available(name,Names()))throw new ArgumentException();
            }
            if(plan!=null){
                CheckCurrent(plan.Local);
                if(plan.OtherLocal)CheckCurrent(plan.Incoming);
            }
            try{
                using(var file=new FileStream(temporary,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
                    file.Write(blob,0,blob.Length);file.Flush(true);
                }
                if(previous==null)File.Move(temporary,target);
                else File.Replace(temporary,target,null);
                return profile;
            }finally{if(File.Exists(temporary))File.Delete(temporary);}
        }
    }
    public void Delete(OcrProfile profile){
        using(var gate=new FileStream(Path.Combine(folder,".lock"),FileMode.OpenOrCreate,FileAccess.Write,FileShare.None)){
            CheckCurrent(profile);
            bool selected=IsDefault(profile);
            ChangeLinkedProfile(profile,null,()=>{
                if(selected)File.Delete(DefaultPath);
                try{File.Delete(PathFor(profile.Name));}
                catch{if(selected)WritePreference(profile.Name,profile.PreferenceTag);throw;}
            });
        }
    }
}
