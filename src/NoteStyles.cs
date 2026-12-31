using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;

// Only formatting travels between sessions. Store the font name independently of the session font index.
sealed class NoteStyle : SavedStyle {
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
    internal override string Feature {get{return TextNote.Fonts[face];}}
    internal override string SizeLabel {get{return size+" px";}}
    internal override string Description {
        get{return Feature+"   •   "+SizeLabel+"   •   "+OpaqueColor.Hex(ink)+"   •   "+
            (transparent?I18n.T("Fond transparent"):OpaqueColor.Hex(paper))+
            (border?"   •   "+I18n.T("Bordure"):"")+(arrow?"   •   "+I18n.T("Flèche"):"");}
    }
    internal override Bitmap Sample(){
        var n=new TextNote{Text=I18n.T("Aperçu")};
        Apply(n);
        var bounds=n.Box();
        int tail=arrow?Math.Max(42,size*2):0;
        int width=Math.Max(250,bounds.Width+tail+20),height=Math.Max(64,bounds.Height+16);
        n.Position=new Point((width-bounds.Width-tail)/2,(height-bounds.Height)/2);
        n.Tip=new Point(n.Position.X+bounds.Width+tail,height-10);
        const int scale=3;
        var image=new Bitmap(width*scale,height*scale);
        using(var g=Graphics.FromImage(image)){
            g.ScaleTransform(scale,scale);
            g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            g.Clear(transparent&&ink.GetBrightness()>.55?Color.FromArgb(42,49,60):Color.FromArgb(235,240,246));
            n.Paint(g);
        }
        return image;
    }
    internal override string Encode(){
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

sealed class NoteLibrary : StyleLibrary<NoteStyle> {
    internal NoteLibrary(){LoadLibrary();}
    protected override NoteStyle DecodePrevious(string value){return NoteStyle.Decode(value);}
    protected override void ReadShared(StringReader reader,SortedDictionary<string,NoteStyle> target){
        string line;
        while((line=reader.ReadLine())!=null){
            int tab=line.IndexOf('\t');
            if(tab<1||tab>StyleFiles.NameLength||line.Length>128)throw new InvalidDataException();
            string name=line.Substring(0,tab);
            if(name!=StyleFiles.ValidName(name)||target.ContainsKey(name))throw new InvalidDataException();
            target.Add(name,NoteStyle.Decode(line.Substring(tab+1)));
        }
    }
}
