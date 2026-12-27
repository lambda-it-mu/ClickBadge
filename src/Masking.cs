using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Windows.Forms;

// A blank replacement is an opaque RGB mask. Only the operator's fictional
// text and an opaque palette are used to paint a replacement, never source pixels.
enum ZoneStyle { White,LightGray,Dark }

sealed class MaskZone {
    public readonly Rectangle Bounds;
    public readonly string Value;
    public readonly ZoneStyle Style;
    public readonly bool Automatic;
    public readonly Color Tint;
    public MaskZone Recolor(Color tint){return HasText?this:new MaskZone(Bounds,Value,Style,Automatic,tint);}
    public bool HasText {get{return !String.IsNullOrWhiteSpace(Value);}}
    public MaskZone(Rectangle bounds,string value="",ZoneStyle style=ZoneStyle.White,bool automatic=false,Color? tint=null){
        Bounds=bounds;Value=value??"";Style=style;Automatic=automatic;Tint=Color.FromArgb(255,tint??Color.Black);
    }
    public MaskZone At(Rectangle bounds){return new MaskZone(bounds,Value,Style,Automatic,Tint);}
    public void Paint(Graphics g,Rectangle bounds){
        if(!HasText){using(var cover=new SolidBrush(Tint))g.FillRectangle(cover,bounds);return;}
        var state=g.Save();
        try{
            g.SetClip(bounds,CombineMode.Intersect);
            Color bg=Style==ZoneStyle.Dark?Color.FromArgb(29,42,58):
                Style==ZoneStyle.LightGray?Color.FromArgb(239,243,247):Color.White;
            using(var paper=new SolidBrush(bg))g.FillRectangle(paper,bounds);
            // Fit the actual glyph outlines, including accents and descenders.
            // Clip to the zone and paint after clearing every covered pixel.
            using(var family=new FontFamily("Segoe UI"))
            using(var glyphs=new GraphicsPath())
            using(var format=StringFormat.GenericTypographic){
                format.FormatFlags|=StringFormatFlags.NoWrap;
                glyphs.AddString(Value,family,(int)FontStyle.Regular,32f,Point.Empty,format);
                var ink=glyphs.GetBounds();
                if(ink.Width<=0||ink.Height<=0)return;
                float margin=Math.Min(bounds.Width*.08f,bounds.Height*.14f);
                float scale=Math.Min((bounds.Width-2*margin)/ink.Width,bounds.Height*.62f/ink.Height);
                scale=Math.Min(scale,bounds.Height*.72f/32f);
                float x=bounds.X+margin-scale*ink.X;
                float y=bounds.Y+(bounds.Height-scale*ink.Height)/2f-scale*ink.Y;
                using(var matrix=new Matrix(scale,0,0,scale,x,y))glyphs.Transform(matrix);
                g.SmoothingMode=SmoothingMode.AntiAlias;
                using(var pen=new SolidBrush(Style==ZoneStyle.Dark?Color.White:Color.FromArgb(27,48,68)))
                    g.FillPath(pen,glyphs);
            }
        }finally{g.Restore(state);}
    }
}

