using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;

static class CaptureTitle {
    internal const int Limit=200;
    static readonly UTF8Encoding Utf8=new UTF8Encoding(false,true);
    internal static string Validate(string value){
        if(value.Length>Limit||value.Any(char.IsControl))
            throw new InvalidDataException(I18n.T("Titre incorrect. Utilisez une seule ligne de 200 caractères maximum."));
        Utf8.GetByteCount(value);
        return value;
    }
    // A leading apostrophe protects spreadsheet formula prefixes. Escape a literal apostrophe too.
    internal static string Csv(string title){
        Validate(title);
        if(title.Length!=0&&("'=+-@＝＋－＠".IndexOf(title[0])>=0||char.IsWhiteSpace(title[0])))title="'"+title;
        return "\""+title.Replace("\"","\"\"")+"\"";
    }
    internal static string Parse(string field){
        if(field.Length>=2&&field.Length<=2*Limit+3){
            string value=field.Substring(1,field.Length-2).Replace("\"\"","\"");
            if(value.StartsWith("'",StringComparison.Ordinal))value=value.Substring(1);
            if(Csv(value)==field)return value;
        }
        throw new InvalidDataException(I18n.T("Valeur incorrecte dans Etapes.csv."));
    }
    static void UInt(Stream output,uint n){
        for(int i=24;i>=0;i-=8)output.WriteByte((byte)(n>>i));
    }
    // PNG iTXt uses a null-terminated keyword, compression flag and method,
    // language tag, translated keyword and UTF-8 text. CRC covers type and data.
    static void WriteChunk(Stream output,string title){
        var bytes=Utf8.GetBytes("iTXtTitle\0\0\0\0\0"+Validate(title));
        UInt(output,(uint)bytes.Length-4);
        output.Write(bytes,0,bytes.Length);
        uint crc=0xffffffff;
        foreach(byte b in bytes){
            crc^=b;
            for(int i=0;i<8;i++)crc=(crc>>1)^((crc&1)!=0?0xedb88320u:0u);
        }
        UInt(output,~crc);
    }
    static void Copy(Stream input,Stream output,long n,byte[] buffer){
        while(n>0){
            int count=input.Read(buffer,0,(int)Math.Min(n,buffer.Length));
            if(count<=0)throw new EndOfStreamException();
            output.Write(buffer,0,count);n-=count;
        }
    }
    // The destination is a staging file. Keep compressed image data byte-for-byte.
    internal static void Update(string path,string title,bool strip){
        string temp=path+".writing";
        try{
            using(var input=File.OpenRead(path))
            using(var output=File.Open(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
                var buffer=new byte[65536];
                Copy(input,output,8,buffer);
                while(true){
                    if(input.Read(buffer,0,8)!=8)throw new EndOfStreamException();
                    long n=((long)buffer[0]<<24)+(buffer[1]<<16)+(buffer[2]<<8)+buffer[3];
                    if(n+4>input.Length-input.Position)throw new InvalidDataException();
                    string type=Encoding.ASCII.GetString(buffer,4,4);
                    bool text=type=="iTXt"||type=="tEXt"||type=="zTXt";
                    bool remove=strip&&(text||type=="eXIf"||type=="tIME");
                    if(!remove&&text&&n>=6){
                        if(input.Read(buffer,8,6)!=6)throw new EndOfStreamException();
                        input.Position-=6;
                        remove=Encoding.ASCII.GetString(buffer,8,6)=="Title\0";
                    }
                    if(type=="IEND"){
                        if(n!=0)throw new InvalidDataException();
                        if(title.Length!=0)WriteChunk(output,title);
                    }
                    if(remove)input.Position+=n+4;
                    else{output.Write(buffer,0,8);Copy(input,output,n+4,buffer);}
                    if(type=="IEND")break;
                }
            }
            File.Delete(path);File.Move(temp,path);
        }finally{if(File.Exists(temp))File.Delete(temp);}
    }
}

sealed class TitleWindow : FluentForm {
    readonly TextBox value=new TextBox{Dock=DockStyle.Fill,MaxLength=CaptureTitle.Limit};
    readonly CheckBox strip=new CheckBox{Dock=DockStyle.Fill,Text=I18n.T("Retirer les titres et les métadonnées texte, EXIF et date de tous les PNG de la session")};
    internal string Result {get{return value.Text.Trim();}}
    internal bool Strip {get{return strip.Checked;}}
    internal TitleWindow(string initial,int count,bool clear) : base(WindowRole.Titres){
        SuspendLayout();BackColor=Fluent.Canvas;Text=I18n.T("Titre de la capture");
        Font=new Font("Segoe UI",10);AutoScaleDimensions=new SizeF(96,96);AutoScaleMode=AutoScaleMode.Dpi;
        ClientSize=new Size(580,330);StartPosition=FormStartPosition.CenterParent;AutoScroll=true;
        var page=new TableLayoutPanel{Dock=DockStyle.Fill,MinimumSize=new Size(540,320),ColumnCount=1,RowCount=5,Padding=new Padding(16)};
        page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        foreach(int h in new[]{44,40,0,60,48})page.RowStyles.Add(h==0?new RowStyle(SizeType.Percent,100):new RowStyle(SizeType.Absolute,h));
        value.Text=initial??"";value.AccessibleName=Text;
        var accept=new FluentButton{Text=I18n.T("Appliquer"),BackColor=Fluent.Accent,AutoSize=true,Height=34,DialogResult=DialogResult.OK};
        var cancel=new FluentButton{Text=I18n.T("Annuler"),AutoSize=true,Height=34,DialogResult=DialogResult.Cancel};
        var erase=new FluentButton{Text=I18n.T("Effacer le titre"),AutoSize=true,Height=34};
        var actions=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.RightToLeft};
        actions.Controls.AddRange(new Control[]{accept,cancel,erase});
        page.Controls.Add(new Label{Text=Text+"  ·  "+count+(count>1?I18n.T(" images"):I18n.T(" image")),Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleLeft},0,0);
        page.Controls.Add(value,0,1);
        page.Controls.Add(new Label{Text=I18n.T("Le titre remplace celui de la sélection dans Etapes.csv et dans les deux PNG. Il reste lisible même après masquage. Évitez les données sensibles."),Dock=DockStyle.Fill},0,2);
        page.Controls.Add(strip,0,3);page.Controls.Add(actions,0,4);Controls.Add(page);
        AcceptButton=accept;CancelButton=cancel;
        bool edited=initial!=null;
        Action refresh=()=>{value.Enabled=erase.Enabled=!Strip;accept.Enabled=Strip||edited;};
        value.TextChanged+=(s,e)=>{edited=true;refresh();};
        erase.Click+=(s,e)=>{edited=true;value.Clear();refresh();};
        strip.CheckedChanged+=(s,e)=>refresh();strip.Checked=clear;refresh();
        Shown+=(s,e)=>{value.Focus();value.SelectAll();};ResumeLayout(true);
    }
}
