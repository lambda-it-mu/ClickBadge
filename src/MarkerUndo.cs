using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

sealed partial class MarkerLibrary {
    internal const string UndoFile="annulation-styles.txt";
    const string UndoHeader="ClickBadge-Undo/1";
    // A null value designates a name created by the import, including a numbered copy.
    SortedDictionary<string,MarkerStyle> undo;
    internal bool CanUndo {get{return undo!=null;}}
    internal bool UndoTouches(string name){return name!=null&&CanUndo&&undo.ContainsKey(name);}

    static string Record(string revision,SortedDictionary<string,MarkerStyle> changes){
        if(changes==null)return "";
        string body=String.Join("\n",changes.Select(p=>p.Key+"\t"+(p.Value==null?"-":p.Value.Encode())));
        return UndoHeader+"\t"+SourceLink.Token(revision+"\0"+body)+"\n"+body;
    }
    static string ReadUndo(){return LocalPreference.Read(UndoFile,4*MaxBytes+512);}
    SortedDictionary<string,MarkerStyle> LoadUndo(string records){
        if(snapshot==null||String.IsNullOrEmpty(records))return null;
        var blocks=records.Split(new[]{"\n\n"},StringSplitOptions.None);
        if(blocks.Length>2)return null;
        foreach(string block in blocks){
            int end=block.IndexOf('\n');
            if(end<0)continue;
            string body=block.Substring(end+1);
            if(block.Substring(0,end)!=UndoHeader+"\t"+SourceLink.Token(snapshot+"\0"+body))continue;
            var result=new SortedDictionary<string,MarkerStyle>(items.Comparer);
            var names=new HashSet<string>(items.Keys,StringComparer.Ordinal);
            foreach(string line in body.Split('\n')){
                var fields=line.Split('\t');
                if(fields.Length!=2||!names.Contains(fields[0])||result.ContainsKey(fields[0]))return null;
                var style=fields[1]=="-"?null:MarkerStyle.Decode(fields[1]);
                if(fields[1]!="-"&&(style==null||style.Encode()!=fields[1]||items[fields[0]].Encode()==fields[1]))return null;
                result.Add(fields[0],style);
            }
            return result.Count==0?null:result;
        }
        return null;
    }
    // Both revisions remain recoverable until the atomic library write selects the matching record.
    void CommitWithUndo(string data,SortedDictionary<string,MarkerStyle> nextUndo){
        string current=Record(snapshot,undo);
        string records=ReadUndo();
        if(current!=Record(snapshot,LoadUndo(records)))
            throw new InvalidOperationException("L’annulation disponible a changé. Rouvrez l’éditeur.");
        string following=Record(data,nextUndo);
        string staged=current.Length==0?following:following.Length==0?current:current+"\n\n"+following;
        // Discard an unmatched pending record before a later edit can recreate its library state.
        if(staged!=(records??"")&&!LocalPreference.Write(UndoFile,staged))
            throw new InvalidOperationException("Impossible d’enregistrer l’annulation. La bibliothèque reste inchangée.");
        bool saved=LocalPreference.Write(FileName,data);
        string active=saved?following:current;
        if(staged!=active)LocalPreference.Write(UndoFile,active);
        if(!saved)throw new IOException();
    }
    internal MarkerTransfer[] UndoPreview(){
        if(!CanUndo)throw new InvalidOperationException("Aucun import à annuler.");
        return undo.Select(p=>p.Value==null?new MarkerTransfer(p.Key,items[p.Key]):
            new MarkerTransfer(p.Key,p.Value,p.Key,items[p.Key])).ToArray();
    }
    internal void UndoImport(){
        if(!CanUndo)throw new InvalidOperationException("Aucun import à annuler.");
        var next=new SortedDictionary<string,MarkerStyle>(items,items.Comparer);
        foreach(var change in undo){
            if(change.Value==null)next.Remove(change.Key);
            else next[change.Key]=change.Value;
        }
        Commit(next,null);
    }
}

sealed partial class MarkerWindow {
    void UndoLastImport(){
        if(library==null||!library.CanUndo||naming)return;
        string selected=SelectedName;
        bool reload=library.UndoTouches(selected)&&ValidFields&&Result.Encode()==library.Get(selected).Encode();
        using(var dialog=new MarkerExchangeWindow(library,library.UndoPreview(),false,undoing:true)){
            if(dialog.ShowDialog(this)!=DialogResult.OK)return;
        }
        ListStyles(selected);
        if(reload)LoadStyle(SelectedName==null?opening:library.Get(SelectedName));
        hint.Text="Dernier import annulé. Les sessions restent inchangées.";
    }
}