// Coordinates belong to the visible source before any pending crop. Round outwards
// so a partially covered pixel is never exposed by proportional scaling.
sealed class MaskPlan {
    readonly Size reference;
    readonly MaskZone[] zones;
    public int Count {get{return zones.Length;}}
    public bool HasOcr {get{return zones.Any(z=>z.Automatic);}}
    // A session-wide manual edit must not flatten moving OCR data into fixed coordinates.
    public static MaskPlan FixedForOther(MaskPlan target,MaskPlan edited){
        if(target==null||!target.HasOcr){
            if(edited==null||!edited.HasOcr)return edited;
            var manual=edited.zones.Where(z=>!z.Automatic).ToArray();
            return manual.Length==0?null:new MaskPlan(edited.reference,manual);
        }
        var merged=target.zones.Where(z=>z.Automatic).ToList();
        if(edited!=null)merged.AddRange(edited.MapZones(target.reference).Where(z=>!z.Automatic));
        return new MaskPlan(target.reference,merged);
    }
    public int TextCount {get{return zones.Count(z=>z.HasText);}}
    internal MaskPlan Recolor(Color tint){return new MaskPlan(reference,zones.Select(z=>z.Recolor(tint)));}
    public MaskPlan(Size size,IEnumerable<Rectangle> boxes):this(size,boxes.Select(b=>new MaskZone(b))){}
    public MaskPlan(Size size,IEnumerable<MaskZone> boxes){
        reference=size;
        zones=boxes.ToArray();
        if(zones.Length==0)throw new ArgumentException(I18n.T("Ajoutez au moins une zone."));
        foreach(var box in zones.Select(z=>z.Bounds))
            if(box.Left<0||box.Top<0||box.Width<1||box.Height<1||
               (long)box.Left+box.Width>size.Width||(long)box.Top+box.Height>size.Height)
                throw new ArgumentException(I18n.T("Zone de masquage hors de l’image."));
    }
    static int Scale(int n,int size,int basis,bool up){
        return (int)(((long)n*size+(up?basis-1:0))/basis);
    }
    public IEnumerable<Rectangle> Map(Size size){
        return MapZones(size).Select(z=>z.Bounds);
    }
    public IEnumerable<MaskZone> MapZones(Size size){
        foreach(var zone in zones){
            var b=zone.Bounds;
            yield return zone.At(Rectangle.FromLTRB(Scale(b.Left,size.Width,reference.Width,false),
                Scale(b.Top,size.Height,reference.Height,false),Scale(b.Right,size.Width,reference.Width,true),
                Scale(b.Bottom,size.Height,reference.Height,true)));
        }
    }
    // A fresh opaque raster carries neither the source PNG metadata nor a removable overlay.
    public Bitmap Render(Bitmap raw,Rectangle visible,Rectangle crop){
        var output=new Bitmap(crop.Width,crop.Height,PixelFormat.Format32bppRgb);
        try{
            using(var g=Graphics.FromImage(output)){
                g.DrawImageUnscaled(raw,-crop.X,-crop.Y);
                foreach(var zone in MapZones(visible.Size)){
                    var local=zone.Bounds;
                    local.Offset(visible.Left-crop.Left,visible.Top-crop.Top);
                    zone.Paint(g,local);
                }
            }
            return output;
        }catch{output.Dispose();throw;}
    }
}

