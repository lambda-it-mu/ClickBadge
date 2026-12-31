using System;
using System.Drawing;
using System.Windows.Forms;

// A native checkbox retains its keyboard shortcut and checked state for screen readers.
sealed class SettingToggle : CheckBox {
    internal string Glyph;
    internal SettingToggle(){DoubleBuffered=true;Cursor=Cursors.Hand;AutoSize=false;Dock=DockStyle.Fill;Margin=Padding.Empty;}
    protected override void OnPaint(PaintEventArgs e){
        var g=e.Graphics;g.Clear(Parent.BackColor);
        float s=Fluent.Scale(this,g);
        int w=(int)(42*s),h=(int)(21*s),inset=(int)(4*s);
        var track=new Rectangle(Width-w-(int)(3*s),(Height-h)/2,w,h);
        Color ink=Enabled?Fluent.Ink:Fluent.Disabled;
        Fluent.Box(g,track,h/2f,Checked?Fluent.Accent:Fluent.Active,Checked?Fluent.Accent:Fluent.Subtle);
        int d=h-2*inset;
        g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using(var brush=new SolidBrush(Checked?Fluent.OnAccent:ink))
            g.FillEllipse(brush,Checked?track.Right-d-inset:track.Left+inset,track.Top+inset,d,d);
        Fluent.Icon(g,Glyph,new Rectangle(0,0,(int)(25*s),Height),ink,12*s*96/g.DpiX);
        int x=(int)(35*s);
        TextRenderer.DrawText(g,Text,Font,new Rectangle(x,0,Math.Max(0,track.Left-x-5),Height),ink,
            TextFormatFlags.VerticalCenter|TextFormatFlags.NoPrefix|TextFormatFlags.EndEllipsis|TextFormatFlags.SingleLine);
        if(ShowFocusCues&&Focused)ControlPaint.DrawFocusRectangle(g,Rectangle.Inflate(ClientRectangle,-1,-1),ink,BackColor);
    }
}

sealed class SettingsCard : TableLayoutPanel {
    internal SettingsCard(){DoubleBuffered=true;BackColor=Fluent.Card;}
    protected override void OnPaintBackground(PaintEventArgs e){
        e.Graphics.Clear(Parent==null?Fluent.Canvas:Parent.BackColor);
        Fluent.Box(e.Graphics,ClientRectangle,7*Fluent.Scale(this,e.Graphics),BackColor,Fluent.Border);
    }
}

