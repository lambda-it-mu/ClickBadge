using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Collections.Generic;

// Coordinates refer to the original pixels until the session is written.
sealed class TextNote {
    internal const int Maximum=32;
    internal static readonly string[] Fonts={"Segoe UI","Arial","Calibri","Consolas","Georgia","Times New Roman"};
    internal string Text="";
    internal int Face,Size=20;
    internal Point Position,Tip;
    internal Color Ink=Color.FromArgb(18,46,74),Paper=Color.FromArgb(255,244,187);
    internal bool Border=true,Arrow,Transparent;
    internal TextNote Move(int dx,int dy){
        var copy=(TextNote)MemberwiseClone();
        copy.Position.Offset(dx,dy);copy.Tip.Offset(dx,dy);
        return copy;
    }
    internal Font Typeface(){return new Font(Fonts[Face],Size,FontStyle.Regular,GraphicsUnit.Pixel);}
    internal Rectangle Box(){
        using(var image=new Bitmap(1,1))
        using(var g=Graphics.FromImage(image))
        using(var font=Typeface()){
            var size=g.MeasureString(Text.Length==0?" ":Text,font);
            return new Rectangle(Position,new Size((int)Math.Ceiling(size.Width)+16,(int)Math.Ceiling(size.Height)+12));
        }
    }
    internal bool Fits(Rectangle bounds){
        return Text.Trim().Length!=0&&bounds.Contains(Box())&&(!Arrow||bounds.Contains(Tip)&&!Box().Contains(Tip));
    }
    internal void Paint(Graphics g){
        Rectangle r=Box();
        using(var font=Typeface())
        using(var fill=new SolidBrush(Paper))
        using(var brush=new SolidBrush(Ink))
        using(var pen=new Pen(Ink,2)){
            g.SmoothingMode=SmoothingMode.AntiAlias;
            if(Arrow&&!r.Contains(Tip)){
                int x=Math.Max(r.Left,Math.Min(r.Right-1,Tip.X));
                int y=Math.Max(r.Top,Math.Min(r.Bottom-1,Tip.Y));
                using(var cap=new AdjustableArrowCap(5,6))
                using(var line=new Pen(Ink,Math.Max(2,Size/8))){
                    line.CustomEndCap=cap;
                    g.DrawLine(line,new Point(x,y),Tip);
                }
            }
            if(!Transparent)g.FillRectangle(fill,r);
            if(Border)g.DrawRectangle(pen,r.X+1,r.Y+1,r.Width-2,r.Height-2);
            g.DrawString(Text,font,brush,r.X+8,r.Y+6);
        }
    }
    internal static void Render(Bitmap image,IEnumerable<TextNote> notes){
        using(var g=Graphics.FromImage(image))foreach(var note in notes){
            if(!note.Fits(new Rectangle(Point.Empty,image.Size)))throw new InvalidDataException(FitMessage);
            note.Paint(g);
        }
    }
    internal static string FitMessage {get{return I18n.T("Placez le texte et la pointe dans le cadre. La pointe doit rester hors du texte.");}}
    internal string Encode(){
        return string.Format(CultureInfo.InvariantCulture,"{0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}|{9}",
            Position.X,Position.Y,Arrow?Tip.X:0,Arrow?Tip.Y:0,Face,Size,OpaqueColor.Hex(Ink),OpaqueColor.Hex(Paper),
            (Border?1:0)+(Arrow?2:0)+(Transparent?4:0),CaptureTitle.Validate(Text));
    }
    static int Number(string s,int max){
        int n;
        if(!int.TryParse(s,NumberStyles.None,CultureInfo.InvariantCulture,out n)||n>max)throw Invalid();
        return n;
    }
    static IOException Invalid(){return new IOException(I18n.T("Annotations illisibles. Vérifiez le fichier Annotations.txt de la session."));}
    static TextNote Parse(string[] f,CaptureRow row){
        var n=new TextNote();
        n.Position=new Point(Number(f[1],row.Width-1),Number(f[2],row.Height-1));
        n.Tip=new Point(Number(f[3],row.Width-1),Number(f[4],row.Height-1));
        n.Face=Number(f[5],Fonts.Length-1);n.Size=Number(f[6],72);
        int flags=Number(f[9],7);
        n.Border=(flags&1)!=0;n.Arrow=(flags&2)!=0;n.Transparent=(flags&4)!=0;
        n.Text=CaptureTitle.Validate(f[10]);
        if(n.Size<8||!OpaqueColor.Parse(f[7],out n.Ink)||!OpaqueColor.Parse(f[8],out n.Paper)||n.Text.Trim().Length==0)
            throw Invalid();
        return n;
    }
    internal const string FileName="Annotations.txt";
    const string Header="ClickBadge Text 1";
    internal static bool Read(string folder,List<CaptureRow> rows){
        string path=Path.Combine(folder,FileName);
        if(!File.Exists(path))return false;
        if((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw Invalid();
        var index=rows.ToDictionary(r=>r.Number);
        using(var stream=File.OpenRead(path)){
            if(stream.Length>16*1024*1024)throw Invalid();
            using(var input=new StreamReader(stream,new UTF8Encoding(false,true),false)){
                if(input.ReadLine()!=Header)throw Invalid();
                string line;int last=0;
                while((line=input.ReadLine())!=null){
                    var f=line.Split(new[]{'|'},11);
                    var id=Number(f[0],int.MaxValue);
                    CaptureRow row;
                    if(f.Length!=11||id<last||!index.TryGetValue(id,out row)||row.SavedNotes.Count>=Maximum)throw Invalid();
                    row.SavedNotes.Add(Parse(f,row));last=id;
                }
                if(last==0)throw Invalid();
            }
        }
        foreach(var row in rows)row.Notes=row.SavedNotes.Select(n=>n.Move(0,0)).ToList();
        return true;
    }
    internal static void Write(string stage,List<string> lines){
        if(lines.Count==0)return;
        using(var file=new FileStream(Path.Combine(stage,FileName),FileMode.CreateNew,FileAccess.Write,FileShare.None))
        using(var output=new StreamWriter(file,new UTF8Encoding(false,true))){
            output.WriteLine(Header);
            foreach(string line in lines)output.WriteLine(line);
        }
    }
}
