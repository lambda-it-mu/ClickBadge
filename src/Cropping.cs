using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

// Pixel coordinates are relative to the already verified, visible image.
// Right and bottom are exclusive. Cropping never stretches the remaining pixels.
sealed class CropPlan {
    public readonly Size Reference;
    public readonly Rectangle Frame;
    public readonly bool Proportional;
    public CropPlan(Size reference,Rectangle frame,bool proportional){
        Reference=reference; Frame=frame; Proportional=proportional;
        if(reference.Width<=0 || reference.Height<=0 || !new Rectangle(Point.Empty,reference).Contains(frame))
            throw new InvalidDataException(I18n.T("Le cadre dépasse l’image."));
        Region(reference);
    }
    static int Scale(int margin,int size,int reference){
        return (int)(((long)margin*size+reference/2)/reference);
    }
    public Rectangle Region(Size size){
        int l=Frame.Left,t=Frame.Top,r=Reference.Width-Frame.Right,b=Reference.Height-Frame.Bottom;
        if(Proportional){
            l=Scale(l,size.Width,Reference.Width);r=Scale(r,size.Width,Reference.Width);
            t=Scale(t,size.Height,Reference.Height);b=Scale(b,size.Height,Reference.Height);
        }
        var result=Rectangle.FromLTRB(l,t,size.Width-r,size.Height-b);
        if(result.Width<Math.Min(120,size.Width)||result.Height<Math.Min(64,size.Height))
            throw new InvalidDataException(I18n.T("Cadre trop petit. Conservez au moins 120 × 64 px ou réduisez les marges."));
        return result;
    }
    public void Validate(Rectangle visible,Point? point){
        var box=Region(visible.Size);box.Offset(visible.Location);
        if(point.HasValue&&!box.Contains(point.Value))
            throw new InvalidDataException(I18n.T("Le cadre exclut le centre du clic. Élargissez-le ou retirez cette capture."));
    }
}

abstract class ImageCanvas : Control {
    protected readonly Bitmap image;
    protected ImageCanvas(Bitmap bitmap){
        image=bitmap;
        Dock=DockStyle.Fill;BackColor=Color.FromArgb(32,48,66);
        DoubleBuffered=true;ResizeRedraw=true;Cursor=Cursors.Cross;
        Margin=Padding.Empty;
    }
    protected float Unit {get{return Math.Max(1f,Font.Height/18f);}}
    internal RectangleF View{
        get{
            float gap=12*Unit;
            float zoom=Math.Max(0.001f,Math.Min((Width-2*gap)/image.Width,(Height-2*gap)/image.Height));
            float w=image.Width*zoom,h=image.Height*zoom;
            return new RectangleF((Width-w)/2f,(Height-h)/2f,w,h);
        }
    }
    protected RectangleF OnScreen(Rectangle box){
        var v=View;
        return new RectangleF(v.X+box.Left*v.Width/image.Width,v.Y+box.Top*v.Height/image.Height,
            box.Width*v.Width/image.Width,box.Height*v.Height/image.Height);
    }
    protected static int Limit(int x,int lo,int hi){return Math.Max(lo,Math.Min(x,hi));}
    protected Point Pixel(Point p){
        var v=View;
        return new Point(Limit((int)Math.Round((p.X-v.Left)*image.Width/v.Width),0,image.Width),
                         Limit((int)Math.Round((p.Y-v.Top)*image.Height/v.Height),0,image.Height));
    }
}

