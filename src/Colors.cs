using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

static class OpaqueColor {
    internal static string Hex(Color color){return "#"+(color.ToArgb()&0xffffff).ToString("X6",CultureInfo.InvariantCulture);}
    internal static bool Parse(string text,out Color color){
        color=Color.Black;
        int rgb;
        if(text==null||text.Length!=7||text[0]!='#'||!Int32.TryParse(text.Substring(1),NumberStyles.AllowHexSpecifier,CultureInfo.InvariantCulture,out rgb))return false;
        color=Color.FromArgb(255,Color.FromArgb(rgb));return true;
    }
    internal static Color DefaultMask {
        get{Color color;Parse(LocalPreference.Read("masque.txt",8),out color);return color;}
    }
    internal static bool SaveMask(Color color){return LocalPreference.Write("masque.txt",Hex(color));}
    internal static void Pick(Control owner,Color initial,Action<Color> apply){
        using(var dialog=new ColorDialog{FullOpen=true,Color=initial,AnyColor=true})
            if(dialog.ShowDialog(owner)==DialogResult.OK)apply(Color.FromArgb(255,dialog.Color));
    }
}

sealed class ColorField : TableLayoutPanel {
    readonly TextBox hex=new TextBox{MaxLength=7,Anchor=AnchorStyles.Left|AnchorStyles.Right};
    readonly Button sample=new Button{Dock=DockStyle.Fill,FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand};
    internal event EventHandler Changed;
    internal bool Valid {get;private set;}
    Color value;
    internal Color Value {
        get{return value;}
        set{hex.Text=OpaqueColor.Hex(value);}
    }
    internal ColorField(string name,Color initial){
        Width=142;Height=36;Anchor=AnchorStyles.Left;Margin=Padding.Empty;
        ColumnCount=2;RowCount=1;
        ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,42));ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        RowStyles.Add(new RowStyle(SizeType.Percent,100));
        hex.AccessibleName=name+I18n.T(" en hexadécimal #RRGGBB");sample.AccessibleName=I18n.T("Choisir la couleur • ")+name;
        sample.Paint+=(s,e)=>{
            using(var brush=new SolidBrush(value))e.Graphics.FillRectangle(brush,Rectangle.Inflate(sample.ClientRectangle,-3,-3));
        };
        sample.Click+=(s,e)=>OpaqueColor.Pick(this,value,c=>Value=c);
        hex.TextChanged+=(s,e)=>{
            Color c;
            Valid=OpaqueColor.Parse(hex.Text,out c);
            if(Valid)value=c;
            hex.ForeColor=Valid?Fluent.Ink:Fluent.Danger;
            sample.Invalidate();
            if(Changed!=null)Changed(this,EventArgs.Empty);
        };
        Controls.Add(sample,0,0);Controls.Add(hex,1,0);Value=initial;
    }
}
