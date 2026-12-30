using MarkerExchangeWindow = StyleExchangeWindow<MarkerStyle>;
using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;

enum AppTheme {Windows,Light,Dark}

static class LocalPreference {
    // All settings and OCR profiles must resolve to the same account directory.
    internal static string ResolveFolder(string root){
        string current=Path.Combine(root,"ClickBadge");
        string compatible=Path.Combine(root,"CaptureGuide");
        if(!Directory.Exists(current)&&Directory.Exists(compatible)){
            try{return LocalSession.DirectoryPath(compatible);}
            catch(IOException){}
            catch(UnauthorizedAccessException){}
            catch(System.Security.SecurityException){}
        }
        return current;
    }
    internal static string Folder {
        get{
#if TEST
            return Path.GetFullPath("demo-apparence");
#else
            return ResolveFolder(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData));
#endif
        }
    }
    internal static string Read(string name,int limit){
        try{
            var file=new FileInfo(Path.Combine(LocalSession.DirectoryPath(Folder),name));
            if(!file.Exists||file.Length>limit||(file.Attributes&FileAttributes.ReparsePoint)!=0)return null;
            using(var input=new FileStream(file.FullName,FileMode.Open,FileAccess.Read,FileShare.Read)){
                if(input.Length>limit)return null;
                using(var reader=new StreamReader(input))return reader.ReadToEnd().Trim();
            }
        }catch(IOException){}catch(UnauthorizedAccessException){}catch(System.Security.SecurityException){}
        return null;
    }
    internal static bool Write(string name,string value){
        try{
            var dir=LocalSession.DirectoryPath(Folder);
            Directory.CreateDirectory(dir);
            var file=Path.Combine(dir,name);
            var temp=Path.Combine(dir,Guid.NewGuid().ToString("N")+".tmp");
            bool created=false;
            try{
                using(var output=new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
                    created=true;
                    var bytes=System.Text.Encoding.UTF8.GetBytes(value);
                    output.Write(bytes,0,bytes.Length);
                }
                if(!File.Exists(file))File.Move(temp,file);
                else{
                    if((File.GetAttributes(file)&FileAttributes.ReparsePoint)!=0)return false;
                    File.Replace(temp,file,null);
                }
            }finally{if(created&&File.Exists(temp))File.Delete(temp);}
            return true;
        }catch(IOException){}catch(UnauthorizedAccessException){}catch(System.Security.SecurityException){}
        return false;
    }
}

sealed class StyleConflictPreference {
    internal static readonly StyleConflictPreference Markers=new StyleConflictPreference("conflits-styles.txt");
    internal static readonly StyleConflictPreference Text=new StyleConflictPreference("conflits-styles-textes.txt");
    internal readonly string FileName;
    StyleConflictPreference(string fileName){FileName=fileName;}
    internal MarkerAction Load(){
        switch(LocalPreference.Read(FileName,16)){
            case "Keep":return MarkerAction.Keep;
            case "Replace":return MarkerAction.Replace;
            default:return MarkerAction.Copy;
        }
    }
    internal bool Save(MarkerAction action){
        if(action!=MarkerAction.Keep&&action!=MarkerAction.Replace&&action!=MarkerAction.Copy)
            throw new ArgumentOutOfRangeException("action");
        return LocalPreference.Write(FileName,action.ToString());
    }
}

static class ThemePreference {
    internal static AppTheme Load(){
        switch(LocalPreference.Read("theme.txt",16)){
            case "Light":return AppTheme.Light;
            case "Dark":return AppTheme.Dark;
            default:return AppTheme.Windows;
        }
    }
    internal static bool Save(AppTheme value){return LocalPreference.Write("theme.txt",value.ToString());}
}

