using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Microsoft.Win32;

// Resolve palette colors at use time so dialogs can be reopened in a different theme.
static class Fluent {
    static bool DarkMode(){
#if TEST
        var forced=Environment.GetEnvironmentVariable("CLICKBADGE_TEST_THEME");
        if(forced=="light"||forced=="dark")return forced=="dark";
#endif
        try{
            return Convert.ToInt32(Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize",
                "AppsUseLightTheme",1))==0;
        }catch{return false;}
    }
    internal static bool Dark {get;private set;}
    internal static AppTheme Choice {get;private set;}
    static Fluent(){Use(ThemePreference.Load());}
    internal static bool Use(AppTheme choice){
        Choice=choice;
        bool dark=choice==AppTheme.Dark||(choice==AppTheme.Windows&&DarkMode());
        if(dark==Dark)return false;
        Dark=dark;
        return true;
    }
    static Color Pair(int light,int dark){
        return Color.FromArgb(unchecked((int)0xff000000)|(Dark?dark:light));
    }
    internal static Color Canvas {get{return Pair(0xf6f6f6,0x272727);}}
    internal static Color Rail {get{return Pair(0xeff3f9,0x202020);}}
    internal static Color Card {get{return Pair(0xffffff,0x323232);}}
    internal static Color Input {get{return Pair(0xffffff,0x414141);}}
    internal static Color Border {get{return Pair(0xdcdfe3,0x494949);}}
    internal static Color Ink {get{return Pair(0x1b1b1b,0xf5f5f5);}}
    internal static Color Subtle {get{return Pair(0x54575c,0xc3c3c3);}}
    internal static Color Disabled {get{return Pair(0x82858b,0xa0a0a0);}}
    internal static Color Accent {get{return Pair(0x0067c0,0x60cdff);}}
    internal static Color OnAccent {get{return Pair(0xffffff,0x062335);}}
    internal static Color Success {get{return Pair(0x087255,0x7ce2bd);}}
    internal static Color Danger {get{return Pair(0xb4232c,0xff9a9e);}}
    internal static Color DangerFill {get{return Pair(0xffeded,0x4c292e);}}
    internal static Color Warning {get{return Pair(0xfff3d9,0x4c3b25);}}
    internal static Color Positive {get{return Pair(0xeffaf6,0x243b35);}}
    internal static Color Selected {get{return Pair(0xd9edff,0x18435b);}}
    internal static Color Hover {get{return Pair(0xe4e9ef,0x464646);}}
    internal static Color Active {get{return Pair(0xe0e7f0,0x383838);}}
    internal static Color Preview {get{return Pair(0xe9edf2,0x191919);}}
    internal static void Box(Graphics g,Rectangle bounds,float radius,Color fill,Color stroke){
        if(bounds.Width<2||bounds.Height<2)return;
        var state=g.Save();
        g.SmoothingMode=SmoothingMode.AntiAlias;
        float d=Math.Max(1,Math.Min(2*radius,Math.Min(bounds.Width-1,bounds.Height-1)));
        float x=bounds.X,y=bounds.Y,r=bounds.Right-1,b=bounds.Bottom-1;
        using(var path=new GraphicsPath()){
            path.AddArc(x,y,d,d,180,90);path.AddArc(r-d,y,d,d,270,90);
            path.AddArc(r-d,b-d,d,d,0,90);path.AddArc(x,b-d,d,d,90,90);path.CloseFigure();
            using(var brush=new SolidBrush(fill))g.FillPath(brush,path);
            if(stroke!=Color.Transparent)using(var pen=new Pen(stroke))g.DrawPath(pen,path);
        }
        g.Restore(state);
    }
    internal static float Scale(Control item,Graphics g){
        var dashboard=item.FindForm() as FluentForm;
        return dashboard!=null&&dashboard.LayoutScale>0?dashboard.LayoutScale:g.DpiX/96f;
    }
    internal static void Icon(Graphics g,string icon,Rectangle box,Color color,float points){
        using(var font=new Font("Segoe Fluent Icons",points))
            TextRenderer.DrawText(g,icon,font,box,color,TextFormatFlags.NoPadding|TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);
    }
    internal static void Style(Control parent){
        foreach(Control item in parent.Controls){
            if(item is SettingsCard)item.BackColor=Card;
            var grid=item as DataGridView;
            if(grid!=null){
                grid.BackgroundColor=Card;grid.GridColor=Border;grid.BorderStyle=BorderStyle.None;
                grid.CellBorderStyle=DataGridViewCellBorderStyle.SingleHorizontal;
                grid.ColumnHeadersBorderStyle=DataGridViewHeaderBorderStyle.None;
                grid.DefaultCellStyle.BackColor=Card;grid.DefaultCellStyle.ForeColor=Ink;
                grid.DefaultCellStyle.SelectionBackColor=Selected;grid.DefaultCellStyle.SelectionForeColor=Ink;
                var header=grid.ColumnHeadersDefaultCellStyle;
                header.BackColor=header.SelectionBackColor=Active;
                header.ForeColor=header.SelectionForeColor=Ink;
                header.Font=new Font("Segoe UI Semibold",9.5f);
                continue;
            }
            var combo=item as ComboBox;
            if(combo!=null){
                combo.FlatStyle=FlatStyle.Flat;combo.BackColor=Input;combo.ForeColor=Ink;
                if(combo.DropDownStyle==ComboBoxStyle.DropDownList&&combo.DrawMode==DrawMode.Normal){
                    combo.DrawMode=DrawMode.OwnerDrawFixed;
                    combo.ItemHeight=combo.Font.Height+Math.Max(4,combo.Font.Height/3);
                    combo.DrawItem+=(s,e)=>{
                        bool selected=(e.State&DrawItemState.Selected)!=0;
                        using(var brush=new SolidBrush(selected?Selected:Input))e.Graphics.FillRectangle(brush,e.Bounds);
                        if(e.Index<0||e.Index>=combo.Items.Count)return;
                        var bounds=e.Bounds;bounds.Inflate(-5,0);
                        TextRenderer.DrawText(e.Graphics,combo.GetItemText(combo.Items[e.Index]),combo.Font,bounds,
                            combo.Enabled?Ink:Disabled,TextFormatFlags.NoPrefix|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.SingleLine);
                        if((e.State&DrawItemState.Focus)!=0)e.DrawFocusRectangle();
                    };
                }
                continue;
            }
            var box=item as TextBox;
            if(box!=null){box.BackColor=Input;box.ForeColor=Ink;box.BorderStyle=BorderStyle.FixedSingle;continue;}
            if(item is NumericUpDown){item.BackColor=Input;item.ForeColor=Ink;continue;}
            var link=item as LinkLabel;
            if(link!=null){link.LinkColor=link.ActiveLinkColor=link.VisitedLinkColor=Accent;link.LinkBehavior=LinkBehavior.HoverUnderline;}
            if(item is TableLayoutPanel||item is FlowLayoutPanel||item is Panel)Style(item);
        }
    }
}