sealed class CropCanvas : ImageCanvas {
    readonly Point? point;
    public Rectangle Frame {get;private set;}
    public event EventHandler Changed;
    const int LeftEdge=1,RightEdge=2,TopEdge=4,BottomEdge=8,Pan=16,NewBox=32;
    int drag;
    Point start;
    Rectangle original;
    public CropCanvas(Bitmap bitmap,Point? click):base(bitmap){
        point=click;
        Frame=new Rectangle(Point.Empty,bitmap.Size);
        AccessibleName=I18n.T("Zone à conserver");
    }
    public void SelectFrame(Rectangle box){
        Frame=Rectangle.Intersect(new Rectangle(Point.Empty,image.Size),box);
        Invalidate();
        if(Changed!=null)Changed(this,EventArgs.Empty);
    }
    int Grip(Point p){
        var f=OnScreen(Frame);float hit=7*Unit;
        if(p.X<f.Left-hit||p.X>f.Right+hit||p.Y<f.Top-hit||p.Y>f.Bottom+hit)return NewBox;
        int x=Math.Abs(p.X-f.Left)<=hit?LeftEdge:Math.Abs(p.X-f.Right)<=hit?RightEdge:0;
        int y=Math.Abs(p.Y-f.Top)<=hit?TopEdge:Math.Abs(p.Y-f.Bottom)<=hit?BottomEdge:0;
        if((x|y)!=0)return x|y;
        return (ModifierKeys&Keys.Shift)!=0?Pan:NewBox;
    }
    protected override void OnMouseDown(MouseEventArgs e){
        base.OnMouseDown(e);
        if(e.Button!=MouseButtons.Left)return;
        drag=Grip(e.Location);original=Frame;start=Pixel(e.Location);
        Capture=true;
    }
    void Adjust(Point mouse){
        var p=Pixel(mouse);
        int dx=p.X-start.X,dy=p.Y-start.Y;
        var f=original;
        if(drag==Pan){
            f.X=Limit(f.X+dx,0,image.Width-f.Width);
            f.Y=Limit(f.Y+dy,0,image.Height-f.Height);
        }else if(drag==NewBox){
            if(dx==0||dy==0)return;
            f=Rectangle.FromLTRB(Math.Min(p.X,start.X),Math.Min(p.Y,start.Y),Math.Max(p.X,start.X),Math.Max(p.Y,start.Y));
        }else{
            int l=f.Left,t=f.Top,r=f.Right,b=f.Bottom;
            if((drag&LeftEdge)!=0)l=Limit(l+dx,0,r-1);
            if((drag&RightEdge)!=0)r=Limit(r+dx,l+1,image.Width);
            if((drag&TopEdge)!=0)t=Limit(t+dy,0,b-1);
            if((drag&BottomEdge)!=0)b=Limit(b+dy,t+1,image.Height);
            f=Rectangle.FromLTRB(l,t,r,b);
        }
        SelectFrame(f);
    }
    protected override void OnMouseMove(MouseEventArgs e){
        base.OnMouseMove(e);
        if(drag!=0){Adjust(e.Location);return;}
        switch(Grip(e.Location)){
            case LeftEdge:case RightEdge:Cursor=Cursors.SizeWE;break;
            case TopEdge:case BottomEdge:Cursor=Cursors.SizeNS;break;
            case LeftEdge|TopEdge:case RightEdge|BottomEdge:Cursor=Cursors.SizeNWSE;break;
            case LeftEdge|BottomEdge:case RightEdge|TopEdge:Cursor=Cursors.SizeNESW;break;
            case Pan:Cursor=Cursors.SizeAll;break;
            default:Cursor=Cursors.Cross;break;
        }
    }
    protected override void OnMouseUp(MouseEventArgs e){
        base.OnMouseUp(e);
        if(drag==0||e.Button!=MouseButtons.Left)return;
        Adjust(e.Location);drag=0;Capture=false;
    }
    protected override void OnMouseCaptureChanged(EventArgs e){
        base.OnMouseCaptureChanged(e);if(!Capture)drag=0;
    }
    protected override void OnPaint(PaintEventArgs e){
        base.OnPaint(e);
        var g=e.Graphics;var v=View;var f=OnScreen(Frame);
        g.InterpolationMode=InterpolationMode.HighQualityBicubic;
        g.DrawImage(image,v);
        using(var dim=new SolidBrush(Color.FromArgb(158,7,18,35)))
        using(var outside=new Region(v)){
            outside.Exclude(f);g.FillRegion(dim,outside);
        }
        bool valid=!point.HasValue||Frame.Contains(point.Value);
        using(var border=new Pen(valid?Color.FromArgb(0,164,147):Color.FromArgb(220,51,53),2*Unit)){
            g.DrawRectangle(border,f.X,f.Y,f.Width,f.Height);
            float s=4*Unit;
            foreach(float x in new[]{f.Left,f.Left+f.Width/2,f.Right})
                foreach(float y in new[]{f.Top,f.Top+f.Height/2,f.Bottom}){
                    if(x!=f.Left&&x!=f.Right&&y!=f.Top&&y!=f.Bottom)continue;
                    g.FillRectangle(Brushes.White,x-s,y-s,2*s,2*s);
                    g.DrawRectangle(border,x-s,y-s,2*s,2*s);
                }
        }
        if(point.HasValue){
            var dot=OnScreen(new Rectangle(point.Value,new Size(1,1)));
            float x=dot.Left+dot.Width/2,y=dot.Top+dot.Height/2,r=10*Unit;
            g.SmoothingMode=SmoothingMode.AntiAlias;
            using(var white=new Pen(Color.White,5*Unit))
            using(var red=new Pen(Color.FromArgb(210,38,53),2.6f*Unit)){
                g.DrawEllipse(white,x-r,y-r,2*r,2*r);g.DrawEllipse(red,x-r,y-r,2*r,2*r);
                g.FillEllipse(Brushes.Crimson,x-2*Unit,y-2*Unit,4*Unit,4*Unit);
            }
        }
    }
}

