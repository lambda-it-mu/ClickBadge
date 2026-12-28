using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

sealed class OcrHit {
    public readonly int Index;
    public readonly Rectangle Bounds;
    public OcrHit(int index,Rectangle bounds){Index=index;Bounds=bounds;}
}

sealed class OcrGroup {
    public readonly string Kind,Original,Key;
    // Keep Key unchanged for profile lookups. Scope edits to the effective profile.
    internal OcrProfile Profile;
    internal string RowKey {get{return (Profile==null?"":Profile.Name)+"\0"+Key;}}
    public string Substitute;
    public bool Enabled=true;
    public bool Conflict;
    public string[] Choices;
    public bool PendingChoice;
    public readonly List<OcrHit> Hits=new List<OcrHit>();
    public OcrGroup(string kind,string original,string key){
        Kind=kind;Original=original;Key=key;
    }
}

sealed class OcrReport {
    const string Email="E-mail",Address="IPv4",Account="Identifiant",Code="Code possible",Phone="Téléphone";
    internal const string Custom="Texte recherché",Exact="Texte (Aa)",Whole="Mot entier",WholeExact="Mot entier (Aa)";
    internal static bool IsWhole(string kind){return kind==Whole||kind==WholeExact;}
    internal static bool IsExact(string kind){return kind==Exact||kind==WholeExact;}
    internal static string LiteralType(bool matchCase,bool wholeWord){
        return wholeWord?(matchCase?WholeExact:Whole):(matchCase?Exact:Custom);
    }
    internal static bool IsLiteral(string kind){return kind==Custom||kind==Exact||IsWhole(kind);}
    readonly Size[] sizes;
    readonly List<ReadLine>[] pages;
    public List<OcrGroup> Groups {get;private set;}
    public int Empty {get{return pages.Count(p=>p!=null&&p.Count==0);}}
    public int Scanned {get{return pages.Count(p=>p!=null);}}
    public string Language {get;private set;}
    public bool LanguageFallback {get;private set;}
    public OcrReport(int count){
        requests=new string[count];languages=new string[count];fallbacks=new bool[count];
        pages=new List<ReadLine>[count];sizes=new Size[count];Groups=new List<OcrGroup>();
    }
    internal void SetPage(int index,Size size,List<ReadLine> lines){sizes[index]=size;pages[index]=lines;}
    readonly string[] requests,languages;
    readonly bool[] fallbacks;
    internal string LanguageAt(int index){return languages[index];}
    internal bool FallbackAt(int index){return fallbacks[index];}
    public async Task Scan(CaptureSession session,CancellationToken cancel,Action<int,int> progress){
        await Recognize(session,null,null,cancel,progress);
        Find("");
    }
    static string Request(PageProfile[] choices,int i){
        return choices==null||choices[i].Profile==null?"":choices[i].Profile.Recognition;
    }
    // A replacement report shares immutable transcripts until an engine change requires a new read.
    internal Task<OcrReport> ForProfiles(CaptureSession session,PageProfile[] choices,CancellationToken cancel,Action<int,int> progress){
        if(choices.Length!=pages.Length)throw new ArgumentException();
        if(!session.Rows.Where((row,i)=>row.Present&&requests[i]!=Request(choices,i)).Any())
            return Task.FromResult(this);
        return Task.Run(async ()=>{
            var next=new OcrReport(pages.Length){Groups=Groups};
            await next.Recognize(session,choices,this,cancel,progress);
            return next;
        },cancel);
    }
    async Task Recognize(CaptureSession session,PageProfile[] choices,OcrReport previous,CancellationToken cancel,Action<int,int> progress){
        string general=OcrLanguage.Load();
        var readers=new Dictionary<string,LocalReader>(StringComparer.OrdinalIgnoreCase);
        int n=0,total=session.Rows.Count(r=>r.Present);
        for(int i=0;i<pages.Length;i++){
            cancel.ThrowIfCancellationRequested();
            var row=session.Rows[i];if(!row.Present)continue;
            string request=requests[i]=Request(choices,i);
            LocalReader reader;
            if(!readers.TryGetValue(request,out reader))
                readers[request]=reader=new LocalReader(request,general);
            languages[i]=reader.Language;fallbacks[i]=reader.Fallback;
            progress(++n,total);
            if(previous!=null&&previous.languages[i]==languages[i]&&previous.pages[i]!=null){
                SetPage(i,previous.sizes[i],previous.pages[i]);continue;
            }
            using(var shot=row.Clean()){
                var lines=await reader.Read(shot.Image,cancel);
                SetPage(i,shot.Image.Size,lines);
            }
        }
        cancel.ThrowIfCancellationRequested();
        Language=String.Join(", ",languages.Where(l=>l!=null).Distinct(StringComparer.OrdinalIgnoreCase));
        LanguageFallback=fallbacks.Any(f=>f);
    }
    static Regex Pattern(string expression,bool matchCase=false){
        return new Regex(expression,(matchCase?RegexOptions.None:RegexOptions.IgnoreCase)|RegexOptions.CultureInvariant,TimeSpan.FromMilliseconds(350));
    }
    static readonly Regex Mail=Pattern(@"(?<![\w.+-])[\w%+-]+(?:\s*\.\s*[\w%+-]+)*\s*@\s*[\w-]+(?:\s*\.\s*[\w-]+)*\s*\.\s*[a-z]{2,24}(?!\w)");
    static readonly Regex Ip=Pattern(@"(?<![\d.])(?:[0-9]{1,3}\s*\.\s*){3}[0-9]{1,3}(?!\d)");
    static readonly Regex User=Pattern(@"(?<!\w)_?\s*\d{5,12}\s*-\s*[a-z][a-z0-9]{1,14}(?!\w)");
    static readonly Regex Telephone=Pattern(@"(?<!\d)(?:\+33\s*(?:\(0\)\s*)?|0)[1-9](?:[ .-]?\d{2}){4}(?!\d)");
    static readonly Regex Recovery=Pattern(@"(?<![\w-])(?:[a-z0-9]{3,8}(?:\s*-\s*[a-z0-9]{3,8}){1,7}|[a-z0-9]{8,32})(?![\w-])");
    static readonly Regex SplitCode=Pattern(@"(?<!\w)(?-i:[A-Z0-9]{4}\s+[A-Z0-9]{4})(?!\w)");
    static readonly Regex Spaces=Pattern(@"\s+");
    static readonly Regex Digits=Pattern(@"\D");
    static bool Valid(string type,string value){
        if(type==Address)return value.Split('.').All(o=>o.Length<=3&&Int32.Parse(o)<=255);
        if(type!=Code)return true;
        string token=value.Replace("-","");
        int digits=token.Count(Char.IsDigit);
        return token.Length>=8&&(digits>=2||digits==1&&token.Any(Char.IsUpper)&&token.Any(Char.IsLower)
            ||(value.Contains("-")&&token.All(c=>Char.IsUpper(c)||Char.IsDigit(c)))
            ||(token.Length>=12&&token.All(c=>Uri.IsHexDigit(c))));
    }
    internal static string CustomKey(string value,bool matchCase=false,bool wholeWord=false){
        string kind=LiteralType(matchCase,wholeWord);
        return MatchKey(kind,Canonical(kind,value));
    }
    static string Canonical(string type,string value){
        if(type==Phone){
            string digits=Digits.Replace(value,"");
            return digits.Substring(digits.Length-9);
        }
        if(IsLiteral(type)){
            string term=Spaces.Replace(value.Trim()," ");
            return IsExact(type)?term:term.ToLowerInvariant();
        }
        string compact=Spaces.Replace(value,"");
        if(type==Account)compact=compact.TrimStart('_');
        return type==Code?compact:compact.ToLowerInvariant();
    }
    static readonly KeyValuePair<string,Regex>[] Detectors={
        new KeyValuePair<string,Regex>(Email,Mail),
        new KeyValuePair<string,Regex>(Address,Ip),
        new KeyValuePair<string,Regex>(Account,User),
        new KeyValuePair<string,Regex>(Phone,Telephone),
        new KeyValuePair<string,Regex>(Code,Recovery),
        new KeyValuePair<string,Regex>(Code,SplitCode)
    };
    static string MatchKey(string kind,string normal){
        return kind+"\n"+(kind==Code?normal.Replace("-",""):normal);
    }
    // Reuse the OCR classifier but require a match for the complete input.
    // A phrase containing an address must not be reduced to the address.
    internal static OcrGroup Manual(string input,bool literal=false,bool matchCase=false,bool wholeWord=false){
        string value=ReadLine.Normalize(input.Trim());
        if(!literal&&!matchCase&&!wholeWord)foreach(var test in Detectors){
            var m=test.Value.Match(value);
            if(!m.Success||m.Index!=0||m.Length!=value.Length)continue;
            string normal=Canonical(test.Key,value);
            if(Valid(test.Key,normal))return new OcrGroup(test.Key,value,MatchKey(test.Key,normal));
        }
        return new OcrGroup(LiteralType(matchCase,wholeWord),value,CustomKey(value,matchCase,wholeWord));
    }
    static string Alias(string type,int n){
        if(type==Email)return "contact."+n.ToString("D2")+"@example.org";
        if(type==Account)return (90000+n).ToString(System.Globalization.CultureInfo.InvariantCulture)+"-asmith";
        if(type==Phone)return "06 XX XX "+(n/100).ToString("D2")+" "+(n%100).ToString("D2");
        if(type==Code)return "DEMO-"+n.ToString("D4")+"-TEST";
        if(type==Address){
            string[] blocks={"192.0.2.","198.51.100.","203.0.113."};
            return n<=762?blocks[(n-1)/254]+((n-1)%254+1):"ip-"+n+".invalid";
        }
        return I18n.T("Exemple ")+n.ToString("D2");
    }
    static List<KeyValuePair<string,Regex>> Patterns(string extra,OcrProfile profile,bool matchCase,bool wholeWord){
        var patterns=new List<KeyValuePair<string,Regex>>();
        var terms=extra.Split(';').Where(t=>!String.IsNullOrWhiteSpace(t))
            .Select(t=>Manual(t,true,matchCase,wholeWord));
        if(profile!=null)terms=terms.Concat(profile.Rules.Where(r=>r.Term.Length!=0)
            .Select(r=>Manual(r.Term,true,r.MatchCase,r.WholeWord)));
        // Longer literals take priority. For identical spans, try the exact spelling first.
        foreach(var term in terms.GroupBy(t=>t.Key).Select(g=>g.First())
                .OrderByDescending(t=>Canonical(t.Kind,t.Original).Length).ThenByDescending(t=>IsExact(t.Kind)).ThenByDescending(t=>IsWhole(t.Kind))){
            string escaped=String.Join(@"\s+",Spaces.Split(term.Original).Select(part=>Regex.Escape(part)));
            if(IsWhole(term.Kind))escaped=@"(?<![\p{L}\p{M}\p{N}\p{Pc}])"+escaped+@"(?![\p{L}\p{M}\p{N}\p{Pc}])";
            patterns.Add(new KeyValuePair<string,Regex>(term.Kind,Pattern(escaped,IsExact(term.Kind))));
        }
        patterns.AddRange(Detectors);
        return patterns;
    }
    public void Find(string extra,OcrProfile profile=null,bool reset=false,bool matchCase=false,bool wholeWord=false){
        FindPages(extra,Enumerable.Repeat(new PageProfile(profile,""),pages.Length).ToArray(),reset,matchCase,wholeWord);
    }
    internal void FindPages(string extra,PageProfile[] selection,bool reset=false,bool matchCase=false,bool wholeWord=false){
        if(selection.Length!=pages.Length)throw new ArgumentException();
        var patternsByProfile=new Dictionary<string,List<KeyValuePair<string,Regex>>>();
        var found=new Dictionary<string,OcrGroup>();
        var next=new List<OcrGroup>();
        for(int i=0;i<pages.Length;i++){
            if(pages[i]==null)continue;
            var profile=selection[i].Profile;
            string scope=profile==null?"":profile.Name;
            List<KeyValuePair<string,Regex>> patterns;
            if(!patternsByProfile.TryGetValue(scope,out patterns)){
                patterns=Patterns(extra,profile,matchCase,wholeWord);
                patternsByProfile.Add(scope,patterns);
            }
            foreach(var line in pages[i]){
                var occupied=new List<Rectangle>();
                foreach(var test in patterns)foreach(Match m in test.Value.Matches(line.Text)){
                    string kind=test.Key,value=m.Value.Trim();
                    string normal=Canonical(kind,value);
                    if(!Valid(kind,normal))continue;
                    var bounds=line.Locate(m.Index,m.Length,sizes[i]);
                    if(bounds.IsEmpty||occupied.Any(r=>r.Contains(bounds)||bounds.Contains(r)))continue;
                    if(kind==Account&&!value.StartsWith("_")){
                        // The OCR engine often discards a leading underscore.
                        bounds=Rectangle.FromLTRB(Math.Max(0,bounds.Left-bounds.Height/2),bounds.Top,bounds.Right,bounds.Bottom);
                    }
                    occupied.Add(bounds);
                    string key=MatchKey(kind,normal);
                    OcrGroup group;
                    if(!found.TryGetValue(scope+"\0"+key,out group)){
                        group=new OcrGroup(kind,value,key){Profile=profile};
                        found.Add(group.RowKey,group);next.Add(group);
                    }
                    group.Hits.Add(new OcrHit(i,bounds));
                }
            }
        }
        var previous=reset?new Dictionary<string,OcrGroup>():Groups.ToDictionary(g=>g.RowKey);
        var originals=new HashSet<string>(next.Select(g=>Spaces.Replace(g.Original,"")),StringComparer.OrdinalIgnoreCase);
        var used=new HashSet<string>(originals,StringComparer.OrdinalIgnoreCase);
        foreach(var profile in selection.Select(p=>p.Profile).Where(p=>p!=null).Distinct())
            foreach(string alias in profile.Aliases)used.Add(Spaces.Replace(alias,""));
        var counters=new Dictionary<string,int>();
        foreach(var group in next){
            OcrGroup old;
            var profile=group.Profile;
            if(previous.TryGetValue(group.RowKey,out old)&&
                (profile==null||old.Profile!=null&&old.Profile.Revision==profile.Revision)){
                group.Substitute=old.Substitute;group.Enabled=old.Enabled;used.Add(Spaces.Replace(old.Substitute,""));
                group.Conflict=old.Conflict&&group.Substitute.Length==0;
                group.Choices=old.Choices;group.PendingChoice=old.PendingChoice;
            }else if(profile!=null){
                var options=profile.Matches(group).Select(r=>r.Value).Distinct(StringComparer.Ordinal).ToArray();
                if(options.Length==1)group.Substitute=options[0];
                if(options.Length>1){
                    group.Substitute="";group.PendingChoice=true;
                    group.Choices=options.Where(v=>!originals.Contains(Spaces.Replace(v,""))).ToArray();
                }
            }
            // A previously fictional value may itself appear as sensitive input now.
            if(profile!=null&&!String.IsNullOrEmpty(group.Substitute)&&originals.Contains(Spaces.Replace(group.Substitute,""))){
                group.Substitute="";group.Conflict=true;
            }
        }
        foreach(var group in next.Where(g=>g.Substitute==null)){
            int id;counters.TryGetValue(group.Kind,out id);
            string proposed;
            do{proposed=Alias(group.Kind,++id);}while(!used.Add(Spaces.Replace(proposed,"")));
            counters[group.Kind]=id;group.Substitute=proposed;
        }
        Groups=next;
    }
    public bool ReusesOriginal(){
        var originals=new HashSet<string>(Groups.Select(g=>Spaces.Replace(g.Original,"")),StringComparer.OrdinalIgnoreCase);
        return Groups.Any(g=>g.Enabled&&g.Substitute.Length>0&&originals.Contains(Spaces.Replace(g.Substitute,"")));
    }
    public MaskPlan[] Build(MaskPlan[] prior){
        if(Groups.Any(g=>g.Enabled&&g.PendingChoice))throw new InvalidOperationException(I18n.T("Conflit OCR à résoudre."));
        var plans=(MaskPlan[])prior.Clone();
        Color tint=OpaqueColor.DefaultMask;
        var byPage=Groups.Where(g=>g.Enabled).SelectMany(g=>g.Hits.Select(h=>new {Hit=h,Value=g.Substitute})).ToLookup(v=>v.Hit.Index);
        for(int i=0;i<plans.Length;i++){
            if(pages[i]==null)continue;
            var zones=byPage[i].Select(item=>new MaskZone(item.Hit.Bounds,item.Value,ZoneStyle.White,true,tint)).ToList();
            // The operator's opaque edits take precedence in overlapping areas.
            if(prior[i]!=null)zones.AddRange(prior[i].MapZones(sizes[i]).Where(z=>!z.Automatic));
            plans[i]=zones.Count>0?new MaskPlan(sizes[i],zones):null;
        }
        return plans;
    }
}