// Keep the native dropdown and keyboard behavior. Only paint its closed arrow and border.
class FluentComboBox : ComboBox {
    protected override void WndProc(ref Message m){
        base.WndProc(ref m);
        const int WM_PAINT=0x000F;
        if(m.Msg!=WM_PAINT||!IsHandleCreated||Width<2||Height<2||FlatStyle!=FlatStyle.Flat)return;
        using(var g=CreateGraphics()){
            int arrow=Math.Min(Width-1,SystemInformation.VerticalScrollBarWidth+2);
            var box=new Rectangle(Width-arrow,0,arrow,Height);
            using(var brush=new SolidBrush(Fluent.Input))g.FillRectangle(brush,box);
            Fluent.Icon(g,"\uE70D",box,Enabled?Fluent.Ink:Fluent.Disabled,8*Fluent.Scale(this,g)*96/g.DpiX);
            using(var pen=new Pen(Focused?Fluent.Accent:Fluent.Border))
                g.DrawRectangle(pen,0,0,Width-1,Height-1);
        }
    }
}

partial class FluentForm : Form {
    static readonly Icon AppIcon=LoadAppIcon();
    static Icon LoadAppIcon(){
        using(var stream=typeof(FluentForm).Assembly.GetManifestResourceStream("ClickBadge.ico"))
            return new Icon(stream,SystemInformation.IconSize);
    }
    internal readonly WindowRole Role;
    internal FluentForm(WindowRole role){
        Role=role;
        Disposed+=(s,e)=>{foreach(var font in scaledFonts.Values)font.Dispose();};
        Icon=AppIcon;
        ShowIcon=true;
        if(role!=WindowRole.Accueil)RememberWindow();
    }
    [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr hwnd,int flag,ref int value,int length);
    protected override void OnHandleCreated(EventArgs e){
        base.OnHandleCreated(e);
        ApplyTitleTheme();
    }
    protected void ApplyTitleTheme(){
        int mode=Fluent.Dark?1:0;
        DwmSetWindowAttribute(Handle,20,ref mode,sizeof(int));
    }
    protected override void OnLoad(EventArgs e){
        ForeColor=Fluent.Ink;
        Fluent.Style(this);
        if(Role!=WindowRole.Accueil)PrepareSecondary();
        base.OnLoad(e);
    }
}