// The caller owns the verified source image. Edits remain in memory until the sort is saved.
sealed class CropWindow : FluentForm {
    readonly Shot source;
    readonly CropCanvas canvas;
    readonly NumericUpDown[] fields=new NumericUpDown[4];
    readonly Label status;
    readonly CheckBox proportional;
    readonly Button single,all;
    bool updating;
    public CropPlan Result {get;private set;}
    public bool ForAll {get;private set;}
    static Color Ink {get{return Fluent.Ink;}}
    static Color Blue {get{return Fluent.Accent;}}
    static Color Teal {get{return Fluent.Success;}}
    Label LabelFor(string text){
        return new Label{Text=text,AutoSize=true,Anchor=AnchorStyles.Left,Margin=new Padding(5,5,5,5),ForeColor=Ink,UseMnemonic=false};
    }
    Button ActionFor(string text,Color color,EventHandler click){
        var b=new FluentButton{Text=text,BackColor=color,ForeColor=Color.White,Font=new Font("Segoe UI Semibold",9.5f),
            AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,Padding=new Padding(9,5,9,5),FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand};
        b.FlatAppearance.BorderSize=0;b.Click+=click;return b;
    }
    public CropWindow(Shot shot,CropPlan existing,string caption) : base(WindowRole.Recadrage){
        source=shot;
        SuspendLayout();Text=I18n.T("ClickBadge   •   Recadrer");
        Font=new Font("Segoe UI",10f);
        AutoScaleDimensions=new SizeF(96,96);AutoScaleMode=AutoScaleMode.Dpi;
        ClientSize=new Size(1024,674);StartPosition=FormStartPosition.CenterParent;
        BackColor=Fluent.Canvas;AutoScroll=true;
        var page=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=7,Padding=new Padding(16,10,16,10),MinimumSize=new Size(892,430)};
        page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        foreach(int h in new[]{42,30,0,45,30,35,48})page.RowStyles.Add(h==0?new RowStyle(SizeType.Percent,100):new RowStyle(SizeType.Absolute,h));
        var title=LabelFor(I18n.T("Recadrer   /   ")+caption+"   •   "+shot.Image.Width+" × "+shot.Image.Height+" px");
        title.Font=new Font("Segoe UI",15,FontStyle.Bold);page.Controls.Add(title,0,0);
        page.Controls.Add(LabelFor(I18n.T("Tracez le cadre à garder. Faites glisser un bord pour l’ajuster ou maintenez Maj pour déplacer le cadre.")),0,1);
        canvas=new CropCanvas(shot.Image,shot.Click);page.Controls.Add(canvas,0,2);
        var margins=new TableLayoutPanel{Dock=DockStyle.Fill,Margin=Padding.Empty,ColumnCount=9,RowCount=1};
        margins.RowStyles.Add(new RowStyle(SizeType.Percent,100));
        string[] labels={I18n.T("Gauche (px)"),I18n.T("Haut (px)"),I18n.T("Droite (px)"),I18n.T("Bas (px)")};
        for(int i=0;i<4;i++){
            margins.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            margins.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,25));
            margins.Controls.Add(LabelFor(labels[i]),2*i,0);
            fields[i]=new NumericUpDown{Minimum=0,Maximum=(i%2==0?shot.Image.Width:shot.Image.Height)-1,
                Anchor=AnchorStyles.Left|AnchorStyles.Right,TextAlign=HorizontalAlignment.Right,AccessibleName=labels[i]};
            fields[i].ValueChanged+=(s,e)=>ReadMargins();
            margins.Controls.Add(fields[i],2*i+1,0);
        }
        margins.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        var reset=ActionFor(I18n.T("Pleine image"),Ink,(s,e)=>canvas.SelectFrame(new Rectangle(Point.Empty,source.Image.Size)));
        reset.Anchor=AnchorStyles.Left;margins.Controls.Add(reset,8,0);
        page.Controls.Add(margins,0,3);
        proportional=new CheckBox{Text=I18n.T("Adapter les marges en proportion si les dimensions varient (sinon, garder les mêmes marges en pixels)."),
            AutoSize=true,Checked=existing!=null&&existing.Proportional,Anchor=AnchorStyles.Left};
        page.Controls.Add(proportional,0,4);
        status=LabelFor("");status.Font=new Font("Segoe UI",10,FontStyle.Bold);
        page.Controls.Add(status,0,5);
        var buttons=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.RightToLeft,WrapContents=false,Margin=Padding.Empty};
        single=ActionFor(I18n.T("Cette capture"),Blue,(s,e)=>Accept(false));
        all=ActionFor(I18n.T("Toute la session"),Teal,(s,e)=>Accept(true));
        var cancel=ActionFor(I18n.T("Annuler"),Ink,(s,e)=>DialogResult=DialogResult.Cancel);CancelButton=cancel;
        buttons.Controls.AddRange(new Control[]{all,single,cancel});
        page.Controls.Add(buttons,0,6);Controls.Add(page);
        canvas.Changed+=(s,e)=>DisplayFrame();
        Rectangle initial=new Rectangle(Point.Empty,source.Image.Size);
        if(existing!=null){
            try{initial=existing.Region(source.Image.Size);}
            catch(InvalidDataException){ /* Allow an invalid batch frame to be corrected here. */ }
        }
        canvas.SelectFrame(initial);ResumeLayout(true);
    }
    void DisplayFrame(){
        var f=canvas.Frame;
        updating=true;
        fields[0].Value=f.Left;fields[1].Value=f.Top;
        fields[2].Value=source.Image.Width-f.Right;fields[3].Value=source.Image.Height-f.Bottom;
        updating=false;ValidateBox(f);
    }
    void ReadMargins(){
        if(updating)return;
        Rectangle f=Rectangle.FromLTRB((int)fields[0].Value,(int)fields[1].Value,source.Image.Width-(int)fields[2].Value,source.Image.Height-(int)fields[3].Value);
        if(f.Width<1||f.Height<1){ValidateBox(f);return;}
        canvas.SelectFrame(f);
    }
    void ValidateBox(Rectangle f){
        try{
            var plan=new CropPlan(source.Image.Size,f,false);
            plan.Validate(new Rectangle(Point.Empty,source.Image.Size),source.Click);
            status.ForeColor=Teal;
            status.Text=I18n.T("Image finale   ")+f.Width+" × "+f.Height+" px"+(source.Click.HasValue?
                I18n.T("      •      Repère   X ")+(source.Click.Value.X-f.X)+"   Y "+(source.Click.Value.Y-f.Y):I18n.T("      •      Sans clic"));
            single.Enabled=all.Enabled=true;
        }catch(InvalidDataException e){
            status.Text=e.Message;status.ForeColor=Fluent.Danger;single.Enabled=all.Enabled=false;
        }
    }
    void Accept(bool batch){
        ReadMargins();if(!single.Enabled)return;
        ForAll=batch;
        Result=canvas.Frame.Size==source.Image.Size?null:new CropPlan(source.Image.Size,canvas.Frame,proportional.Checked);
        DialogResult=DialogResult.OK;
    }
}
