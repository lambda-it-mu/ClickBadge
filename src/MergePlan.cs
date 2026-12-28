using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

sealed class MergeItem {
    public readonly ProfileRule Rule;
    public readonly string[] Local,Incoming;
    public readonly bool Conflict;
    public readonly int Duplicates;
    public string Choice;
    public string Kind {get{return Conflict?I18n.T("Conflit"):Duplicates>0?I18n.T("Doublon"):Local.Length==0?I18n.T("Ajout"):I18n.T("Locale");}}
    public MergeItem(IEnumerable<ProfileRule> left,IEnumerable<ProfileRule> right){
        var all=left.Concat(right).ToArray();
        Rule=all.First();
        Local=left.Select(r=>r.Value).Distinct(StringComparer.Ordinal).ToArray();
        Incoming=right.Select(r=>r.Value).Distinct(StringComparer.Ordinal).ToArray();
        var values=Local.Concat(Incoming).Distinct(StringComparer.Ordinal).ToArray();
        Duplicates=all.Length-values.Length;
        Conflict=values.Length>1;
        Choice=Conflict?null:values[0]; // Empty string means an explicit opaque mask.
    }
    public static string Describe(string value){
        return value==null?I18n.T("À choisir"):value==""?I18n.T("■ Masque opaque"):value;
    }
}

sealed class MergePlan {
    public readonly OcrProfile Local,Incoming;
    public readonly bool OtherLocal;
    public readonly List<MergeItem> Items=new List<MergeItem>();
    public int Pending {get{return Items.Count(i=>i.Choice==null);}}
    public int Legacy {get{return Items.Count(i=>i.Rule.Tag.Length==0);}}
    public int Duplicates {get{return Items.Sum(i=>i.Duplicates);}}
    public int Conflicts {get{return Items.Count(i=>i.Conflict);}}
    public int Added {get{return Items.Count(i=>i.Local.Length==0);}}
    public MergePlan(OcrProfile local,OcrProfile incoming,bool otherLocal,IEnumerable<OcrGroup> observed=null){
        Local=local;Incoming=incoming;OtherLocal=otherLocal;
        // Rules without comparison tags can match by scoped ID or by an observed OCR value.
        var identified=new Dictionary<string,ProfileRule>();
        foreach(var rule in local.Rules.Concat(incoming.Rules).Where(r=>r.Tag!="")){
            ProfileRule known;
            if(identified.TryGetValue(rule.Address,out known)&&known.Tag!=rule.Tag)throw new InvalidDataException();
            identified[rule.Address]=rule;
        }
        if(observed!=null){
            foreach(var group in observed){
                foreach(var rule in local.Matches(group).Concat(incoming.Matches(group)))
                    if(rule.Tag=="")identified[rule.Address]=rule.Identified(group.Kind,group.Key);
            }
        }
        Func<ProfileRule,ProfileRule> enrich=rule=>{
            ProfileRule known;
            return rule.Tag==""&&identified.TryGetValue(rule.Address,out known)
                ?new ProfileRule(rule.Scope,rule.Id,known.Kind,known.Tag,rule.Term,rule.Value):rule;
        };
        Func<ProfileRule,string> key=r=>r.Tag==""?"legacy:"+r.Address:"tag:"+r.Tag;
        var left=local.Rules.Select(enrich).ToLookup(key);
        var right=incoming.Rules.Select(enrich).ToLookup(key);
        foreach(var id in left.Select(g=>g.Key).Union(right.Select(g=>g.Key)))
            Items.Add(new MergeItem(left[id],right[id]));
    }
    public OcrProfile Build(string name){
        if(Pending!=0)throw new InvalidOperationException(I18n.T("Choisissez une valeur pour chaque conflit."));
        if(Items.Any(i=>i.Choice.Length>512||i.Choice.Any(Char.IsControl)))throw new InvalidDataException();
        return OcrProfile.FromRules(name,Items.Select(i=>i.Rule.WithValue(i.Choice)),Local.Recognition);
    }
}
