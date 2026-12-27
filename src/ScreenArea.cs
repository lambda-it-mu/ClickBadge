using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Windows.Forms;

// A desktop read is only possible after explicit selection in the screen-area mode.
sealed class ScreenArea {
    public readonly Rectangle Bounds;
    readonly string layout;
    static string LayoutKey(){
        return String.Join("|",Screen.AllScreens.OrderBy(s=>s.DeviceName).Select(s=>s.DeviceName+s.Bounds.ToString()));
    }
    internal ScreenArea(Rectangle bounds){
        if(!SystemInformation.VirtualScreen.Contains(bounds)||bounds.Width<16||bounds.Height<16||
            !Screen.AllScreens.Any(s=>s.Bounds.IntersectsWith(bounds))||(long)bounds.Width*bounds.Height>64000000)
            throw new Exception(I18n.T("Sélectionnez une zone visible d’au moins 16 × 16 pixels et de 64 millions de pixels au maximum."));
        layout=LayoutKey();
        Bounds=bounds;
    }
    internal void Check(){
        if(LayoutKey()!=layout)throw new Exception(I18n.T("La disposition des écrans a changé. Arrêtez la session et sélectionnez à nouveau la zone."));
    }
    internal Shot Read(Point? point){
        Check();
        if(point.HasValue&&!Bounds.Contains(point.Value))throw new Exception(I18n.T("Pointeur hors de la zone sélectionnée."));
        var image=new Bitmap(Bounds.Width,Bounds.Height,PixelFormat.Format32bppRgb);
        try{
            using(var g=Graphics.FromImage(image))
                g.CopyFromScreen(Bounds.Location,Point.Empty,Bounds.Size,CopyPixelOperation.SourceCopy);
            Check();
            var shot=new Shot{Image=image,Area=Bounds};
            if(point.HasValue)shot.Click=new Point(point.Value.X-Bounds.X,point.Value.Y-Bounds.Y);
            return shot;
        }catch{image.Dispose();throw;}
    }
}

sealed class AreaPicker : Form {
    Point origin;
    Rectangle selection;
    bool dragging;
    internal Rectangle Selected {get;private set;}
    internal AreaPicker(){
        AutoScaleMode=AutoScaleMode.None;
        FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=false;TopMost=true;
        StartPosition=FormStartPosition.Manual;Bounds=SystemInformation.VirtualScreen;
        DoubleBuffered=true;Cursor=Cursors.Cross;Opacity=.53;BackColor=Color.FromArgb(8,19,32);
        Text=I18n.T("Délimiter la zone d’écran");
        KeyPreview=true;
    }
    protected override void OnShown(EventArgs e){
        base.OnShown(e);Bounds=SystemInformation.VirtualScreen;Activate();
    }
    protected override void OnKeyDown(KeyEventArgs e){
        if(e.KeyCode==Keys.Escape)DialogResult=DialogResult.Cancel;
        else base.OnKeyDown(e);
    }
    protected override void OnMouseDown(MouseEventArgs e){
        if(e.Button==MouseButtons.Right){DialogResult=DialogResult.Cancel;return;}
        if(e.Button!=MouseButtons.Left)return;
        origin=e.Location;dragging=true;Capture=true;selection=Rectangle.Empty;Invalidate();
    }
    internal static Rectangle Between(Point a,Point b){
        return Rectangle.FromLTRB(Math.Min(a.X,b.X),Math.Min(a.Y,b.Y),Math.Max(a.X,b.X)+1,Math.Max(a.Y,b.Y)+1);
    }
    protected override void OnMouseMove(MouseEventArgs e){
        if(!dragging)return;
        selection=Rectangle.Intersect(ClientRectangle,Between(origin,e.Location));Invalidate();
    }
    protected override void OnMouseUp(MouseEventArgs e){
        if(!dragging||e.Button!=MouseButtons.Left)return;
        OnMouseMove(e);dragging=false;Capture=false;
        if(selection.Width<16||selection.Height<16){selection=Rectangle.Empty;Invalidate();return;}
        Selected=RectangleToScreen(selection);DialogResult=DialogResult.OK;
    }
    protected override void OnPaint(PaintEventArgs e){
        var g=e.Graphics;
        if(!selection.IsEmpty){
            using(var brush=new SolidBrush(Color.FromArgb(30,145,192)))g.FillRectangle(brush,selection);
            using(var pen=new Pen(Color.White,3))g.DrawRectangle(pen,selection.X,selection.Y,selection.Width-1,selection.Height-1);
        }
        var label=dragging?selection.Width+" × "+selection.Height+I18n.T(" px    •    Échap pour annuler"):
            I18n.T("Tracez un rectangle avec le bouton gauche    •    Échap pour annuler");
        using(var font=new Font("Segoe UI",15,FontStyle.Bold))
        foreach(var screen in Screen.AllScreens){
            var box=RectangleToClient(screen.Bounds);box.Y+=28;box.Height=58;
            TextRenderer.DrawText(g,label,font,box,Color.White,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);
        }
    }
}
