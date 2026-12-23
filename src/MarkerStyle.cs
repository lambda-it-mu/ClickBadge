using System;
using System.IO;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

sealed class MarkerStyle {
    internal const string FileName="Reperes.txt";
    static readonly Color Red=Color.FromArgb(224,44,55);
    internal static readonly MarkerStyle Standard=new MarkerStyle(Red,Red,Color.White,true,4,100);
    internal readonly Color Ring,Fill,Number;
    internal readonly bool Automatic;
    internal readonly int Thickness,Percent;
    internal MarkerStyle(Color ring,Color fill,Color number,bool automatic,int thickness,int percent){
        if(thickness<1||thickness>10||percent<75||percent>200)throw new ArgumentOutOfRangeException();
        Ring=Color.FromArgb(255,ring);Fill=Color.FromArgb(255,fill);Number=Color.FromArgb(255,number);
        Automatic=automatic;Thickness=thickness;Percent=percent;
    }
    static double Linear(byte channel){
        double x=channel/255d;
        return x<=.04045?x/12.92:Math.Pow((x+.055)/1.055,2.4);
    }
    internal Color Ink {
        get{
            if(!Automatic)return Number;
            double light=.2126*Linear(Fill.R)+.7152*Linear(Fill.G)+.0722*Linear(Fill.B);
            return light>=.18?Color.Black:Color.White;
        }
    }
    internal string Encode(){
        return String.Join("|","1",OpaqueColor.Hex(Ring),OpaqueColor.Hex(Fill),OpaqueColor.Hex(Number),
            Automatic?"1":"0",Thickness.ToString(CultureInfo.InvariantCulture),Percent.ToString(CultureInfo.InvariantCulture));
    }
    internal static MarkerStyle Decode(string text){
        var fields=(text??"").Split('|');
        Color ring,fill,number;
        int width,percent;
        if(fields.Length!=7||fields[0]!="1"||!OpaqueColor.Parse(fields[1],out ring)||
            !OpaqueColor.Parse(fields[2],out fill)||!OpaqueColor.Parse(fields[3],out number)||
            (fields[4]!="0"&&fields[4]!="1")||!Int32.TryParse(fields[5],NumberStyles.None,CultureInfo.InvariantCulture,out width)||
            !Int32.TryParse(fields[6],NumberStyles.None,CultureInfo.InvariantCulture,out percent)||
            width<1||width>10||percent<75||percent>200)return null;
        return new MarkerStyle(ring,fill,number,fields[4]=="1",width,percent);
    }
    internal static MarkerStyle Preferred {get{return Decode(LocalPreference.Read("annotations.txt",96))??Standard;}}
    internal bool Save(){return LocalPreference.Write("annotations.txt",Encode());}
    internal static MarkerStyle Read(string folder){
        string path=Path.Combine(folder,FileName);
        if(!File.Exists(path))return null;
        if((File.GetAttributes(path)&FileAttributes.ReparsePoint)==0){
            using(var file=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read)){
                if(file.Length<=96){
                    var data=new byte[(int)file.Length];
                    if(file.Read(data,0,data.Length)==data.Length){
                        var style=Decode(Encoding.ASCII.GetString(data));
                        if(style!=null)return style;
                    }
                }
            }
        }
        throw new IOException("Style des repères illisible. Vérifiez le fichier Reperes.txt de la session.");
    }
    internal void Write(string folder){
        if(Encode()==Standard.Encode())return;
        using(var file=new FileStream(Path.Combine(folder,FileName),FileMode.CreateNew,FileAccess.Write,FileShare.None)){
            var data=Encoding.ASCII.GetBytes(Encode());
            file.Write(data,0,data.Length);
        }
    }
}