// Native radio buttons keep arrow-key navigation and announce the selected theme.
sealed class ThemeTile : RadioButton {
    internal readonly AppTheme Choice;
    bool hover;
    internal ThemeTile(AppTheme choice,string text){
        Choice=choice;Text=AccessibleName=text;
        Dock=DockStyle.Fill;Margin=new Padding(5,2,5,4);AutoSize=false;
        Cursor=Cursors.Hand;DoubleBuffered=true;
        Font=new Font("Segoe UI Semibold",10);
    }
    protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);hover=true;Invalidate();}
    protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);hover=false;Invalidate();}
    protected override void OnPaint(PaintEventArgs e){
        var g=e.Graphics;
        float s=Fluent.Scale(this,g);
        int pad=(int)(12*s),bottom=(int)(41*s);
        g.Clear(Parent.BackColor);
        var fill=hover?Fluent.Hover:Fluent.Card;
        Fluent.Box(g,ClientRectangle,7*s,Checked?Fluent.Accent:fill,Checked?Fluent.Accent:Fluent.Border);
        if(Checked)Fluent.Box(g,Rectangle.Inflate(ClientRectangle,-(int)(2*s),-(int)(2*s)),5*s,fill,Color.Transparent);
        var sample=new Rectangle(pad,pad,Width-pad*2,Height-bottom-pad);
        if(sample.Width>0&&sample.Height>0){
            if(Choice!=AppTheme.Dark)DrawSample(g,sample,false,s);
            if(Choice!=AppTheme.Light){
                var state=g.Save();
                if(Choice==AppTheme.Windows)g.SetClip(new Rectangle(Width/2,0,Width,Height));
                DrawSample(g,sample,true,s);
                g.Restore(state);
            }
        }
        var mark=new Rectangle(pad,Height-bottom+(bottom-(int)(16*s))/2,(int)(16*s),(int)(16*s));
        Fluent.Box(g,mark,mark.Width/2f,Checked?Fluent.Accent:fill,Checked?Fluent.Accent:Fluent.Subtle);
        if(Checked)Fluent.Box(g,Rectangle.Inflate(mark,-(int)(5*s),-(int)(5*s)),3*s,Fluent.OnAccent,Color.Transparent);
        TextRenderer.DrawText(g,Text,Font,new Rectangle(mark.Right+pad/2,Height-bottom,Width-mark.Right-pad,bottom),
            Fluent.Ink,TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine|TextFormatFlags.NoPadding);
        if(ShowFocusCues&&Focused)ControlPaint.DrawFocusRectangle(g,Rectangle.Inflate(ClientRectangle,-pad/2,-pad/2),Fluent.Ink,fill);
    }
    static void DrawSample(Graphics g,Rectangle bounds,bool dark,float s){
        Color wall=dark?Color.FromArgb(30,48,76):Color.FromArgb(209,231,251);
        Color ink=dark?Color.FromArgb(201,210,220):Color.FromArgb(76,88,102);
        Color surface=dark?Color.FromArgb(47,50,56):Color.White;
        Color accent=dark?Color.FromArgb(96,205,255):Color.FromArgb(0,103,192);
        Fluent.Box(g,bounds,4*s,wall,Color.Transparent);
        int u=Math.Max(1,Math.Min((int)(4*s),bounds.Height/15));
        var window=Rectangle.Inflate(bounds,-3*u,-2*u);
        Fluent.Box(g,window,4*s,surface,Color.Transparent);
        int x=window.X+2*u,y=window.Y+2*u;
        Fluent.Box(g,new Rectangle(x,y,window.Width/3,u),s,ink,Color.Transparent);
        Fluent.Box(g,new Rectangle(x,y+3*u,window.Width-4*u,u),s,wall,Color.Transparent);
        Fluent.Box(g,new Rectangle(x,y+5*u,window.Width/2,u),s,wall,Color.Transparent);
        Fluent.Box(g,new Rectangle(x,window.Bottom-4*u,window.Width/3,2*u),s,accent,Color.Transparent);
    }
}

