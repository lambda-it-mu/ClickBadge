using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

enum MarkerAction { Add, Keep, Replace, Copy }

sealed class StyleTransfer<T> where T:SavedStyle {
    internal readonly string Name,LocalName,CopyName;
    internal readonly T Style,LocalStyle;
    internal readonly MarkerAction Action;
    internal readonly bool HasCopy;
    internal bool Conflict {get{return LocalStyle!=null&&LocalStyle.Encode()!=Style.Encode();}}
    internal bool Skipped {get{return Action==MarkerAction.Keep;}}
    internal string Target {get{return Action==MarkerAction.Copy?CopyName:LocalName??Name;}}
    internal StyleTransfer(string name,T style,string localName=null,T localStyle=null,
        string copyName=null,MarkerAction action=MarkerAction.Add,bool hasCopy=false){
        Name=name;Style=style;LocalName=localName;LocalStyle=localStyle;CopyName=copyName;Action=action;HasCopy=hasCopy;
    }
    internal StyleTransfer<T> Resolve(MarkerAction action){
        if(!Conflict||(action!=MarkerAction.Keep&&action!=MarkerAction.Replace&&action!=MarkerAction.Copy))
            throw new InvalidOperationException(I18n.T("Ce choix nécessite deux styles différents de même nom."));
        return new StyleTransfer<T>(Name,Style,LocalName,LocalStyle,CopyName,action,HasCopy);
    }
}

abstract class SavedStyle {
    internal abstract string Encode();
    internal abstract Bitmap Sample();
    internal abstract string Feature {get;}
    internal abstract string SizeLabel {get;}
    internal abstract string Description {get;}
}

interface IStyleHistory<T> where T:SavedStyle {
    int UndoCount {get;}
    string HistoryLabel(int index);
    StyleTransfer<T>[] UndoPreview(int count);
    void UndoImport(int count);
}