sealed class MaskCanvas : ImageCanvas {
    readonly List<MaskZone> zones=new List<MaskZone>();
    readonly Stack<Tuple<MaskZone[],int>> history=new Stack<Tuple<MaskZone[],int>>();
    int selected=-1;
    bool typing;
    public int Selection {get{return selected;}}
    public MaskZone Current {get{return selected<0?null:zones[selected];}}
    public int TextCount {get{return zones.Count(z=>z.HasText);}}
    readonly Rectangle? crop;
    Point? start;
    Rectangle draft;
    public int Count {get{return zones.Count;}}
    public bool CanUndo {get{return history.Count!=0;}}
    public event EventHandler Changed;
    public MaskCanvas(Bitmap bitmap,MaskPlan existing,Rectangle? frame):base(bitmap){
        AccessibleName=I18n.T("Zones à masquer ou à remplacer");
        crop=frame;
        if(existing!=null){zones.AddRange(existing.MapZones(bitmap.Size));selected=0;}
    }
    public MaskPlan Plan(){return Count==0?null:new MaskPlan(image.Size,zones);}
    void Remember(){
        history.Push(Tuple.Create(zones.ToArray(),selected));typing=false;
    }
    public void Choose(int index){
        if(index<0||index>=Count)return;
        selected=index;typing=false;Notify();
    }
    public void Edit(string value,ZoneStyle style){
        var old=Current;
        if(old==null||(old.Value==value&&old.Style==style))return;
        bool textEdit=style==old.Style;
        if(!typing||!textEdit)Remember();
        typing=textEdit;
        zones[selected]=new MaskZone(old.Bounds,value,style,old.Automatic,old.Tint);
        Notify();
    }
    internal Color NextTint=OpaqueColor.DefaultMask;
    internal Action<Color> Sample;
    internal void Recolor(Color tint,bool all){
        NextTint=tint;
        if(!zones.Where((z,i)=>all||i==selected).Any(z=>!z.HasText&&z.Tint.ToArgb()!=tint.ToArgb()))return;
        Remember();
        for(int i=0;i<zones.Count;i++)if(all||i==selected)zones[i]=zones[i].Recolor(tint);
        Notify();
    }
    void Notify(){
        Invalidate();
        if(Changed!=null)Changed(this,EventArgs.Empty);
    }
    public void Undo(){
        if(!CanUndo)return;
        var previous=history.Pop();
        zones.Clear();zones.AddRange(previous.Item1);selected=previous.Item2;typing=false;Notify();
    }
    public void ClearZones(){
        if(Count==0)return;
        Remember();zones.Clear();selected=-1;Notify();
    }
    protected override void OnMouseDown(MouseEventArgs e){
        base.OnMouseDown(e);
        if(start.HasValue||!View.Contains(e.Location))return;
        if(Sample!=null){
            var pick=Sample;Sample=null;
            if(e.Button==MouseButtons.Left){
                var v=View;
                int x=Limit((int)((e.X-v.Left)*image.Width/v.Width),0,image.Width-1);
                int y=Limit((int)((e.Y-v.Top)*image.Height/v.Height),0,image.Height-1);
                pick(image.GetPixel(x,y));
            }
            Notify();return;
        }
        if(e.Button==MouseButtons.Right){
            int index=zones.FindLastIndex(z=>OnScreen(z.Bounds).Contains(e.Location));
            if(index>=0){Remember();zones.RemoveAt(index);selected=Math.Min(index,Count-1);Notify();}
        }else if(e.Button==MouseButtons.Left){
            start=e.Location;draft=Rectangle.Empty;Capture=true;
        }
    }
    Rectangle DragBox(Point current){
        var p=start.Value;
        if(p.X==current.X||p.Y==current.Y)return Rectangle.Empty;
        var view=View;
        double sx=image.Width/(double)view.Width,sy=image.Height/(double)view.Height;
        return Rectangle.FromLTRB(
            Limit((int)Math.Floor((Math.Min(p.X,current.X)-view.Left)*sx),0,image.Width),
            Limit((int)Math.Floor((Math.Min(p.Y,current.Y)-view.Top)*sy),0,image.Height),
            Limit((int)Math.Ceiling((Math.Max(p.X,current.X)-view.Left)*sx),0,image.Width),
            Limit((int)Math.Ceiling((Math.Max(p.Y,current.Y)-view.Top)*sy),0,image.Height));
    }
    protected override void OnMouseMove(MouseEventArgs e){
        base.OnMouseMove(e);
        if(start.HasValue){draft=DragBox(e.Location);Invalidate();}
    }
    protected override void OnMouseUp(MouseEventArgs e){
        if(start.HasValue&&e.Button==MouseButtons.Left){
            var box=DragBox(e.Location);
            int hit=zones.FindLastIndex(z=>OnScreen(z.Bounds).Contains(start.Value));
            if(hit>=0&&Math.Abs(start.Value.X-e.X)<=2*Unit&&Math.Abs(start.Value.Y-e.Y)<=2*Unit){
                selected=hit;typing=false;
            }else if(box.Width>0&&box.Height>0){
                Remember();zones.Add(new MaskZone(box,tint:NextTint));selected=Count-1;
            }
            start=null;draft=Rectangle.Empty;Capture=false;Notify();
        }
        base.OnMouseUp(e);
    }
    protected override void OnMouseCaptureChanged(EventArgs e){
        base.OnMouseCaptureChanged(e);
        if(!Capture){start=null;draft=Rectangle.Empty;Invalidate();}
    }
    protected override void OnPaint(PaintEventArgs e){
        base.OnPaint(e);
        var g=e.Graphics;
        g.DrawImage(image,View);
        var state=g.Save();
        try{
            g.TranslateTransform(View.Left,View.Top);
            g.ScaleTransform(View.Width/image.Width,View.Height/image.Height);
            foreach(var zone in zones)zone.Paint(g,zone.Bounds);
            if(!draft.IsEmpty)using(var cover=new SolidBrush(NextTint))g.FillRectangle(cover,draft);
        }finally{g.Restore(state);}
        if(crop.HasValue){
            using(var outside=new Region(View))
            using(var shade=new SolidBrush(Color.FromArgb(155,7,18,35))){
                outside.Exclude(OnScreen(crop.Value));g.FillRegion(shade,outside);
            }
        }
        using(var outline=new Pen(Color.FromArgb(0,160,143),1.4f*Unit))
        using(var active=new Pen(Color.FromArgb(15,107,198),2.3f*Unit)){
            foreach(var zone in zones)if(zone!=Current)Outline(g,outline,zone.Bounds);
            if(Current!=null)Outline(g,active,Current.Bounds);
            if(!draft.IsEmpty)Outline(g,active,draft);
        }
    }
    void Outline(Graphics g,Pen outline,Rectangle box){
        var f=OnScreen(box);
        g.DrawRectangle(outline,f.X,f.Y,f.Width,f.Height);
    }
}

