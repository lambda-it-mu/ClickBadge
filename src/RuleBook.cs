using System;
using System.Collections.Generic;
using System.Linq;

// Edits are immutable profile snapshots. The original revision stays separate
// until the entire draft is committed by ProfileStore under its write lock.
sealed class RuleBook {
    readonly ProfileStore store;
    readonly Stack<OcrProfile> history=new Stack<OcrProfile>();
    readonly Dictionary<ProfileRule,ProfileRule> origins=new Dictionary<ProfileRule,ProfileRule>();
    OcrProfile original;
    public OcrProfile Draft {get;private set;}
    public bool Dirty {get{return history.Count!=0;}}
    public bool NewProfile {get{return original==null;}}
    public RuleBook(ProfileStore profiles,string name,bool create){
        store=profiles;
        if(!ProfileStore.ValidName(name)||ProfileStore.ReservedName(name))
            throw new ArgumentException(I18n.T("Choisissez un nom de profil valide."));
        if(create){
            if(store.Names().Contains(name,StringComparer.OrdinalIgnoreCase))
                throw new ArgumentException(I18n.T("Ce nom de profil existe déjà."));
            Draft=OcrProfile.FromRules(name,new ProfileRule[0]);
        }else original=Draft=store.Load(name);
    }
    public IEnumerable<ProfileRule> BySource(string source){
        if(String.IsNullOrWhiteSpace(source))return Enumerable.Empty<ProfileRule>();
        var recognized=OcrReport.Manual(source);
        var matches=Draft.Matches(recognized);
        if(recognized.Kind!=OcrReport.Custom)matches=matches.Concat(Draft.Matches(OcrReport.Manual(source,true)));
        return matches.Concat(Draft.Matches(OcrReport.Manual(source,true,true)))
            .Concat(Draft.Matches(OcrReport.Manual(source,true,false,true)))
            .Concat(Draft.Matches(OcrReport.Manual(source,true,true,true)));
    }
    static string Comparable(string value){
        return String.Concat(ReadLine.Normalize(value).Where(c=>!Char.IsWhiteSpace(c)));
    }
    public ProfileRule Set(ProfileRule previous,string source,string substitute,bool literal,bool matchCase=false,bool wholeWord=false){
        if(previous!=null&&!Draft.Rules.Contains(previous))throw new ArgumentException(I18n.T("Sélectionnez une règle du profil."));
        string value=substitute.Trim();
        if(value.Length>512||value.Any(Char.IsControl))throw new ArgumentException(I18n.T("Le remplacement doit tenir sur une ligne de 512 caractères au maximum."));
        ProfileRule rule;
        if(previous!=null&&source==null){
            rule=previous.WithValue(value);
        }else{
            if(String.IsNullOrWhiteSpace(source)||source.Length>512||source.Contains(";")||source.Any(Char.IsControl))
                throw new ArgumentException(I18n.T("Saisissez une seule source sans point-virgule, sur 512 caractères au maximum."));
            var group=OcrReport.Manual(source,literal,matchCase,wholeWord);
            if(BySource(source).Any(other=>other!=previous&&other.MatchCase==matchCase&&other.WholeWord==wholeWord))
                throw new ArgumentException(I18n.T("Une règle existe déjà pour cette source. Modifiez la règle existante."));
            string normalized=Comparable(source);
            if(String.Equals(normalized,Comparable(value),StringComparison.OrdinalIgnoreCase)||
                (value.Length>0&&OcrReport.Manual(value,literal).Key==group.Key))
                throw new ArgumentException(I18n.T("La valeur fictive doit être différente de la source."));
            if(Draft.Rules.Any(r=>r!=previous&&String.Equals(Comparable(r.Value),normalized,StringComparison.OrdinalIgnoreCase)))
                throw new ArgumentException(I18n.T("Cette source est déjà utilisée comme texte fictif. Modifiez ce remplacement d’abord."));
            rule=Draft.NewRule(group,value);
        }
        if(value.Length>0&&BySource(value).Any())
            throw new ArgumentException(I18n.T("Le remplacement correspond à une source du profil. Choisissez un autre texte."));
        if(previous!=null&&previous.Value==rule.Value&&previous.Address==rule.Address&&previous.Term==rule.Term)
            return previous;
        var items=Draft.Rules.ToList();
        if(previous==null)items.Add(rule);else items[items.IndexOf(previous)]=rule;
        Apply(items);
        origins[rule]=Origin(previous);
        return rule;
    }
    void Apply(IEnumerable<ProfileRule> items){
        var next=Draft.Edited(items);
        history.Push(Draft);Draft=next;
    }
    public void Remove(ProfileRule rule){
        if(rule==null||!Draft.Rules.Contains(rule))throw new ArgumentException(I18n.T("Sélectionnez la règle à supprimer."));
        Apply(Draft.Rules.Where(r=>r!=rule));
    }
    internal void SetRecognition(string tag){
        if(Draft.Recognition==tag)return;
        var next=Draft.Edited(Draft.Rules,null,tag);
        history.Push(Draft);Draft=next;
    }
    public void Undo(){
        if(Dirty)Draft=history.Pop();
    }
    ProfileRule Origin(ProfileRule item){
        ProfileRule start;
        return item!=null&&origins.TryGetValue(item,out start)?start:item;
    }
    public string State(ProfileRule item){
        var before=Origin(item);
        return before==null?I18n.T("Ajout"):before==item?I18n.T("Enregistrée"):I18n.T("Modifiée");
    }
    public int Removed {
        get{return original==null?0:original.Count-Draft.Rules.Count(r=>Origin(r)!=null);}
    }
    public void Save(){
        if(!Dirty)return;
        original=Draft=store.SaveRules(Draft,original);history.Clear();origins.Clear();
    }
}