partial class Dashboard {
    readonly ThemeTile[] themes=new ThemeTile[3];
    Label themeState;
    bool unsavedTheme,confirmReset;
    Label placementTitle,placementHint;
    FluentButton resetWindows,cancelReset;
    TableLayoutPanel placementCard;
    readonly ComboBox conflictDefault=ConflictList(),textConflictDefault=ConflictList();
    static ComboBox ConflictList(){
        return new FluentComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Anchor=AnchorStyles.Top|AnchorStyles.Left|AnchorStyles.Right,
            Font=new Font("Segoe UI",10),Margin=new Padding(6,0,6,0)};
    }
    void AddConflictChoice(TableLayoutPanel card,int column,ComboBox list,StyleConflictPreference preference,string label,string accessibleName){
        var caption=Caption(label,10,()=>Ink,true);
        caption.Margin=new Padding(6,0,6,0);
        card.Controls.Add(caption,column,0);
        list.AccessibleName=accessibleName;
        list.AccessibleDescription=I18n.T("Choix modifiable avant de confirmer l’import.");
        tips.SetToolTip(list,list.AccessibleDescription);
        var actions=new[]{MarkerAction.Copy,MarkerAction.Keep,MarkerAction.Replace};
        list.Items.AddRange(new[]{MarkerExchangeWindow.Copy,MarkerExchangeWindow.Keep,MarkerExchangeWindow.Replace});
        list.SelectedIndex=Array.IndexOf(actions,preference.Load());
        bool restoring=false;
        list.SelectedIndexChanged+=(s,e)=>{
            int index=list.SelectedIndex;
            if(restoring||index<0||preference.Save(actions[index]))return;
            restoring=true;
            try{list.SelectedIndex=Array.IndexOf(actions,preference.Load());}
            finally{restoring=false;}
            MessageBox.Show(this,I18n.T("Choix non enregistré. Vérifiez les droits sur le dossier des préférences."),
                label,MessageBoxButtons.OK,MessageBoxIcon.Warning);
        };
        card.Controls.Add(list,column,1);
    }
    TableLayoutPanel BuildConflictSettings(){
        var card=Stack(new[]{22,0},new[]{0,0},true);
        card.Padding=new Padding(6,3,6,4);
        AddConflictChoice(card,0,conflictDefault,StyleConflictPreference.Markers,I18n.T("Styles de repères"),
            I18n.T("Action par défaut en cas de conflit entre styles de repères"));
        AddConflictChoice(card,1,textConflictDefault,StyleConflictPreference.Text,I18n.T("Styles d’annotations textuelles"),
            I18n.T("Action par défaut en cas de conflit entre styles d’annotations textuelles"));
        return card;
    }
    TableLayoutPanel BuildSettings(){
        var page=Stack(new[]{42,76,24,128,22,24,60,24,70,24,38,0},new[]{0});
        page.Padding=new Padding(16,3,16,7);
        var heading=Stack(new[]{0},I18n.Language==I18n.Germany?new[]{0,182,150}:
            I18n.Language==I18n.Spain||I18n.Language==I18n.Portugal?new[]{0,202,120}:new[]{0,202,172});
        heading.Controls.Add(Caption(I18n.T("Paramètres"),17,()=>Ink,true),0,0);
        openShortcuts=Command(I18n.T("Raccourcis clavier…"),"\uE765",(s,e)=>EditShortcuts());
        var colors=Command(I18n.T("Annotations et masquage…"),null,(s,e)=>{
            using(var dialog=new MarkerWindow(MarkerStyle.Preferred,true))dialog.ShowDialog(this);
        });
        heading.Controls.Add(colors,1,0);
        heading.Controls.Add(openShortcuts,2,0);page.Controls.Add(heading,0,0);
        page.Controls.Add(BuildLanguageSettings(),0,1);
        page.Controls.Add(Caption(I18n.T("Apparence"),12,()=>Ink,true),0,2);
        var tiles=Stack(new[]{0},new[]{0,0,0});
        tiles.Padding=new Padding(0,4,0,0);
        string[] labels={"Windows",I18n.T("Clair"),I18n.T("Sombre")};
        for(int i=0;i<themes.Length;i++){
            var tile=themes[i]=new ThemeTile((AppTheme)i,labels[i]);
            tile.Checked=tile.Choice==Fluent.Choice;
            tile.TabIndex=i;
            tile.CheckedChanged+=(s,e)=>{
                if(!tile.Checked)return;
                unsavedTheme=!ThemePreference.Save(tile.Choice);
                ApplyTheme(tile.Choice);
            };
            tiles.Controls.Add(tile,i,0);
        }
        page.Controls.Add(tiles,0,3);
        themeState=Caption("",9.5f,()=>Gray);page.Controls.Add(themeState,0,4);
        page.Controls.Add(Caption(I18n.T("Actions par défaut en cas de conflit à l’import"),12,()=>Ink,true),0,5);
        page.Controls.Add(BuildConflictSettings(),0,6);
        page.Controls.Add(Caption(I18n.T("Fenêtres"),12,()=>Ink,true),0,7);
        placementCard=Stack(new[]{0},new[]{42,0,126,1},true);
        placementCard.Padding=new Padding(6,6,10,6);
        placementCard.Controls.Add(Symbol("\uE737",15,()=>Blue),0,0);
        var text=Stack(new[]{20,0},new[]{0});
        placementTitle=Caption("",10,()=>Ink,true);
        placementHint=Caption("",9.3f,()=>Gray);
        placementHint.AutoEllipsis=false;
        text.Controls.Add(placementTitle,0,0);text.Controls.Add(placementHint,0,1);
        placementCard.Controls.Add(text,1,0);
        cancelReset=Command(I18n.T("Annuler"),null,(s,e)=>CancelWindowReset());
        resetWindows=Command(I18n.T("Réinitialiser…"),null,(s,e)=>RequestWindowReset());
        foreach(var button in new[]{cancelReset,resetWindows})button.Margin=new Padding(5,11,0,11);
        // Keep Cancel under the original click so a double-click cannot confirm.
        placementCard.Controls.Add(resetWindows,2,0);
        placementCard.Controls.Add(cancelReset,3,0);
        page.Controls.Add(placementCard,0,8);
        SetResetPrompt(false);
        page.Controls.Add(Caption(I18n.T("À propos"),12,()=>Ink,true),0,9);
        var about=Stack(new[]{0},new[]{43,0,148},true);
        about.Padding=new Padding(6,0,8,0);
        about.Controls.Add(Symbol("\uE722",14,()=>Blue),0,0);
        about.Controls.Add(Caption("ClickBadge   •   "+version.Text,10,()=>Ink,true),1,0);
        openLicense=Command(I18n.T("Licence GPL v3"),null,(s,e)=>ShowLicense());
        openLicense.Margin=new Padding(4,3,0,3);
        about.Controls.Add(openLicense,2,0);page.Controls.Add(about,0,10);
        ShowThemeState();
        return page;
    }
    void SizeResetButtons(float scale){
        placementCard.ColumnStyles[2].Width=126*scale;
        placementCard.ColumnStyles[3].Width=confirmReset?126*scale:0;
    }
    void SetResetPrompt(bool confirm){
        confirmReset=confirm;
        SizeResetButtons(LayoutScale>0?LayoutScale:1);
        cancelReset.Visible=confirm;
        resetWindows.Text=confirm?I18n.T("Confirmer"):I18n.T("Réinitialiser…");
        resetWindows.AccessibleName=confirm?I18n.T("Confirmer la réinitialisation"):I18n.T("Réinitialiser la taille et la position de toutes les fenêtres");
        resetWindows.BackColor=confirm?Fluent.Danger:Fluent.Input;
        placementTitle.Text=confirm?string.Format(I18n.T("Réinitialiser les {0} fenêtres ?"),Enum.GetValues(typeof(WindowRole)).Length):I18n.T("Taille et position");
        placementHint.ForeColor=Gray;
        placementHint.Text=confirm?I18n.T("Le thème, les profils et les captures seront conservés."):
            I18n.T("Rétablir les dimensions et la position d’origine de toutes les fenêtres.");
    }
    void CancelWindowReset(){
        SetResetPrompt(false);
        resetWindows.Focus();
    }
    void RequestWindowReset(){
        if(!confirmReset){
            SetResetPrompt(true);
            cancelReset.Focus();
            return;
        }
        int failures=WindowMemory.ResetAll();
        resettingPlacement=true;
        try{
            WindowState=FormWindowState.Normal;
            var area=Screen.PrimaryScreen.WorkingArea;
            // Moving the window can change its DPI and minimum dimensions.
            for(int pass=0;pass<2;pass++){
                float scale=WindowMemory.Dpi(this)/96f;
                var outer=SizeFromClientSize(new Size((int)Math.Round(DefaultClient.Width*scale),
                    (int)Math.Round(DefaultClient.Height*scale)));
                int w=Math.Min(area.Width,outer.Width),h=Math.Min(area.Height,outer.Height);
                Bounds=new Rectangle(area.Left+(area.Width-w)/2,area.Top+(area.Height-h)/2,w,h);
                FitWindow();
            }
            resetBounds=Bounds;
        }finally{resettingPlacement=false;}
        SetResetPrompt(false);
        placementHint.ForeColor=failures==0?Jade:Fluent.Danger;
        placementHint.Text=failures==0?I18n.T("Accueil recentré. Les autres fenêtres seront réinitialisées à leur prochaine ouverture."):
            I18n.T("Réinitialisation incomplète (")+failures+I18n.T("). Vérifiez les fichiers ouverts et les droits d’accès.");
        resetWindows.Focus();
    }
    TableLayoutPanel licensePage;
    FluentButton openLicense,backFromLicense;
    TextBox licenseText;
    TableLayoutPanel BuildLicensePage(){
        var page=Stack(new[]{46,32,58,0},new[]{0});
        page.Padding=new Padding(16,3,16,12);
        var heading=Stack(new[]{0},new[]{0,110});
        heading.Controls.Add(Caption(I18n.T("Licence GNU GPL v3"),16,()=>Ink,true),0,0);
        backFromLicense=Command(I18n.T("Retour"),null,(s,e)=>CloseLicense());
        heading.Controls.Add(backFromLicense,1,0);
        page.Controls.Add(heading,0,0);
        page.Controls.Add(Caption("ClickBadge   •   © 2026 lambda-it-mu",11,()=>Ink,true),0,1);
        page.Controls.Add(Caption(I18n.T("Logiciel libre, sans garantie dans les limites prévues par la loi. Vous pouvez le modifier et le redistribuer sous les conditions de la GNU GPL version 3 uniquement."),9.5f,()=>Gray),0,2);
        licenseText=new TextBox{ReadOnly=true,Multiline=true,ScrollBars=ScrollBars.Vertical,
            Dock=DockStyle.Fill,Font=new Font("Segoe UI",10),AccessibleName="GNU General Public License, version 3",
            MaxLength=0,Margin=new Padding(0,5,0,0)};
        page.Controls.Add(licenseText,0,3);
        return page;
    }
    void ShowLicense(){
        SetResetPrompt(false);
        if(licenseText.TextLength==0){
            using(var file=typeof(Dashboard).Assembly.GetManifestResourceStream("ClickBadge.License"))
            using(var reader=new StreamReader(file))
                licenseText.Text=reader.ReadToEnd().Replace("\r\n","\n").Replace("\n",Environment.NewLine);
        }
        settingsPage.Visible=false;licensePage.Visible=true;
        licenseText.Select(0,0);licenseText.ScrollToCaret();backFromLicense.Focus();
    }
    void CloseLicense(){
        ShowPage(true);openLicense.Focus();
    }
    void ShowPage(bool settings){
        licensePage.Visible=false;
        SetResetPrompt(false);
        draft=null;listening=-1;shortcutPage.Visible=false;
        if(settings)RefreshOcrLanguages();
        settingsPage.Visible=settings;capturePage.Visible=!settings;
        home.Current=!settings;preferences.Current=settings;
        home.Invalidate();preferences.Invalidate();
        if(settings)themes[(int)Fluent.Choice].Focus();
        else if(windows.Enabled)windows.Focus();
    }
    protected override bool ProcessCmdKey(ref Message msg,Keys keyData){
        if(keyData==Keys.Escape&&licensePage.Visible){CloseLicense();return true;}
        if(shortcutPage.Visible&&ShortcutInput(keyData))return true;
        if(keyData==Keys.Escape&&settingsPage.Visible){
            if(confirmReset)CancelWindowReset();else ShowPage(false);
            return true;
        }
        return base.ProcessCmdKey(ref msg,keyData);
    }
    void ShowThemeState(){
        themeState.ForeColor=unsavedTheme?Fluent.Danger:Gray;
        themeState.Text=unsavedTheme?I18n.T("Enregistrement impossible. Ce thème ne s’appliquera qu’à cette ouverture."):
            Fluent.Choice==AppTheme.Windows?I18n.T("ClickBadge suit Windows. Le thème actuel est ")+(Fluent.Dark?I18n.T("sombre."):I18n.T("clair.")):
            I18n.T("Ce choix est enregistré pour votre compte. Le thème de Windows reste inchangé.");
    }
    void RefreshSystemTheme(){
        if(Visible&&Enabled&&!IsDisposed&&Fluent.Choice==AppTheme.Windows)ApplyTheme(AppTheme.Windows);
    }
    void ApplyTheme(AppTheme choice){
        if(Fluent.Use(choice)){
            BackColor=Fluent.Canvas;ForeColor=Ink;
            rail.BackColor=Fluent.Rail;preview.BackColor=Fluent.Preview;
            refreshCaptions();
            SetResetPrompt(false);
            keys.ForeColor=hotkeyConflict?Fluent.Danger:Gray;
            Fluent.Style(this);
            UpdateEditor();
            ControlsState();ApplyTitleTheme();
            Invalidate(true);
        }
        ShowThemeState();
    }
}