partial class Dashboard {
    Target demoTarget;
    TableLayoutPanel shell,rail,hotkeys;
    Label brand,section,captureSection,version,sourceLabel,zoneLabel;
    FluentButton home,preferences;
    TableLayoutPanel capturePage,settingsPage,recording;
    Label recordingTitle;
    bool wideLayout,arranging;
    Size layoutArea;
    Action refreshCaptions=delegate{};
    readonly ToolTip tips=new ToolTip();
    static TableLayoutPanel Stack(int[] rows,int[] columns,bool card=false){
        var t=card?new SettingsCard():new TableLayoutPanel();
        t.Dock=DockStyle.Fill;t.Margin=Padding.Empty;t.ColumnCount=columns.Length;t.RowCount=rows.Length;
        foreach(int h in rows)t.RowStyles.Add(h>0?new RowStyle(SizeType.Absolute,h):new RowStyle(SizeType.Percent,100));
        foreach(int w in columns)t.ColumnStyles.Add(w>0?new ColumnStyle(SizeType.Absolute,w):new ColumnStyle(SizeType.Percent,100));
        return t;
    }
    Label Caption(string text,float size,Func<Color> color,bool bold=false){
        var label=new Label{Text=text,UseMnemonic=false,AutoEllipsis=true,Dock=DockStyle.Fill,ForeColor=color(),
            Font=new Font(bold?"Segoe UI Semibold":"Segoe UI",size),Margin=Padding.Empty,TextAlign=ContentAlignment.MiddleLeft};
        refreshCaptions+=()=>label.ForeColor=color();
        return label;
    }
    Label Symbol(string glyph,float size,Func<Color> color){
        var label=Caption(glyph,size,color);label.Font=new Font("Segoe Fluent Icons",size);
        label.TextAlign=ContentAlignment.MiddleCenter;return label;
    }
    static FluentButton Command(string text,string glyph,EventHandler click){
        var button=new FluentButton{Text=text,Glyph=glyph,AccessibleName=text,BackColor=Fluent.Input,
            Font=new Font("Segoe UI Semibold",9.6f),Margin=new Padding(5,5,0,5),Dock=DockStyle.Fill,Cursor=Cursors.Hand};
        button.Click+=click;return button;
    }
    FluentButton Nav(string text,string glyph,int row,EventHandler click){
        var button=Command(text,glyph,click);button.Navigation=true;button.Margin=new Padding(8,2,8,2);
        button.Font=new Font("Segoe UI",9f);tips.SetToolTip(button,text);
        rail.Controls.Add(button,0,row);return button;
    }
    void BuildRail(){
        rail=Stack(new[]{52,24,36,36,36,34,36,36,36,0,38,28},new[]{0});
        rail.BackColor=Fluent.Rail;
        var app=Stack(new[]{0},new[]{48,0});
        app.Controls.Add(Symbol("\uE722",18,()=>Blue),0,0);
        brand=Caption("ClickBadge",12.5f,()=>Ink,true);app.Controls.Add(brand,1,0);rail.Controls.Add(app,0,0);
        captureSection=Caption(I18n.T("Session"),9,()=>Gray,true);captureSection.Margin=new Padding(20,0,0,0);
        rail.Controls.Add(captureSection,0,1);
        home=Nav(I18n.T("Nouvelle capture"),"\uE722",2,(s,e)=>{ShowPage(false);});
        home.Current=true;
        sort=Nav(I18n.T("Modifier les captures…"),"\uE70F",3,(s,e)=>SortCaptures());
        Nav(I18n.T("Ouvrir le dossier"),"\uE8B7",4,(s,e)=>Open());
        hotkeys=Stack(new[]{23,21,23,23,23,23,0},new[]{84,0});
        hotkeys.Margin=new Padding(16,6,6,0);
        var title=Caption(I18n.T("Raccourcis"),10,()=>Ink,true);
        hotkeys.Controls.Add(title,0,0);hotkeys.SetColumnSpan(title,2);
        keys=Caption(I18n.T("Sur la cible au premier plan"),9,()=>Gray);hotkeys.Controls.Add(keys,0,1);hotkeys.SetColumnSpan(keys,2);
        string[] labels={I18n.T("Manuelle"),I18n.T("Avec repère"),I18n.T("Pause / reprise"),I18n.T("Arrêt")};
        for(int i=0;i<4;i++){
            var key=shortcutLabels[i]=Caption("",9,()=>Ink,true);
            refreshCaptions+=()=>key.BackColor=Fluent.Active;
            key.TextAlign=ContentAlignment.MiddleCenter;key.BackColor=Fluent.Active;key.Margin=new Padding(0,2,10,2);
            shortcutActions[i]=Caption(labels[i],9,()=>Gray);
            hotkeys.Controls.Add(key,0,i+2);hotkeys.Controls.Add(shortcutActions[i],1,i+2);
        }
        RefreshShortcutRail();
        rail.Controls.Add(hotkeys,0,9);
        section=Caption(I18n.T("Reconnaissance de texte"),9,()=>Gray,true);section.Margin=new Padding(20,0,0,0);rail.Controls.Add(section,0,5);
        rules=Nav(I18n.T("Profils et règles OCR…"),"\uE8A5",6,(s,e)=>{
            using(var manager=new RuleManager(new ProfileStore()))manager.ShowDialog(this);
        });
        links=Nav(I18n.T("Associations…"),"\uE71B",7,(s,e)=>{
            using(var dialog=new RuleManager.LinkWindow(new ProfileStore(),""))dialog.ShowDialog(this);
        });
        share=Nav(I18n.T("Partager un profil OCR…"),"\uE72D",8,(s,e)=>ShareWindow.Open(this,new ProfileStore()));
        version=Caption(I18n.T("Version ")+"1.50.0",9,()=>Gray);version.Margin=new Padding(21,0,0,0);
        preferences=Nav(I18n.T("Paramètres"),"\uE713",10,(s,e)=>ShowPage(true));
        rail.Controls.Add(version,0,11);
        shell.Controls.Add(rail,0,0);
    }
    protected override void FitWindow(){
        if(arranging||IsDisposed||Disposing||!IsHandleCreated||WindowState==FormWindowState.Minimized)return;
        arranging=true;
        shell.SuspendLayout();capturePage.SuspendLayout();
        try{
            float scale=WindowMemory.Dpi(this)/96f;
            var area=Screen.FromControl(this).WorkingArea;
            if(LayoutScale!=scale||layoutArea!=area.Size){
                if(LayoutScale!=scale)ScaleControlsForScreen(scale);
                LayoutScale=scale;layoutArea=area.Size;
                SizeResetButtons(scale);
                var minimum=new Size((int)Math.Ceiling(610*scale),(int)Math.Ceiling(484*scale));
                var outer=SizeFromClientSize(minimum);
                MinimumSize=new Size(Math.Min(outer.Width,area.Width),Math.Min(outer.Height,area.Height));
                // Scroll only if even the smallest usable layout exceeds the available desktop.
                AutoScroll=area.Width<outer.Width||area.Height<outer.Height;
                shell.MinimumSize=AutoScroll?minimum:Size.Empty;
            }
            float width=ClientSize.Width/scale,height=ClientSize.Height/scale;
            bool compact=width<778;
            shell.ColumnStyles[0].Width=(compact?56:width<960?210:230)*scale;
            brand.Visible=section.Visible=captureSection.Visible=version.Visible=!compact;
            hotkeys.Visible=!compact&&height>=540;
            foreach(Control item in rail.Controls){
                var nav=item as FluentButton;
                if(nav!=null&&nav.Compact!=compact){nav.Compact=compact;nav.Invalidate();}
            }
            bool wide=width>=1170;
            if(wide!=wideLayout){
                wideLayout=wide;
                capturePage.SetCellPosition(recording,wide?new TableLayoutPanelCellPosition(1,1):new TableLayoutPanelCellPosition(0,5));
            }
            recordingTitle.Visible=!wide;
            capturePage.ColumnStyles[1].Width=wide?Math.Min(530,(width-262)*0.44f)*scale:0;
            capturePage.RowStyles[1].Height=(wide?117:86)*scale;
            capturePage.RowStyles[4].Height=wide?0:24*scale;
            capturePage.RowStyles[5].Height=wide?0:117*scale;
            recording.Margin=new Padding(wide?(int)(10*scale):0,0,0,0);
            settingsPage.RowStyles[3].Height=Math.Max(70,Math.Min(height-414,Math.Min(190,128+(height-550)*0.70f)))*scale;
        }finally{
            capturePage.ResumeLayout(true);shell.ResumeLayout(true);
            arranging=false;
        }
    }
    static readonly Size DefaultClient=new Size(820,550);
    void BuildHome(){
        DoubleBuffered=true;BackColor=Fluent.Canvas;ForeColor=Ink;
        ClientSize=DefaultClient;
        shell=Stack(new[]{0},new[]{210,0});
        BuildRail();
        var body=capturePage=Stack(new[]{47,86,0,39,24,117,39,43},new[]{0,1});
        body.Padding=new Padding(16,3,16,7);
        var header=Stack(new[]{0},new[]{0,98,133});
        header.Controls.Add(Caption(I18n.T("Nouvelle capture"),16,()=>Ink,true),0,0);
        counter=Caption(I18n.T("0 image"),10,()=>Gray);counter.TextAlign=ContentAlignment.MiddleRight;
        badge=Caption(I18n.T("Configuration"),10,()=>Gray,true);badge.TextAlign=ContentAlignment.MiddleRight;
        header.Controls.Add(counter,1,0);header.Controls.Add(badge,2,0);body.Controls.Add(header,0,0);
        var sourceCard=Stack(new[]{0,0},new[]{27,67,0,137},true);
        sourceCard.Padding=new Padding(9,4,10,4);
        sourceCard.Controls.Add(Symbol("\uE737",12,()=>Ink),0,0);
        sourceLabel=Caption(I18n.T("Fenêtre"),10,()=>Ink);sourceCard.Controls.Add(sourceLabel,1,0);
        windows.AccessibleName=I18n.T("Fenêtre à capturer");mode.AccessibleName=I18n.T("Mode de capture");
        foreach(var list in new[]{windows,mode}){
            list.Anchor=AnchorStyles.Left|AnchorStyles.Right;
            list.DropDownStyle=ComboBoxStyle.DropDownList;list.Margin=new Padding(0,2,9,2);
        }
        windows.DropDownWidth=760;
        var host=new Panel{Dock=DockStyle.Fill,Margin=Padding.Empty};
        zoneLabel=Caption(I18n.T("Tracez une zone avec la souris"),9.5f,()=>Ink);zoneLabel.Visible=false;
        host.Controls.Add(zoneLabel);host.Controls.Add(windows);
        host.Resize+=(s,e)=>windows.SetBounds(0,(host.Height-windows.Height)/2,Math.Max(1,host.Width-windows.Margin.Right),windows.Height);
        sourceCard.Controls.Add(host,2,0);
        refresh=Command(I18n.T("Actualiser"),"\uE72C",(s,e)=>{if(ZoneMode)SelectArea();else Reload();});sourceCard.Controls.Add(refresh,3,0);
        sourceCard.Controls.Add(Symbol("\uE7F4",12,()=>Ink),0,1);sourceCard.Controls.Add(Caption(I18n.T("Mode"),10,()=>Ink),1,1);
        mode.Items.AddRange(new[]{I18n.T("Fenêtre entière"),I18n.T("Onglet actif uniquement"),I18n.T("Zone de l’écran")});
        tips.SetToolTip(mode,I18n.T("Onglet actif uniquement pour les navigateurs Web, l’Explorateur de fichiers de Windows 11, Notepad++ et Windows Terminal. Zone de l’écran enregistre tout ce qui est visible dans le rectangle choisi."));
        mode.SelectedIndex=0;
        sourceCard.Controls.Add(mode,2,1);
        check=Command(I18n.T("Vérifier l’aperçu"),null,async(s,e)=>await Inspect());sourceCard.Controls.Add(check,3,1);
        body.Controls.Add(sourceCard,0,1);
        preview.BackColor=Fluent.Preview;preview.Dock=DockStyle.Fill;preview.Margin=new Padding(0,8,0,0);
        preview.SizeMode=PictureBoxSizeMode.Zoom;preview.AccessibleName=I18n.T("Aperçu local");
        preview.Paint+=(s,e)=>{
            if(preview.Image!=null)return;
            var bounds=preview.ClientRectangle;
            int center=bounds.Height/2;
            Fluent.Icon(e.Graphics,"\uE7F4",new Rectangle(0,0,bounds.Width,center),Gray,21*Fluent.Scale(preview,e.Graphics)*96/e.Graphics.DpiX);
            TextRenderer.DrawText(e.Graphics,I18n.T("Aperçu de la capture"),preview.Font,new Rectangle(0,center,bounds.Width,center),
                Gray,TextFormatFlags.HorizontalCenter|TextFormatFlags.Top);
        };
        body.Controls.Add(preview,0,2);
        note=Caption("",9.3f,()=>Gray);body.Controls.Add(note,0,3);
        recordingTitle=Caption(I18n.T("Enregistrement"),11,()=>Ink,true);body.Controls.Add(recordingTitle,0,4);
        var settings=recording=Stack(new[]{35,35,39},new[]{0},true);
        settings.Padding=new Padding(10,4,10,4);
        ((SettingToggle)automatic).Glyph="\uE962";((SettingToggle)follow).Glyph="\uE916";
        automatic.Text=I18n.T("Capturer les clics gauche et droit");automatic.Checked=true;
        follow.Text=I18n.T("Ajouter le résultat après 1 seconde");
        automatic.CheckedChanged+=(s,e)=>{follow.Enabled=automatic.Checked;if(!automatic.Checked)follow.Checked=false;};
        settings.Controls.Add(automatic,0,0);settings.Controls.Add(follow,0,1);
        var directory=Stack(new[]{0},new[]{35,0,96,79});
        directory.Controls.Add(Symbol("\uE8B7",12,()=>Ink),0,0);
        folder=Caption(root,9.5f,()=>Gray);
        tips.SetToolTip(folder,folder.Text);
        folder.TextChanged+=(s,e)=>tips.SetToolTip(folder,folder.Text);
        directory.Controls.Add(folder,1,0);
        choose=Command(I18n.T("Dossier…"),null,(s,e)=>Pick());directory.Controls.Add(choose,2,0);
        directory.Controls.Add(Command(I18n.T("Ouvrir"),null,(s,e)=>Open()),3,0);settings.Controls.Add(directory,0,2);
        body.Controls.Add(settings,0,5);
        var actions=Stack(new[]{0},new[]{0,120,120});
        go=Command(I18n.T("Démarrer"),"\uE768",(s,e)=>Start());go.Margin=new Padding(0,5,0,5);
        pause=Command(I18n.T("Pause"),"\uE769",(s,e)=>Toggle());
        stop=Command(I18n.T("Arrêter"),"\uE71A",(s,e)=>End(I18n.T("Session terminée. Les images déjà écrites sont conservées.")));
        actions.Controls.Add(go,0,0);actions.Controls.Add(pause,1,0);actions.Controls.Add(stop,2,0);
        body.Controls.Add(actions,0,7);
        status=Caption("",9.5f,()=>Ink);body.Controls.Add(status,0,6);
        foreach(Control item in new Control[]{header,preview,note,recordingTitle,actions,status})body.SetColumnSpan(item,2);
        var pages=new Panel{Dock=DockStyle.Fill,Margin=Padding.Empty};
        settingsPage=BuildSettings();
        settingsPage.Visible=false;
        shortcutPage=BuildShortcuts();
        shortcutPage.Visible=false;
        licensePage=BuildLicensePage();
        licensePage.Visible=false;pages.Controls.Add(licensePage);
        pages.Controls.Add(body);pages.Controls.Add(settingsPage);pages.Controls.Add(shortcutPage);
        shell.Controls.Add(pages,1,0);
        shell.Font=Font;
        RememberMetrics(shell);
        Controls.Add(shell);
        Load+=(s,e)=>{
            var area=Screen.FromControl(this).WorkingArea;
            Size=new Size(Math.Min(Width,area.Width),Math.Min(Height,area.Height));
            FitWindow();
        };
        Activated+=(s,e)=>RefreshSystemTheme();
        Shown+=(s,e)=>FitWindow();ClientSizeChanged+=(s,e)=>{if(Visible)FitWindow();};
        Disposed+=(s,e)=>{tips.Dispose();shortcutTips.Dispose();};
    }
}