abstract class StyleLibrary<T> where T:SavedStyle {
    protected SortedDictionary<string,T> items=new SortedDictionary<string,T>(StringComparer.OrdinalIgnoreCase);
    static readonly UTF8Encoding Utf8=new UTF8Encoding(false,true);
    internal static readonly bool TextStyles=typeof(T)==typeof(NoteStyle);
    internal static string Extension {get{return TextStyles?"cbtextstyles":"cbstyles";}}
    internal static string Label {get{return TextStyles?I18n.T("Styles d’annotations textuelles"):I18n.T("Styles de repères");}}
    internal static string ExchangeFilter {get{return TextStyles?Label+" (*.cbtextstyles)|*.cbtextstyles":I18n.T("Styles de repères ClickBadge (*.cbstyles)|*.cbstyles");}}
    static string ExchangeHeader {get{return TextStyles?"ClickBadge-TextStyles/1":"ClickBadge-Styles/1";}}
    protected abstract void ReadShared(StringReader reader,SortedDictionary<string,T> result);
    protected abstract void SaveImport(SortedDictionary<string,T> next,HashSet<string> targets);
    internal StyleTransfer<T>[] ExportList(){
        return items.Select(p=>new StyleTransfer<T>(p.Key,p.Value)).ToArray();
    }
    static string ExchangePath(string path){
        path=Path.GetFullPath(path);
        if(!String.Equals(Path.GetExtension(path),"."+Extension,StringComparison.OrdinalIgnoreCase)||
            path.IndexOf(':',2)>=0||path.StartsWith(@"\\?\",StringComparison.Ordinal)||path.StartsWith(@"\\.\",StringComparison.Ordinal))
            throw new InvalidDataException(TextStyles?I18n.T("Choisissez un fichier .cbtextstyles."):I18n.T("Choisissez un fichier .cbstyles."));
        return path;
    }
    internal static void Export(string path,StyleTransfer<T>[] selection){
        path=ExchangePath(path);
        if(selection.Length==0)throw new InvalidOperationException(I18n.T("Cochez au moins un style."));
        string data=ExchangeHeader+"\t"+selection.Length.ToString(CultureInfo.InvariantCulture)+"\n"+
            String.Concat(selection.Select(p=>p.Name+"\t"+p.Style.Encode()+"\n"));
        byte[] bytes=Utf8.GetBytes(data);
        if(bytes.Length>StyleFiles.MaxBytes+128)throw new InvalidDataException(I18n.T("Sélection trop volumineuse."));
        string temporary=Path.Combine(Path.GetDirectoryName(path),Guid.NewGuid().ToString("N")+".tmp");
        bool created=false;
        try{
            using(var output=new FileStream(temporary,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
                created=true;output.Write(bytes,0,bytes.Length);output.Flush(true);
            }
            File.Move(temporary,path);created=false;
        }finally{if(created)File.Delete(temporary);}
    }
    SortedDictionary<string,T> ReadExchange(string path){
        path=ExchangePath(path);
        if((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException();
        string text;
        using(var file=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read)){
            if(file.Length==0||file.Length>StyleFiles.MaxBytes+128)throw new InvalidDataException();
            using(var reader=new StreamReader(file,Utf8,false))text=reader.ReadToEnd();
        }
        if(!text.EndsWith("\n",StringComparison.Ordinal))throw new InvalidDataException();
        var result=new SortedDictionary<string,T>(StringComparer.OrdinalIgnoreCase);
        using(var reader=new StringReader(text)){
            string[] header=reader.ReadLine().Split('\t');
            int count;
            if(header.Length!=2||header[0]!=ExchangeHeader||
                !Int32.TryParse(header[1],NumberStyles.None,CultureInfo.InvariantCulture,out count)||
                count<=0||count>text.Length/32)throw new InvalidDataException();
            ReadShared(reader,result);
            if(result.Count!=count)throw new InvalidDataException();
        }
        return result;
    }
    internal StyleTransfer<T>[] PreviewImport(string path){
        var incoming=ReadExchange(path);
        var preference=(TextStyles?StyleConflictPreference.Text:StyleConflictPreference.Markers).Load();
        var reserved=new HashSet<string>(incoming.Keys,StringComparer.OrdinalIgnoreCase);
        var names=items.Keys.ToDictionary(n=>n,StringComparer.OrdinalIgnoreCase);
        var result=new List<StyleTransfer<T>>();
        foreach(var pair in incoming){
            string local;
            if(!names.TryGetValue(pair.Key,out local)){
                result.Add(new StyleTransfer<T>(pair.Key,pair.Value));
                continue;
            }
            var existing=items[local];
            if(existing.Encode()==pair.Value.Encode()){
                result.Add(new StyleTransfer<T>(pair.Key,pair.Value,local,existing,null,MarkerAction.Keep));
                continue;
            }
            string target;
            bool hasCopy=false;
            for(int index=2;;index++){
                string suffix=" ("+index.ToString(CultureInfo.InvariantCulture)+")";
                int length=Math.Min(StyleFiles.NameLength-suffix.Length,pair.Key.Length);
                if(Char.IsHighSurrogate(pair.Key[length-1]))length--;
                target=pair.Key.Substring(0,length).TrimEnd()+suffix;
                T found;
                if(items.TryGetValue(target,out found)){
                    if(found.Encode()==pair.Value.Encode())hasCopy=true;
                }else if(reserved.Add(target))break;
            }
            var action=hasCopy&&preference==MarkerAction.Copy?MarkerAction.Keep:preference;
            result.Add(new StyleTransfer<T>(pair.Key,pair.Value,local,existing,target,action,hasCopy));
        }
        return result.ToArray();
    }
    internal void Import(StyleTransfer<T>[] selection){
        if(selection.Length==0)throw new InvalidOperationException(I18n.T("Cochez au moins un style."));
        var next=new SortedDictionary<string,T>(items,items.Comparer);
        var targets=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach(var entry in selection){
            string name=StyleFiles.ValidName(entry.Target);
            if(!targets.Add(name)||entry.Skipped)throw new InvalidOperationException(I18n.T("Ce style est déjà présent."));
            if(entry.Action==MarkerAction.Replace){
                T local;
                if(!entry.Conflict||!items.TryGetValue(name,out local)||entry.LocalStyle.Encode()!=local.Encode())
                    throw new InvalidOperationException(I18n.T("Le style à remplacer a changé. Rouvrez l’import."));
                next[name]=entry.Style;
            }else{
                if(next.ContainsKey(name))throw new InvalidOperationException(I18n.T("Ce style existe déjà. Rouvrez l’import."));
                next.Add(name,entry.Style);
            }
        }
        SaveImport(next,targets);
    }
}