sealed class MaskWindow : FluentForm {
    readonly MaskCanvas canvas;
    readonly Label status;
    readonly Button undo,clear,single,all;
    readonly ComboBox selector=new FluentComboBox{DropDownStyle=ComboBoxStyle.DropDownList,AccessibleName=I18n.T("Zone active")};
    readonly ComboBox palette=new FluentComboBox{DropDownStyle=ComboBoxStyle.DropDownList,AccessibleName=I18n.T("Couleur du fond")};
    readonly TextBox replacement=new TextBox{MaxLength=512,AccessibleName=I18n.T("Texte fictif de la zone")};
    readonly Button examples;
    bool updating;
    readonly bool hadMasks;
    readonly ColorField tint=new ColorField(I18n.T("Masque"),OpaqueColor.DefaultMask);
    readonly Button pipette;
    internal Color? SessionTint {get;private set;}
    public MaskPlan Result {get;private set;}
    public bool ForAll {get;private set;}
    static Color Ink {get{return Fluent.Ink;}}
    static Color Blue {get{return Fluent.Accent;}}
    static Color Teal {get{return Fluent.Success;}}
    static Label Caption(string text){
        return new Label{Text=text,AutoSize=true,Anchor=AnchorStyles.Left,UseMnemonic=false,Margin=new Padding(5)};
    }
    static Button ActionFor(string text,Color color,EventHandler click){
        var button=new FluentButton{Text=text,ForeColor=Color.White,BackColor=color,Font=new Font("Segoe UI Semibold",9.5f),
            FlatStyle=FlatStyle.Flat,AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,Padding=new Padding(9,5,9,5),Cursor=Cursors.Hand};
        button.FlatAppearance.BorderSize=0;button.Click+=click;return button;
    }
    public MaskWindow(Shot shot,MaskPlan existing,Rectangle? frame,string caption) : base(WindowRole.Masquage){
        hadMasks=existing!=null;
        SuspendLayout();Text=I18n.T("ClickBadge   •   Masquer ou remplacer");
        Font=new Font("Segoe UI",10f);
        AutoScaleDimensions=new SizeF(96,96);AutoScaleMode=AutoScaleMode.Dpi;
        ClientSize=new Size(1024,674);StartPosition=FormStartPosition.CenterParent;
        ForeColor=Ink;BackColor=Fluent.Canvas;AutoScroll=true;
        var page=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=8,Padding=new Padding(16,10,16,10),MinimumSize=new Size(900,480)};
        page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        foreach(int h in new[]{42,32,0,48,44,43,32,49})page.RowStyles.Add(h==0?new RowStyle(SizeType.Percent,100):new RowStyle(SizeType.Absolute,h));
        var title=Caption(I18n.T("Masquer ou remplacer   /   ")+caption+"   •   "+shot.Image.Width+" × "+shot.Image.Height+" px");
        title.Font=new Font("Segoe UI",15,FontStyle.Bold);page.Controls.Add(title,0,0);
        page.Controls.Add(Caption(I18n.T("Tracez une zone ou cliquez dessus pour modifier son texte. Un clic droit retire la zone. Laissez une marge autour des données.")),0,1);
        canvas=new MaskCanvas(shot.Image,existing,frame);page.Controls.Add(canvas,0,2);
        var editor=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=5,RowCount=1,Margin=Padding.Empty};
        editor.RowStyles.Add(new RowStyle(SizeType.Percent,100));
        foreach(int width in new[]{120,-1,0,-1,154})editor.ColumnStyles.Add(width<0?new ColumnStyle(SizeType.AutoSize):
            width==0?new ColumnStyle(SizeType.Percent,100):new ColumnStyle(SizeType.Absolute,width));
        palette.Items.AddRange(new object[]{I18n.T("Fond blanc"),I18n.T("Fond gris clair"),I18n.T("Fond sombre")});
        foreach(Control field in new Control[]{selector,replacement,palette})field.Anchor=AnchorStyles.Left|AnchorStyles.Right;
        var menu=new ContextMenuStrip();
        foreach(string value in new[]{"Durand DUPONT","durand.dupont@example.org","192.0.2.42","12345-jdoe","DEMO-4826-7315"}){
            var item=menu.Items.Add(value);
            item.Click+=(s,e)=>{replacement.Text=((ToolStripItem)s).Text;replacement.Focus();replacement.SelectAll();};
        }
        examples=ActionFor(I18n.T("Exemples ▾"),Blue,(s,e)=>menu.Show(examples,0,examples.Height));
        examples.Anchor=AnchorStyles.Left;Disposed+=(s,e)=>menu.Dispose();
        editor.Controls.Add(selector,0,0);editor.Controls.Add(Caption(I18n.T("Texte fictif")),1,0);
        editor.Controls.Add(replacement,2,0);editor.Controls.Add(examples,3,0);editor.Controls.Add(palette,4,0);
        page.Controls.Add(editor,0,3);
        selector.SelectedIndexChanged+=(s,e)=>{if(!updating)canvas.Choose(selector.SelectedIndex);};
        replacement.TextChanged+=(s,e)=>UpdateZone();
        palette.SelectedIndexChanged+=(s,e)=>UpdateZone();
        var edits=new FlowLayoutPanel{Dock=DockStyle.Fill,WrapContents=false,Margin=Padding.Empty};
        undo=ActionFor(I18n.T("Annuler le geste  (Ctrl+Z)"),Ink,(s,e)=>canvas.Undo());
        clear=ActionFor(I18n.T("Tout effacer"),Ink,(s,e)=>canvas.ClearZones());
        status=Caption("");status.Font=new Font("Segoe UI",10,FontStyle.Bold);status.ForeColor=Teal;
        edits.Controls.AddRange(new Control[]{undo,clear,status});page.Controls.Add(edits,0,5);
        var colors=new FlowLayoutPanel{Dock=DockStyle.Fill,WrapContents=false,Margin=Padding.Empty};
        var presets=new ContextMenuStrip();
        foreach(var pair in new[]{Tuple.Create(I18n.T("Noir"),Color.Black),Tuple.Create(I18n.T("Blanc"),Color.White),
            Tuple.Create(I18n.T("Gris clair"),Color.FromArgb(239,243,247)),Tuple.Create(I18n.T("Anthracite"),Color.FromArgb(45,48,53))}){
            var item=presets.Items.Add(pair.Item1);
            item.Click+=(s,e)=>tint.Value=pair.Item2;
        }
        Disposed+=(s,e)=>presets.Dispose();
        var preset=ActionFor(I18n.T("Palette ▾"),Ink,(s,e)=>{var b=(Button)s;presets.Show(b,0,b.Height);});
        pipette=ActionFor(I18n.T("Pipette"),Ink,(s,e)=>{
            if(canvas.Sample==null)canvas.Sample=c=>tint.Value=c;
            else canvas.Sample=null;
            RefreshStatus();
        });
        var capture=ActionFor(I18n.T("Tous les masques"),Blue,(s,e)=>{if(tint.Valid)canvas.Recolor(tint.Value,true);});
        var session=ActionFor(I18n.T("Couleur sur la session…"),Teal,(s,e)=>{
            if(!tint.Valid)return;
            if(MessageBox.Show(this,I18n.T("Appliquer cette couleur à tous les masques en attente, y compris les masques OCR ? Les textes et les positions sont conservés."),
                I18n.T("Couleur de la session"),MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
            SessionTint=tint.Value;canvas.Recolor(tint.Value,true);Accept(false);
        });
        tint.Changed+=(s,e)=>{
            if(updating)return;
            if(tint.Valid)canvas.Recolor(tint.Value,false);
            RefreshStatus();
        };
        colors.Controls.AddRange(new Control[]{Caption(I18n.T("Masque")),tint,preset,pipette,capture,session});
        page.Controls.Add(colors,0,4);
        page.Controls.Add(Caption(I18n.T("Texte vide = masque opaque. Cliquez sur la couleur ou saisissez #RRGGBB. La pipette lit l’image d’origine.")),0,6);
        var actions=new FlowLayoutPanel{Dock=DockStyle.Fill,WrapContents=false,FlowDirection=FlowDirection.RightToLeft,Margin=Padding.Empty};
        single=ActionFor(I18n.T("Cette capture"),Blue,(s,e)=>Accept(false));
        all=ActionFor(existing!=null&&existing.HasOcr?I18n.T("Zones manuelles sur toute la session"):I18n.T("Toute la session"),Teal,(s,e)=>Accept(true));
        var cancel=ActionFor(I18n.T("Annuler"),Ink,(s,e)=>DialogResult=DialogResult.Cancel);CancelButton=cancel;
        actions.Controls.AddRange(new Control[]{all,single,cancel});page.Controls.Add(actions,0,7);
        Controls.Add(page);canvas.Changed+=(s,e)=>RefreshStatus();RefreshStatus();ResumeLayout(true);
    }
    protected override bool ProcessCmdKey(ref Message msg,Keys key){
        if(key==(Keys.Control|Keys.Z)){canvas.Undo();return true;}
        return base.ProcessCmdKey(ref msg,key);
    }
    void UpdateZone(){
        if(!updating&&palette.SelectedIndex>=0)canvas.Edit(replacement.Text,(ZoneStyle)palette.SelectedIndex);
    }
    void RefreshStatus(){
        updating=true;
        try{
            var zone=canvas.Current;
            while(selector.Items.Count<canvas.Count)selector.Items.Add(I18n.T("Zone ")+(selector.Items.Count+1));
            while(selector.Items.Count>canvas.Count)selector.Items.RemoveAt(selector.Items.Count-1);
            selector.SelectedIndex=canvas.Selection;
            selector.Enabled=examples.Enabled=replacement.Enabled=palette.Enabled=zone!=null;
            string value=zone==null?"":zone.Value;
            if(replacement.Text!=value){replacement.Text=value;replacement.SelectionStart=value.Length;}
            palette.SelectedIndex=zone==null?0:(int)zone.Style;
            if(tint.Valid&&zone!=null&&!zone.HasText&&tint.Value.ToArgb()!=zone.Tint.ToArgb())tint.Value=zone.Tint;
            pipette.Text=canvas.Sample==null?I18n.T("Pipette"):I18n.T("Annuler");
            palette.Enabled=zone!=null&&zone.HasText;
        }finally{updating=false;}
        int text=canvas.TextCount,black=canvas.Count-text;
        status.Text=!tint.Valid?I18n.T("  Saisissez une couleur #RRGGBB."):canvas.Sample!=null?I18n.T("  Cliquez sur la couleur à prélever dans l’image."):canvas.Count==0?I18n.T("  Tracez une première zone."):
            "  "+text+(text>1?I18n.T(" textes fictifs"):I18n.T(" texte fictif"))+"   •   "+black+(black>1?I18n.T(" masques opaques"):I18n.T(" masque opaque"))+
            (canvas.Current.Automatic?I18n.T("   •   Zone OCR de cette capture"):I18n.T("   •   Zone active en bleu"));
        undo.Enabled=canvas.CanUndo;clear.Enabled=canvas.Count>0;
        single.Enabled=all.Enabled=tint.Valid&&(hadMasks||canvas.Count>0);
    }
    void Accept(bool batch){
        ForAll=batch;Result=canvas.Plan();DialogResult=DialogResult.OK;
    }
}
