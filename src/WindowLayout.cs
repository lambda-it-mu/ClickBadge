using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

partial class FluentForm {
    float initialScale=1;
    bool layingOut;
    Size previousWorkArea;

    // Secondary dialogs use a single docked page. Their initial measurements
    // are available after WinForms has scaled them to the system DPI.
    void PrepareSecondary(){
        if(metrics.Count!=0)return;
        using(var g=CreateGraphics())initialScale=g.DpiX/96f;
        foreach(Control child in Controls)RememberMetrics(child);
        FitWindow();
    }
    protected virtual void FitWindow(){
        if(layingOut||!IsHandleCreated||Disposing||IsDisposed||metrics.Count==0||
            WindowState==FormWindowState.Minimized)return;
        var area=Screen.FromControl(this).WorkingArea;
        float scale=WindowMemory.Dpi(this)/96f;
        if(scale==LayoutScale&&previousWorkArea==area.Size)return;
        layingOut=true;
        var page=Controls[0];
        SuspendLayout();page.SuspendLayout();
        try{
            previousWorkArea=area.Size;
            if(scale!=LayoutScale)ScaleControlsForScreen(scale);
            LayoutScale=scale;
            var outer=SizeFromClientSize(page.MinimumSize);
            MinimumSize=new Size(Math.Min(outer.Width,area.Width),Math.Min(outer.Height,area.Height));
        }finally{
            page.ResumeLayout(true);ResumeLayout(true);layingOut=false;
        }
    }
    protected override void WndProc(ref Message m){
        base.WndProc(ref m);
        const int WM_DPICHANGED=0x02E0;
        if(m.Msg==WM_DPICHANGED&&IsHandleCreated&&Visible&&!Disposing)
            BeginInvoke((Action)FitWindow);
    }
    internal float LayoutScale {get;set;}
    // Framework WinForms uses the startup screen DPI for fonts and absolute
    // table sizes. Always recalculate from the initial metrics to avoid rounding drift.
    readonly List<Action<float,float>> metrics=new List<Action<float,float>>();
    readonly Dictionary<Font,Font> scaledFonts=new Dictionary<Font,Font>();
    static Padding AtScale(Padding p,float scale){
        return new Padding((int)Math.Round(p.Left*scale),(int)Math.Round(p.Top*scale),
            (int)Math.Round(p.Right*scale),(int)Math.Round(p.Bottom*scale));
    }
    protected void RememberMetrics(Control control){
        var margin=control.Margin;
        var padding=control.Padding;
        var font=control.Font;
        var minimum=control.MinimumSize;
        var grid=control as DataGridView;
        var header=grid==null?null:grid.ColumnHeadersDefaultCellStyle.Font;
        var inputWidth=control is NumericUpDown?control.Width:0;
        metrics.Add((scale,factor)=>{
            control.Margin=AtScale(margin,scale);
            control.Padding=AtScale(padding,scale);
            if(!minimum.IsEmpty)control.MinimumSize=new Size((int)Math.Round(minimum.Width*scale),(int)Math.Round(minimum.Height*scale));
            if(inputWidth>0)control.Width=(int)Math.Round(inputWidth*scale);
            if(control is Label||control is ButtonBase||control is ComboBox||control is PictureBox||
               control is TextBoxBase||control is NumericUpDown||grid!=null){
                var adjusted=AdjustFont(font,factor);
                control.Font=adjusted;
                if(grid!=null){
                    if(header!=null)grid.ColumnHeadersDefaultCellStyle.Font=AdjustFont(header,factor);
                    int pad=Role==WindowRole.Tri?12:Role==WindowRole.ChoixCaptures?18:16;
                    // The native checkbox retains its system-DPI glyph even on a smaller monitor.
                    int height=Role==WindowRole.Tri?Math.Max(Font.Height,adjusted.Height):adjusted.Height;
                    grid.RowTemplate.Height=height+pad;
                    foreach(DataGridViewRow row in grid.Rows)row.Height=grid.RowTemplate.Height;
                }
                var combo=control as ComboBox;
                if(combo!=null)combo.ItemHeight=adjusted.Height+Math.Max(4,adjusted.Height/3);
            }
        });
        var table=control as TableLayoutPanel;
        if(table!=null){
            foreach(RowStyle row in table.RowStyles)if(row.SizeType==SizeType.Absolute){
                var height=row.Height;metrics.Add((scale,factor)=>row.Height=height*scale);
            }
            foreach(ColumnStyle column in table.ColumnStyles)if(column.SizeType==SizeType.Absolute){
                var width=column.Width;metrics.Add((scale,factor)=>column.Width=width*scale);
            }
        }
        if(control is Panel)foreach(Control child in control.Controls)RememberMetrics(child);
    }
    Font AdjustFont(Font font,float factor){
        if(factor==1)return font;
        Font adjusted;
        if(!scaledFonts.TryGetValue(font,out adjusted)){
            adjusted=new Font(font.FontFamily,font.Size*factor,font.Style,font.Unit);
            scaledFonts.Add(font,adjusted);
        }
        return adjusted;
    }
    protected void ScaleControlsForScreen(float scale){
        float factor;
        using(var g=CreateGraphics())factor=scale*96f/g.DpiX;
        if(LayoutScale==0&&factor==1)return;
        var old=new List<Font>(scaledFonts.Values);
        scaledFonts.Clear();
        foreach(var apply in metrics)apply(scale/initialScale,factor);
        foreach(var font in old)font.Dispose();
        Invalidate(true);
    }
}