sealed class MarkerWindow : FluentForm {
    readonly ColorField ring,fill,number,mask;
    readonly CheckBox automatic=new CheckBox{Text="Contraste automatique",AutoSize=true,Anchor=AnchorStyles.Left};
    readonly NumericUpDown width=Spin(1,10,1),size=Spin(75,200,5);
    readonly PictureBox preview=new PictureBox{Dock=DockStyle.Fill,SizeMode=PictureBoxSizeMode.Zoom};
    readonly Label hint=LabelFor(""),tone=LabelFor("");
    readonly Button apply;
    internal MarkerStyle Result {get;private set;}
    static NumericUpDown Spin(int min,int max,int step){
        return new NumericUpDown{Minimum=min,Maximum=max,Increment=step,Width=86,Anchor=AnchorStyles.Left};
    }
    static Label LabelFor(string text){
        return new Label{Text=text,AutoSize=true,Anchor=AnchorStyles.Left,UseMnemonic=false};
    }
    static Button ActionFor(string text,Color color,EventHandler click){
        var b=new FluentButton{Text=text,AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,BackColor=color,
            ForeColor=Color.White,Cursor=Cursors.Hand,Padding=new Padding(9,4,9,4)};
        b.Click+=click;return b;
    }
    internal MarkerWindow(MarkerStyle initial,bool settings):base(WindowRole.Annotations){
        SuspendLayout();Text="ClickBadge   •   "+(settings?"Annotations et masquage":"Repères de la session");
        Font=new Font("Segoe UI",10);StartPosition=FormStartPosition.CenterParent;
        AutoScaleDimensions=new SizeF(96,96);AutoScaleMode=AutoScaleMode.Dpi;AutoScroll=true;
        BackColor=Fluent.Canvas;ClientSize=new Size(604,settings?502:458);
        var page=new TableLayoutPanel{Dock=DockStyle.Fill,Padding=new Padding(18,9,18,9),ColumnCount=3,RowCount=10,
            MinimumSize=new Size(552,settings?485:441)};
        foreach(int w in new[]{164,150,0})page.ColumnStyles.Add(w==0?new ColumnStyle(SizeType.Percent,100):new ColumnStyle(SizeType.Absolute,w));
        foreach(int h in new[]{40,0,42,42,42,37,37,settings?44:0,32,49})
            page.RowStyles.Add(new RowStyle(SizeType.Absolute,h));
        page.RowStyles[1].SizeType=SizeType.Percent;page.RowStyles[1].Height=100;
        var title=LabelFor(settings?"Annotations et masquage":"Repères de la session");title.Font=new Font("Segoe UI",16,FontStyle.Bold);
        page.Controls.Add(title,0,0);page.SetColumnSpan(title,3);
        page.Controls.Add(preview,0,1);page.SetColumnSpan(preview,3);
        ring=new ColorField("Cercle",initial.Ring);fill=new ColorField("Fond du numéro",initial.Fill);
        number=new ColorField("Numéro",initial.Number);
        mask=new ColorField("Masque",OpaqueColor.DefaultMask);
        var fields=new Control[]{ring,fill,number,width,size,mask};
        string[] labels={"Cercle","Fond du numéro","Numéro","Épaisseur (px)","Taille du badge (%)","Masque par défaut"};
        for(int i=0;i<(settings?6:5);i++){
            page.Controls.Add(LabelFor(labels[i]),0,i+2);page.Controls.Add(fields[i],1,i+2);fields[i].AccessibleName=labels[i];
        }
        page.Controls.Add(automatic,2,4);
        page.Controls.Add(tone,2,3);
        page.Controls.Add(LabelFor("Couleurs au format #RRGGBB"),2,2);
        page.Controls.Add(hint,0,8);page.SetColumnSpan(hint,3);
        var actions=new FlowLayoutPanel{Dock=DockStyle.Fill,WrapContents=false,FlowDirection=FlowDirection.RightToLeft,Margin=Padding.Empty};
        apply=ActionFor(settings?"Enregistrer":"Appliquer",Fluent.Accent,(s,e)=>{
            if(settings&&(!Result.Save()||!OpaqueColor.SaveMask(mask.Value))){
                MessageBox.Show(this,"Enregistrement incomplet. Vérifiez le dossier de préférences.");return;
            }
            DialogResult=DialogResult.OK;
        });
        var cancel=ActionFor("Annuler",Fluent.Ink,(s,e)=>DialogResult=DialogResult.Cancel);
        var reset=ActionFor("Rétablir les valeurs par défaut",Fluent.Ink,(s,e)=>{LoadStyle(MarkerStyle.Standard);mask.Value=Color.Black;});
        actions.Controls.AddRange(new Control[]{apply,cancel,reset});
        page.Controls.Add(actions,0,9);page.SetColumnSpan(actions,3);
        AcceptButton=apply;CancelButton=cancel;Controls.Add(page);
        foreach(var field in new[]{ring,fill,number,mask})field.Changed+=(s,e)=>UpdateSample();
        automatic.CheckedChanged+=(s,e)=>UpdateSample();
        width.ValueChanged+=(s,e)=>UpdateSample();size.ValueChanged+=(s,e)=>UpdateSample();
        LoadStyle(initial);
        Disposed+=(s,e)=>{if(preview.Image!=null)preview.Image.Dispose();if(!settings)mask.Dispose();};
        ResumeLayout(true);
    }
    void LoadStyle(MarkerStyle style){
        ring.Value=style.Ring;fill.Value=style.Fill;number.Value=style.Number;
        automatic.Checked=style.Automatic;width.Value=style.Thickness;size.Value=style.Percent;UpdateSample();
    }
    void UpdateSample(){
        number.Enabled=!automatic.Checked;
        apply.Enabled=ring.Valid&&fill.Valid&&(automatic.Checked||number.Valid)&&mask.Valid;
        hint.Text=!apply.Enabled?"Utilisez six chiffres hexadécimaux après #.":mask.Parent!=null?
            "Ces réglages s’appliquent aux prochaines captures et aux prochains masques.":
            "Les repères seront régénérés à l’enregistrement de cette session.";
        if(!apply.Enabled)return;
        Result=new MarkerStyle(ring.Value,fill.Value,number.Value,automatic.Checked,(int)width.Value,(int)size.Value);
        tone.Text=automatic.Checked?"Numéro automatique • "+(Result.Ink==Color.White?"blanc":"noir"):"";
        const int zoom=3;
        var b=new Bitmap(440*zoom,92*zoom);
        using(var g=Graphics.FromImage(b)){
            g.Clear(Color.FromArgb(238,242,248));g.ScaleTransform(zoom,zoom);
            if(mask.Parent!=null)using(var brush=new SolidBrush(mask.Value))g.FillRectangle(brush,315,34,92,24);
        }
        CaptureRow.Badge(b,1,Result,zoom);Album.Mark(b,new Point(178,46),12,Result,zoom);
        var old=preview.Image;preview.Image=b;if(old!=null)old.Dispose();
    }
}
