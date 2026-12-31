using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

abstract partial class StyleLibrary<T> where T:SavedStyle {
    internal static string FileName {get{return TextStyles?"styles-textes.txt":"styles-reperes.txt";}}
    static string Header {get{return TextStyles?"ClickBadge/TextStyles/1":"ClickBadge/1";}}
    static string GateName {get{return TextStyles?@"Local\ClickBadge.NoteLibrary":@"Local\ClickBadge.MarkerLibrary";}}
    string snapshot;
    internal IEnumerable<string> Names {get{return items.Keys;}}
    internal T Get(string name){return items[name];}
    protected abstract T DecodePrevious(string value);
    protected void LoadLibrary(){
        snapshot=StyleFiles.Read(FileName);
        if(snapshot==null)return;
        using(var reader=new StringReader(snapshot)){
            if(reader.ReadLine()!=Header)throw new InvalidDataException();
            ReadLocal(reader);
        }
        undo=LoadUndo(ReadUndo());
    }
    protected virtual void ReadLocal(StringReader reader){ReadShared(reader,items);}
    void SaveImport(SortedDictionary<string,T> next,HashSet<string> targets){
        var previous=new SortedDictionary<string,T>(items.Comparer);
        foreach(string name in targets)previous.Add(name,items.ContainsKey(name)?items[name]:null);
        Commit(next,PushImport(previous));
    }
    internal string Create(string input,T style){return Save(null,input,style);}
    internal string Rename(string name,string input){return Save(name,input,Get(name));}
    internal void Update(string name,T style){Save(name,name,style);}
    internal void Remove(string name){Save(name,null,null);}
    string Save(string previous,string input,T style){
        var next=new SortedDictionary<string,T>(items,items.Comparer);
        if(previous!=null&&!next.Remove(previous))throw new InvalidOperationException(I18n.T("Style introuvable."));
        string name=null;
        if(style!=null){
            name=StyleFiles.ValidName(input);
            if(next.ContainsKey(name))throw new ArgumentException(I18n.T("Ce nom de style est déjà utilisé."));
            next.Add(name,style);
        }else if(previous==null||input!=null)throw new ArgumentNullException("style");
        Commit(next,AfterEdit(previous));
        return name;
    }
    void Commit(SortedDictionary<string,T> next,ImportStep[] nextUndo){
        string data=Header+"\n"+String.Concat(next.Select(p=>p.Key+"\t"+p.Value.Encode()+"\n"));
        if(Utf8.GetByteCount(data)>StyleFiles.MaxBytes)throw new InvalidOperationException(I18n.T("La bibliothèque est pleine."));
        // Check the revision under the same lock as the atomic replacement.
        using(var gate=new Mutex(false,GateName)){
            try{
                if(!gate.WaitOne(1200))throw new IOException();
            }catch(AbandonedMutexException){}
            try{
                if(StyleFiles.Read(FileName)!=snapshot)throw new InvalidOperationException(I18n.T("Les styles ont changé. Rouvrez l’éditeur pour les actualiser."));
                CommitWithUndo(data,nextUndo);
                snapshot=data;items=next;undo=nextUndo;
            }finally{gate.ReleaseMutex();}
        }
    }
}
