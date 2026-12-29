using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;

// Only formatting travels between sessions. Store the font name independently of the session font index.
sealed class NoteStyle {
    readonly int face,size;
    readonly Color ink,paper;
    readonly bool border,arrow,transparent;
    internal NoteStyle(TextNote note){
        face=note.Face;size=note.Size;
        if(face<0||face>=TextNote.Fonts.Length||size<8||size>72)throw new InvalidDataException();
        ink=note.Ink;paper=note.Paper;
        border=note.Border;arrow=note.Arrow;transparent=note.Transparent;
    }
    internal void Apply(TextNote note){
        note.Face=face;note.Size=size;note.Ink=ink;note.Paper=paper;
        note.Border=border;note.Arrow=arrow;note.Transparent=transparent;
    }
    internal string Encode(){
        return String.Join("|",TextNote.Fonts[face],size.ToString(CultureInfo.InvariantCulture),
            OpaqueColor.Hex(ink),OpaqueColor.Hex(paper),border?"1":"0",arrow?"1":"0",transparent?"1":"0");
    }
    internal static NoteStyle Decode(string data){
        var f=data.Split('|');
        var n=new TextNote();
        if(f.Length!=7||!int.TryParse(f[1],NumberStyles.None,CultureInfo.InvariantCulture,out n.Size)||
            !OpaqueColor.Parse(f[2],out n.Ink)||!OpaqueColor.Parse(f[3],out n.Paper))throw new InvalidDataException();
        n.Face=Array.IndexOf(TextNote.Fonts,f[0]);
        n.Border=f[4]=="1";n.Arrow=f[5]=="1";n.Transparent=f[6]=="1";
        var style=new NoteStyle(n);
        if(style.Encode()!=data)throw new InvalidDataException();
        return style;
    }
}

sealed class NoteLibrary {
    internal const string FileName="styles-textes.txt";
    const string Header="ClickBadge/TextStyles/1";
    SortedDictionary<string,NoteStyle> items=new SortedDictionary<string,NoteStyle>(StringComparer.OrdinalIgnoreCase);
    string snapshot;
    internal IEnumerable<string> Names {get{return items.Keys;}}
    internal NoteStyle Get(string name){return items[name];}
    internal NoteLibrary(){
        snapshot=StyleFiles.Read(FileName);
        if(snapshot==null)return;
        using(var reader=new StringReader(snapshot)){
            if(reader.ReadLine()!=Header)throw new InvalidDataException();
            string line;
            while((line=reader.ReadLine())!=null){
                int tab=line.IndexOf('\t');
                if(tab<1||tab>StyleFiles.NameLength||line.Length>128)throw new InvalidDataException();
                string name=line.Substring(0,tab);
                if(name!=StyleFiles.ValidName(name)||items.ContainsKey(name))throw new InvalidDataException();
                items.Add(name,NoteStyle.Decode(line.Substring(tab+1)));
            }
        }
    }
    internal string Create(string input,NoteStyle style){return Save(null,input,style);}
    internal string Rename(string name,string input){return Save(name,input,Get(name));}
    internal void Update(string name,NoteStyle style){Save(name,name,style);}
    internal void Remove(string name){Save(name,null,null);}
    string Save(string previous,string input,NoteStyle style){
        var next=new SortedDictionary<string,NoteStyle>(items,items.Comparer);
        if(previous!=null&&!next.Remove(previous))throw new InvalidOperationException(I18n.T("Style introuvable."));
        string name=null;
        if(style!=null){
            name=StyleFiles.ValidName(input);
            if(next.ContainsKey(name))throw new ArgumentException(I18n.T("Ce nom de style est déjà utilisé."));
            next.Add(name,style);
        }else if(previous==null||input!=null)throw new ArgumentNullException("style");
        string data=Header+"\n"+String.Concat(next.Select(p=>p.Key+"\t"+p.Value.Encode()+"\n"));
        if(Encoding.UTF8.GetByteCount(data)>StyleFiles.MaxBytes)throw new InvalidOperationException(I18n.T("La bibliothèque est pleine."));
        using(var gate=new Mutex(false,@"Local\ClickBadge.NoteLibrary")){
            try{if(!gate.WaitOne(1200))throw new IOException();}
            catch(AbandonedMutexException){}
            try{
                if(StyleFiles.Read(FileName)!=snapshot)throw new InvalidOperationException(I18n.T("Les styles ont changé. Rouvrez l’éditeur pour les actualiser."));
                if(!LocalPreference.Write(FileName,data))throw new IOException();
                snapshot=data;items=next;
            }finally{gate.ReleaseMutex();}
        }
        return name;
    }
}
