using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

sealed class MarkerStyle : SavedStyle {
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
    internal override Bitmap Sample(){return MarkerWindow.Sample(this,null);}
    internal override string Feature {get{return OpaqueColor.Hex(Ring)+"  "+OpaqueColor.Hex(Fill);}}
    internal override string SizeLabel {get{return Percent+" %";}}
    internal override string Description {
        get{return I18n.T("Cercle ")+OpaqueColor.Hex(Ring)+"   •   "+Thickness+I18n.T(" px   •   Fond ")+OpaqueColor.Hex(Fill)+
            I18n.T("   •   Numéro ")+OpaqueColor.Hex(Ink)+(Automatic?" (auto)":"")+"   •   "+SizeLabel;}
    }
    internal override string Encode(){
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
    internal void Write(string folder){
        if(Encode()==Standard.Encode())return;
        using(var file=new FileStream(Path.Combine(folder,FileName),FileMode.CreateNew,FileAccess.Write,FileShare.None)){
            var data=Encoding.ASCII.GetBytes(Encode());
            file.Write(data,0,data.Length);
        }
    }
}

// Index by CSV number, never by the display order of a selection.
sealed class MarkerPlan {
    readonly Dictionary<int,MarkerStyle> overrides=new Dictionary<int,MarkerStyle>();
    internal readonly MarkerStyle Base;
    internal MarkerPlan(MarkerStyle style){Base=style;}
    internal bool Custom(int number){return overrides.ContainsKey(number);}
    internal bool HasCustom {get{return overrides.Count!=0;}}
    internal MarkerStyle For(int number){
        MarkerStyle value;
        return overrides.TryGetValue(number,out value)?value:Base;
    }
    internal void Set(int number,MarkerStyle style){
        if(number<=0)throw new ArgumentOutOfRangeException("number");
        if(style.Encode()==Base.Encode())overrides.Remove(number);
        else overrides[number]=style;
    }
    internal MarkerPlan Copy(){
        var plan=new MarkerPlan(Base);
        foreach(var pair in overrides)plan.overrides.Add(pair.Key,pair.Value);
        return plan;
    }
    internal bool Same(MarkerPlan other){
        return Base.Encode()==other.Base.Encode()&&overrides.Count==other.overrides.Count&&
            overrides.All(p=>other.For(p.Key).Encode()==p.Value.Encode());
    }
    internal void Validate(IEnumerable<int> numbers){
        if(HasCustom&&numbers.Count(Custom)!=overrides.Count)throw Invalid();
    }
    static IOException Invalid(){
        return new IOException(I18n.T("Style des repères illisible. Vérifiez le fichier Reperes.txt de la session."));
    }
    internal static MarkerPlan Read(string folder,int count){
        string path=Path.Combine(folder,MarkerStyle.FileName);
        if(!File.Exists(path))return null;
        if((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw Invalid();
        using(var file=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read)){
            if(file.Length>96L*(count+1))throw Invalid();
            using(var input=new StreamReader(file,Encoding.ASCII,false)){
                string header=input.ReadLine();
                bool multiple=header!=null&&header.StartsWith("2:",StringComparison.Ordinal);
                var style=MarkerStyle.Decode(multiple?header.Substring(2):header);
                if(style==null)throw Invalid();
                var plan=new MarkerPlan(style);
                string line;
                int previous=0;
                while((line=input.ReadLine())!=null){
                    int colon=line.IndexOf(':'),id;
                    if(!multiple||line.Length>96||colon<1||colon>10||plan.overrides.Count>=count||
                        !Int32.TryParse(line.Substring(0,colon),NumberStyles.None,CultureInfo.InvariantCulture,out id)||id<=previous)
                        throw Invalid();
                    var item=MarkerStyle.Decode(line.Substring(colon+1));
                    if(item==null||item.Encode()==style.Encode())throw Invalid();
                    plan.overrides.Add(id,item);previous=id;
                }
                if(multiple&&!plan.HasCustom)throw Invalid();
                return plan;
            }
        }
    }
    internal void Write(string folder){
        if(!HasCustom){Base.Write(folder);return;}
        using(var file=new FileStream(Path.Combine(folder,MarkerStyle.FileName),FileMode.CreateNew,FileAccess.Write,FileShare.None))
        using(var writer=new StreamWriter(file,Encoding.ASCII)){
            writer.WriteLine("2:"+Base.Encode());
            foreach(var pair in overrides.OrderBy(p=>p.Key))
                writer.WriteLine(pair.Key.ToString(CultureInfo.InvariantCulture)+":"+pair.Value.Encode());
        }
    }
}

sealed partial class MarkerWindow : FluentForm {
    readonly ColorField ring,fill,number,mask;
    readonly CheckBox automatic=new CheckBox{Text=I18n.T("Contraste automatique"),AutoSize=true,Anchor=AnchorStyles.Left};
    readonly NumericUpDown width=Spin(1,10,1),size=Spin(75,200,5);
    readonly PictureBox preview=new PictureBox{Dock=DockStyle.Fill,SizeMode=PictureBoxSizeMode.Zoom};
    readonly Label hint=LabelFor(""),tone=LabelFor("");
    readonly Button apply,reset;
    readonly ComboBox scope;
    readonly bool mixed;
    internal bool WholeSession {get{return scope!=null&&scope.SelectedIndex==1;}}
    internal MarkerStyle Result {get;private set;}
    static NumericUpDown Spin(int min,int max,int step){
        return new NumericUpDown{Minimum=min,Maximum=max,Increment=step,Width=86,Margin=Padding.Empty,
            Anchor=AnchorStyles.Left|AnchorStyles.Right};
    }
    static Label LabelFor(string text){
        return new Label{Text=text,AutoSize=true,Anchor=AnchorStyles.Left,UseMnemonic=false};
    }
    static Button ActionFor(string text,Color color,EventHandler click){
        var b=new FluentButton{Text=text,AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,BackColor=color,
            ForeColor=Color.White,Cursor=Cursors.Hand,Padding=new Padding(9,4,9,4)};
        b.Click+=click;return b;
    }
    internal MarkerWindow(MarkerStyle initial,bool settings,MarkerStyle session=null,int selected=1,bool different=false):base(WindowRole.Annotations){
        mixed=different;
        SuspendLayout();Text="ClickBadge   •   "+(settings?I18n.T("Annotations et masquage"):I18n.T("Personnaliser les repères"));
        Font=new Font("Segoe UI",10);StartPosition=FormStartPosition.CenterParent;
        AutoScaleDimensions=new SizeF(96,96);AutoScaleMode=AutoScaleMode.Dpi;AutoScroll=true;
        BackColor=Fluent.Canvas;ClientSize=new Size(604,546);
        var page=new TableLayoutPanel{Dock=DockStyle.Fill,Padding=new Padding(18,9,18,9),ColumnCount=3,RowCount=11,
            MinimumSize=new Size(552,526)};
        foreach(int w in new[]{164,150,0})page.ColumnStyles.Add(w==0?new ColumnStyle(SizeType.Percent,100):new ColumnStyle(SizeType.Absolute,w));
        foreach(int h in new[]{40,44,0,42,42,42,37,37,44,32,49})
            page.RowStyles.Add(new RowStyle(SizeType.Absolute,h));
        page.RowStyles[2].SizeType=SizeType.Percent;page.RowStyles[2].Height=100;
        var title=LabelFor(settings?I18n.T("Annotations et masquage"):I18n.T("Personnaliser les repères"));title.Font=new Font("Segoe UI",16,FontStyle.Bold);
        page.Controls.Add(title,0,0);page.SetColumnSpan(title,3);
        page.Controls.Add(preview,0,2);page.SetColumnSpan(preview,3);
        ring=new ColorField(I18n.T("Cercle"),initial.Ring);fill=new ColorField(I18n.T("Fond du numéro"),initial.Fill);
        number=new ColorField(I18n.T("Numéro"),initial.Number);
        mask=new ColorField(I18n.T("Masque"),OpaqueColor.DefaultMask);
        var fields=new Control[]{ring,fill,number,width,size,mask};
        string[] labels={I18n.T("Cercle"),I18n.T("Fond du numéro"),I18n.T("Numéro"),I18n.T("Épaisseur (px)"),I18n.T("Taille du badge (%)"),I18n.T("Masque par défaut")};
        for(int i=0;i<(settings?6:5);i++){
            page.Controls.Add(LabelFor(labels[i]),0,i+3);page.Controls.Add(fields[i],1,i+3);fields[i].AccessibleName=labels[i];
        }
        page.Controls.Add(automatic,2,5);
        page.Controls.Add(tone,2,4);
        page.Controls.Add(LabelFor(I18n.T("Couleurs au format #RRGGBB")),2,3);
        page.Controls.Add(hint,0,9);page.SetColumnSpan(hint,3);
        var actions=new FlowLayoutPanel{Dock=DockStyle.Fill,WrapContents=false,FlowDirection=FlowDirection.RightToLeft,Margin=Padding.Empty};
        apply=ActionFor(settings?I18n.T("Enregistrer"):I18n.T("Appliquer"),Fluent.Accent,(s,e)=>{
            if(settings&&(!Result.Save()||!OpaqueColor.SaveMask(mask.Value))){
                MessageBox.Show(this,I18n.T("Enregistrement incomplet. Vérifiez le dossier de préférences."));return;
            }
            DialogResult=DialogResult.OK;
        });
        var cancel=ActionFor(I18n.T("Annuler"),Fluent.Ink,(s,e)=>DialogResult=DialogResult.Cancel);
        reset=ActionFor(I18n.T("Rétablir les valeurs par défaut"),Fluent.Ink,(s,e)=>{
            LoadStyle(settings||WholeSession?MarkerStyle.Standard:session);
            if(settings)mask.Value=Color.Black;
        });
        if(!settings){
            scope=new FluentComboBox{DropDownStyle=ComboBoxStyle.DropDownList,AccessibleName=I18n.T("Appliquer à"),
                Anchor=AnchorStyles.Left|AnchorStyles.Right};
            scope.Items.Add(selected==1?I18n.T("Cette capture"):I18n.T("Sélection (")+selected+I18n.T(" captures)"));
            scope.Items.Add(I18n.T("Toute la session"));
            page.Controls.Add(LabelFor(I18n.T("Appliquer à")),0,8);page.Controls.Add(scope,1,8);page.SetColumnSpan(scope,2);
            scope.SelectedIndexChanged+=(s,e)=>{
                reset.Text=WholeSession?I18n.T("Rétablir les valeurs par défaut"):I18n.T("Reprendre le style de la session");
                UpdateSample();
            };
            scope.SelectedIndex=0;
        }
        actions.Controls.AddRange(new Control[]{apply,cancel,reset});
        page.Controls.Add(actions,0,10);page.SetColumnSpan(actions,3);
        AcceptButton=apply;CancelButton=cancel;Controls.Add(page);
        foreach(var field in new[]{ring,fill,number,mask})field.Changed+=(s,e)=>UpdateSample();
        automatic.CheckedChanged+=(s,e)=>UpdateSample();
        width.ValueChanged+=(s,e)=>UpdateSample();size.ValueChanged+=(s,e)=>UpdateSample();
        BuildLibrary(page,initial);
        LoadStyle(initial);
        Disposed+=(s,e)=>{if(preview.Image!=null)preview.Image.Dispose();if(!settings)mask.Dispose();};
        ResumeLayout(true);
    }
    void LoadStyle(MarkerStyle style){
        ring.Value=style.Ring;fill.Value=style.Fill;number.Value=style.Number;
        automatic.Checked=style.Automatic;width.Value=style.Thickness;size.Value=style.Percent;UpdateSample();
    }
    bool ValidFields {get{return ring.Valid&&fill.Valid&&(automatic.Checked||number.Valid)&&mask.Valid;}}
    void UpdateSample(){
        number.Enabled=!automatic.Checked;
        apply.Enabled=ValidFields;
        hint.Text=!ValidFields?I18n.T("Utilisez six chiffres hexadécimaux après #."):mask.Parent!=null?
            I18n.T("Ces réglages s’appliquent aux prochaines captures et aux prochains masques."):
            WholeSession?I18n.T("Ce choix remplace aussi les styles individuels de la session."):
            mixed?I18n.T("Styles différents. La sélection recevra le style affiché."):
            I18n.T("Seules les captures sélectionnées et conservées seront modifiées.");
        if(!ValidFields){RefreshLibrary();return;}
        Result=new MarkerStyle(ring.Value,fill.Value,number.Value,automatic.Checked,(int)width.Value,(int)size.Value);
        RefreshLibrary();
        tone.Text=automatic.Checked?I18n.T("Numéro automatique • ")+(Result.Ink==Color.White?I18n.T("blanc"):I18n.T("noir")):"";
        var old=preview.Image;
        preview.Image=Sample(Result,mask.Parent==null?(Color?)null:mask.Value);
        if(old!=null)old.Dispose();
    }
    internal static Bitmap Sample(MarkerStyle style,Color? maskColor){
        const int zoom=3;
        var b=new Bitmap(440*zoom,92*zoom);
        using(var g=Graphics.FromImage(b)){
            g.Clear(Color.FromArgb(238,242,248));g.ScaleTransform(zoom,zoom);
            if(maskColor.HasValue)using(var brush=new SolidBrush(maskColor.Value))g.FillRectangle(brush,315,34,92,24);
        }
        CaptureRow.Badge(b,1,style,zoom);Album.Mark(b,new Point(maskColor.HasValue?178:210,46),12,style,zoom);
        return b;
    }
}
