using MarkerExchangeWindow = StyleExchangeWindow<MarkerStyle>;
using MarkerTransfer = StyleTransfer<MarkerStyle>;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

sealed partial class MarkerLibrary {
    internal const string UndoFile="annulation-styles.txt";
    internal const int HistoryLimit=20;
    const int RecordBytes=HistoryLimit*(MaxBytes+MaxBytes/4+64);
    const string UndoHeader="ClickBadge-Undo/2";
    // A null value designates a name created by the import, including a numbered copy.
    sealed class ImportStep {
        internal readonly long UtcTicks;
        internal readonly SortedDictionary<string,MarkerStyle> Previous;
        internal ImportStep(long ticks,SortedDictionary<string,MarkerStyle> previous){
            UtcTicks=ticks;Previous=previous;
        }
    }
    ImportStep[] undo=new ImportStep[0];
    public int UndoCount {get{return undo.Length;}}
    internal bool CanUndo {get{return UndoCount>0;}}
    internal bool UndoTouches(string name){return name!=null&&undo.Any(step=>step.Previous.ContainsKey(name));}
    public string HistoryLabel(int index){
        var step=undo[index];
        string date=step.UtcTicks==0?I18n.T("Date inconnue"):new DateTime(step.UtcTicks,DateTimeKind.Utc).ToLocalTime()
            .ToString(I18n.T("dd/MM/yyyy HH:mm:ss"),CultureInfo.InvariantCulture);
        int others=step.Previous.Count-1;
        return (index==0?I18n.T("Dernier import"):(index+1)+I18n.T(" derniers imports"))+"   •   "+date+"   •   "+
            step.Previous.Keys.First()+(others==0?"":" (+"+others+")");
    }
    ImportStep[] PushImport(SortedDictionary<string,MarkerStyle> previous){
        var step=new ImportStep(DateTime.UtcNow.Ticks,previous);
        return new[]{step}.Concat(undo).Take(HistoryLimit).ToArray();
    }
    ImportStep[] AfterEdit(string name){
        if(!UndoTouches(name))return undo;
        var blocked=new HashSet<string>(StringComparer.OrdinalIgnoreCase){name};
        var remaining=new List<ImportStep>();
        // An older step cannot cross a retained change to the same style.
        foreach(var step in undo){
            if(blocked.Overlaps(step.Previous.Keys))blocked.UnionWith(step.Previous.Keys);
            else remaining.Add(step);
        }
        return remaining.ToArray();
    }
    static string Record(string revision,ImportStep[] steps){
        if(steps.Length==0)return "";
        var text=new StringBuilder();
        foreach(var step in steps){
            if(text.Length>0)text.Append('\n');
            text.Append('@').Append(step.UtcTicks.ToString(CultureInfo.InvariantCulture));
            foreach(var pair in step.Previous)
                text.Append('\n').Append(pair.Key).Append('\t').Append(pair.Value==null?"-":pair.Value.Encode());
        }
        string body=text.ToString();
        return UndoHeader+"\t"+SourceLink.Token(revision+"\0"+body)+"\n"+body;
    }
    static string ReadUndo(){return LocalPreference.Read(UndoFile,2*RecordBytes+2);}
    ImportStep[] LoadUndo(string records){
        var empty=new ImportStep[0];
        if(snapshot==null||String.IsNullOrEmpty(records))return empty;
        var blocks=records.Split(new[]{"\n\n"},StringSplitOptions.None);
        if(blocks.Length>2)return empty;
        foreach(string block in blocks){
            int end=block.IndexOf('\n');
            if(end<0||Utf8.GetByteCount(block)>RecordBytes)continue;
            string body=block.Substring(end+1);
            string token="\t"+SourceLink.Token(snapshot+"\0"+body);
            string header=block.Substring(0,end);
            if(header=="ClickBadge-Undo/1"+token)body="@0\n"+body;
            else if(header!=UndoHeader+token)continue;
            var result=new List<ImportStep>();
            var state=items.ToDictionary(p=>p.Key,p=>p.Value,StringComparer.Ordinal);
            SortedDictionary<string,MarkerStyle> previous=null;
            using(var reader=new StringReader(body)){
                string line;
                while((line=reader.ReadLine())!=null){
                    if(line.Length==0||line.Length>128)return empty;
                    int tab=line.IndexOf('\t');
                    if(tab<0&&line[0]=='@'){
                        long ticks;
                        if(result.Count>=HistoryLimit||(previous!=null&&previous.Count==0)||
                            !Int64.TryParse(line.Substring(1),NumberStyles.None,CultureInfo.InvariantCulture,out ticks)||
                            ticks>DateTime.MaxValue.Ticks)return empty;
                        previous=new SortedDictionary<string,MarkerStyle>(items.Comparer);
                        result.Add(new ImportStep(ticks,previous));
                        continue;
                    }
                    if(tab<1||previous==null)return empty;
                    string name=line.Substring(0,tab),value=line.Substring(tab+1);
                    MarkerStyle current;
                    if(!state.TryGetValue(name,out current)||previous.ContainsKey(name))return empty;
                    var style=value=="-"?null:MarkerStyle.Decode(value);
                    if(value!="-"&&(style==null||style.Encode()!=value||current.Encode()==value))return empty;
                    previous.Add(name,style);
                    if(style==null)state.Remove(name);else state[name]=style;
                }
            }
            return previous==null||previous.Count==0?empty:result.ToArray();
        }
        return empty;
    }
    // Both revisions remain recoverable until the atomic library write selects the matching record.
    void CommitWithUndo(string data,ImportStep[] nextUndo){
        string current=Record(snapshot,undo);
        string records=ReadUndo();
        if(current!=Record(snapshot,LoadUndo(records)))
            throw new InvalidOperationException(I18n.T("L’historique a changé. Rouvrez l’éditeur."));
        string following=Record(data,nextUndo);
        if(Utf8.GetByteCount(following)>RecordBytes)throw new InvalidOperationException(I18n.T("Historique trop volumineux."));
        // A series of replacements can end with the initial settings. Only the history changes.
        if(data==snapshot){
            if(following!=current&&!LocalPreference.Write(UndoFile,following))throw new IOException();
            return;
        }
        string staged=current.Length==0?following:following.Length==0?current:current+"\n\n"+following;
        if(staged!=(records??"")&&!LocalPreference.Write(UndoFile,staged))
            throw new InvalidOperationException(I18n.T("Impossible d’enregistrer l’historique. La bibliothèque reste inchangée."));
        bool saved=LocalPreference.Write(FileName,data);
        string active=saved?following:current;
        if(staged!=active)LocalPreference.Write(UndoFile,active);
        if(!saved)throw new IOException();
    }
    SortedDictionary<string,MarkerStyle> ChangesFor(int count){
        if(count<1||count>UndoCount)throw new InvalidOperationException(I18n.T("Sélection d’imports indisponible."));
        var changes=new SortedDictionary<string,MarkerStyle>(items.Comparer);
        for(int i=0;i<count;i++)foreach(var pair in undo[i].Previous)changes[pair.Key]=pair.Value;
        return changes;
    }
    public MarkerTransfer[] UndoPreview(int count=1){
        return ChangesFor(count).Where(p=>p.Value==null||p.Value.Encode()!=items[p.Key].Encode())
            .Select(p=>p.Value==null?new MarkerTransfer(p.Key,items[p.Key]):
            new MarkerTransfer(p.Key,p.Value,p.Key,items[p.Key])).ToArray();
    }
    public void UndoImport(int count=1){
        var next=new SortedDictionary<string,MarkerStyle>(items,items.Comparer);
        foreach(var change in ChangesFor(count)){
            if(change.Value==null)next.Remove(change.Key);
            else next[change.Key]=change.Value;
        }
        Commit(next,undo.Skip(count).ToArray());
    }
}

sealed partial class MarkerWindow {
    void UndoImports(){
        if(library==null||!library.CanUndo||naming)return;
        string selected=SelectedName;
        bool reload=library.UndoTouches(selected)&&ValidFields&&Result.Encode()==library.Get(selected).Encode();
        int count;
        using(var dialog=new MarkerExchangeWindow(library,library.UndoPreview(),false,undoing:true)){
            if(dialog.ShowDialog(this)!=DialogResult.OK)return;
            count=dialog.Count;
        }
        ListStyles(selected);
        if(reload)LoadStyle(SelectedName==null?opening:library.Get(SelectedName));
        hint.Text=(count==1?I18n.T("Dernier import annulé."):count+I18n.T(" imports annulés."))+I18n.T(" Les sessions restent inchangées.");
    }
}