// Owner-drawn surfaces retain WinForms button keyboard and accessibility behavior.
class FluentButton : Button {
    internal string Glyph;
    internal bool Navigation,Current,Compact;
    bool hover,pressed;
    public FluentButton(){FlatStyle=FlatStyle.Flat;FlatAppearance.BorderSize=0;DoubleBuffered=true;}
    protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);hover=true;Invalidate();}
    protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);hover=pressed=false;Invalidate();}
    protected override void OnMouseDown(MouseEventArgs e){base.OnMouseDown(e);pressed=true;Invalidate();}
    protected override void OnMouseUp(MouseEventArgs e){base.OnMouseUp(e);pressed=false;Invalidate();}
    protected override void OnPaint(PaintEventArgs e){
        var g=e.Graphics;
        float scale=Fluent.Scale(this,g);
        int pad=(int)(12*scale);
        var bounds=ClientRectangle;
        bool primary=Enabled&&!Navigation&&BackColor==Fluent.Success;
        bool destructive=Enabled&&BackColor==Fluent.Danger;
        Color surface=Navigation?Fluent.Rail:Parent.BackColor;
        g.Clear(surface);
        var fill=primary?Fluent.Accent:Navigation?(Current?Fluent.Active:surface):Enabled?Fluent.Input:Fluent.Active;
        var ink=Enabled?(primary?Fluent.OnAccent:destructive?Fluent.Danger:Fluent.Ink):Fluent.Disabled;
        if(Enabled&&hover)fill=primary?ControlPaint.Light(fill,.12f):Fluent.Hover;
        if(Enabled&&pressed)fill=primary?ControlPaint.Dark(fill,.10f):Fluent.Selected;
        Fluent.Box(g,bounds,5*scale,fill,Navigation||primary?Color.Transparent:Fluent.Border);
        if(Current)Fluent.Box(g,new Rectangle(0,Height/4,Math.Max(3,(int)(3*scale)),Height/2),2*scale,Fluent.Accent,Color.Transparent);
        var flags=TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix|TextFormatFlags.EndEllipsis;
        if(!String.IsNullOrEmpty(Glyph)){
            int iconWidth=(int)(20*scale);
            int x=Compact?(Width-iconWidth)/2:pad;
            if(!Navigation)x=Math.Max(x,(Width-TextRenderer.MeasureText(Text,Font).Width-iconWidth-pad/2)/2);
            Fluent.Icon(g,Glyph,new Rectangle(x,0,iconWidth,Height),Current?Fluent.Accent:ink,12*scale*96/g.DpiX);
            bounds.X=x+iconWidth+(Navigation?pad:pad/2);
            bounds.Width=Width-bounds.X-3;
        }else flags|=TextFormatFlags.HorizontalCenter;
        if(!Compact)TextRenderer.DrawText(g,Text,Font,bounds,ink,flags);
        if(ShowFocusCues&&Focused)ControlPaint.DrawFocusRectangle(g,Rectangle.Inflate(ClientRectangle,-3,-3),ink,fill);
    }
}
