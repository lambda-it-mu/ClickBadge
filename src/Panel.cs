using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Windows.Automation;
using System.Linq;

partial class Dashboard : FluentForm {
    [DllImport("user32.dll")] static extern short GetAsyncKeyState(int key);
    static Color Ink {get{return Fluent.Ink;}}
    static Color Blue {get{return Fluent.Accent;}}
    static Color Jade {get{return Fluent.Success;}}
    static Color Gray {get{return Fluent.Subtle;}}
    readonly ComboBox windows=new FluentComboBox(),mode=new FluentComboBox();
    readonly CheckBox automatic=new SettingToggle(),follow=new SettingToggle();
    readonly PictureBox preview=new PictureBox();
    readonly Timer clock=new Timer{Interval=15};
    Button refresh,check,go,pause,stop,choose,sort,share,rules,links;
    Label folder,status,note,counter,keys,badge;
    Source source;
    Album album;
    string root=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Captures");
    int generation;
    bool running,busy,waiting,hotkeyConflict;
    int previous=-1;
    long nextTabCheck,due;
    readonly Stopwatch watch=Stopwatch.StartNew();
    public Dashboard(Target demo=null,bool rememberDemo=false) : base(WindowRole.Accueil){
        SuspendLayout();
        Text="ClickBadge   •   1.48.0";
        Font=new Font("Segoe UI",10f);
        StartPosition=FormStartPosition.CenterScreen;
        AutoScaleDimensions=new SizeF(96,96);
        AutoScaleMode=AutoScaleMode.Dpi;
        demoTarget=demo;
        BuildHome();
        windows.SelectedIndexChanged+=(s,e)=>ResetPreview();
        mode.SelectedIndexChanged+=(s,e)=>{areaChoice=null;ResetPreview();RefreshShortcutRail();};
        clock.Tick+=Tick;
        Shown+=(s,e)=>{
            if(demo==null)Reload();
            else {windows.Items.Add(demo);windows.SelectedIndex=0;}
        };
        FormClosing+=(s,e)=>{End("");if(busy){e.Cancel=true;status.Text=I18n.T("Dernière opération en cours. Refermez dans un instant.");}};
        ResumeLayout(true);
        if(demo==null||rememberDemo)RememberWindow();
    }
    void Reload(){
        windows.Items.Clear();
        foreach(var t in Target.List()) windows.Items.Add(t);
        if(windows.Items.Count>0)windows.SelectedIndex=0;
        ResetPreview();
    }
    bool ZoneMode {get{return mode.SelectedIndex==2;}}
    ScreenArea areaChoice;
    FormWindowState previousState;
    async void SelectArea(){
        if(busy||album!=null||!ZoneMode)return;
        areaChoice=null;ResetPreview();busy=true;ControlsState();
        try{
            Hide();await Task.Delay(200);
            using(var picker=new AreaPicker()){
                if(picker.ShowDialog()!=DialogResult.OK){status.Text=I18n.T("Sélection annulée.");return;}
                areaChoice=new ScreenArea(picker.Selected);
            }
            await Task.Delay(180);
            busy=false;
            await Inspect();
        }catch(Exception e){status.Text=Reason(e);}
        finally{busy=false;ControlsState();Show();Activate();}
    }
    void ResetPreview(){
        if(source!=null)source.Dispose();
        source=null;
        ShowImage(null);
        var target=windows.SelectedItem as Target;
        zoneLabel.Visible=ZoneMode;windows.Visible=!ZoneMode;
        if(!hotkeyConflict)keys.Text=ZoneMode?I18n.T("Toutes les applications"):I18n.T("Sur la cible au premier plan");
        sourceLabel.Text=ZoneMode?I18n.T("Zone"):I18n.T("Fenêtre");
        zoneLabel.Text=areaChoice==null?I18n.T("Tracez une zone avec la souris"):areaChoice.Bounds.Width+" × "+areaChoice.Bounds.Height+" px    •    X "+areaChoice.Bounds.X+"   Y "+areaChoice.Bounds.Y;
        ((FluentButton)refresh).Glyph=ZoneMode?"\uE722":"\uE72C";
        refresh.Text=ZoneMode?I18n.T("Délimiter…"):I18n.T("Actualiser");refresh.AccessibleName=refresh.Text;
        tips.SetToolTip(refresh,ZoneMode?I18n.T("Dessinez le rectangle à capturer. Échap annule la sélection."):I18n.T("Actualiser la liste des fenêtres"));
        if(!ZoneMode&&target!=null&&target.Hosted&&mode.SelectedIndex!=0){
            mode.SelectedIndex=0;
            return;
        }
        note.Text=ZoneMode?I18n.T("Tout ce qui apparaît dans le rectangle sera capturé, y compris les fenêtres partielles et les notifications."):
            target!=null&&target.Hosted?I18n.T("Cette application Windows se capture en fenêtre entière. Pour isoler une partie visible, choisissez Zone de l’écran."):
            target!=null&&target.Explorer?(mode.SelectedIndex==0?
            I18n.T("La fenêtre de l’Explorateur inclut les barres et les volets. Pour la liste des fichiers seule, choisissez Onglet actif uniquement."):
            I18n.T("Seule la liste des fichiers de l’onglet actif est capturée. Un changement d’onglet met la capture en pause.")) :
            target!=null&&(target.NotepadPlus||target.Terminal)?(mode.SelectedIndex==0?
                I18n.T("La fenêtre inclut les barres et l’onglet affiché. Pour le contenu seul, choisissez Onglet actif uniquement."):
                I18n.T("Affichez la barre d’onglets et une seule zone de contenu. Un changement d’onglet met la capture en pause.")):
            mode.SelectedIndex==0?I18n.T("La fenêtre inclut les barres et l’onglet affiché. Pour Citrix et RDP, choisissez la fenêtre de session restaurée."):I18n.T("Affichez l’onglet voulu avant l’aperçu. Le recadrage dépend de l’accessibilité du navigateur. Gardez cet onglet actif.");
        status.Text=I18n.T("Vérifiez l’aperçu et les données visibles avant de démarrer.");
        ControlsState();
    }
    void ShowImage(Image image){
        var old=preview.Image;preview.Image=image;if(old!=null)old.Dispose();
    }
    void ControlsState(){
        bool locked=album!=null;
        preferences.Enabled=links.Enabled=rules.Enabled=share.Enabled=sort.Enabled=refresh.Enabled=windows.Enabled=choose.Enabled=!locked&&!busy;
        mode.Enabled=!locked&&!busy;
        check.Enabled=!locked&&!busy&&(ZoneMode||windows.SelectedItem!=null);
        go.Enabled=!locked&&!busy&&source!=null;
        pause.Enabled=stop.Enabled=locked;
        pause.Text=running||!locked?I18n.T("Pause"):I18n.T("Reprendre");
        foreach(var b in new[]{go,stop,pause,refresh,check,choose})
            b.BackColor=!b.Enabled?Fluent.Active:b==go||b==check&&source==null?Jade:b==stop?Fluent.Danger:Gray;
        ((FluentButton)pause).Glyph=running||!locked?"\uE769":"\uE768";
        badge.Text=locked?(running?I18n.T("●   Capture active"):I18n.T("Ⅱ   En pause")):(source==null?I18n.T("Configuration"):I18n.T("Aperçu prêt"));
        if(!locked&&counter.Text=="")counter.Text=I18n.T("0 image");
        badge.ForeColor=running?Fluent.Danger:source==null?Gray:Jade;
        Text=(running?I18n.T("● Enregistrement   |   "):locked?I18n.T("En pause   |   "):"")+"ClickBadge   •   1.48.0";
    }
    void SortCaptures(){
        if(album!=null||busy)return;
        using(var editor=new SortWindow()){
            string dir=folder.Text;
            if(!File.Exists(Path.Combine(dir,"Etapes.csv"))){
                dir=SortWindow.Choose(this,root);
                if(dir==null)return;
            }
            if(!editor.LoadSession(dir,this))return;
            if(editor.ShowDialog(this)==DialogResult.OK){
                folder.Text=editor.Output;
                counter.Text=editor.Count+(editor.Count==1?I18n.T(" image"):I18n.T(" images"));
                status.Text=I18n.T("Tri terminé. Cliquez sur Ouvrir pour retrouver les captures renumérotées.");
            }
        }
    }
    void Pick(){
        using(var dialog=new FolderBrowserDialog{Description=I18n.T("Dossier local des sessions"),SelectedPath=root}){
            if(dialog.ShowDialog()!=DialogResult.OK)return;
            if(dialog.SelectedPath.StartsWith(@"\\") || new DriveInfo(Path.GetPathRoot(dialog.SelectedPath)).DriveType==DriveType.Network){
                status.Text=I18n.T("Choisissez un disque local.");return;
            }
            try{folder.Text=root=LocalSession.DirectoryPath(dialog.SelectedPath);}
            catch(Exception e){status.Text=e.Message;}
        }
    }
    void Open(){
        try{
            LocalSession.DirectoryPath(folder.Text);
            if(!Directory.Exists(folder.Text)){status.Text=I18n.T("Le dossier sera créé au démarrage.");return;}
            Process.Start(new ProcessStartInfo(folder.Text){UseShellExecute=true});
        }catch(Exception e){status.Text=e.Message;}
    }
    static string Reason(Exception e){
        if(e is ElementNotAvailableException || e is ElementNotEnabledException)
            return I18n.T("Onglet indisponible. Arrêtez puis vérifiez l’aperçu.");
        if(e is COMException)return I18n.T("Capture indisponible (")+e.HResult.ToString("X8")+I18n.T("). Vérifiez la source et les restrictions.");
        return e.Message;
    }
    internal async Task Inspect(){
        if(ZoneMode&&areaChoice==null){SelectArea();return;}
        ResetPreview();
        bool hide=ZoneMode&&Visible;
        if(hide)Hide();
        busy=true;ControlsState();
        int g=generation;
        status.Text=I18n.T("Vérification de la fenêtre…");
        try{
            if(hide)await Task.Delay(200);
            var s=ZoneMode?new Source(areaChoice):new Source((Target)windows.SelectedItem,mode.SelectedIndex==1);
            if(demoTarget==null)s.Configure(new ProfileStore());
            using(var shot=await s.Take(true,null,false)){
                if(g!=generation)return;
                source=s;
                ShowImage(new Bitmap(shot.Image));
                note.Text=shot.Image.Width+" × "+shot.Image.Height+" px    •    "+(s.IsRegion?I18n.T("Zone fixe de l’écran"):s.Tab==null?I18n.T("Fenêtre complète"):I18n.T("Contenu de l’onglet actif"))+I18n.T("    •    Aperçu en mémoire, sans fichier.");
                if(s.MatchHint!=null)note.Text+="\r\n"+s.MatchHint;
                status.Text=ZoneMode?I18n.T("Tout élément visible sera enregistré. ClickBadge se réduira au démarrage."):I18n.T("Vérifiez ce cadrage. Si l’image est noire ou masquée, ne démarrez pas.");
            }
        } catch(Exception e){status.Text=Reason(e);}
        finally{busy=false;ControlsState();if(hide){Show();Activate();}}
    }
    void Start(){
        try{
            string unavailable=Shortcuts.Unavailable(Handle,shortcuts);
            if(unavailable!=null){status.Text=unavailable+I18n.T(" Modifiez les raccourcis dans Paramètres.");return;}
            source.Start();
            if(root.StartsWith(@"\\") || new DriveInfo(Path.GetPathRoot(root)).DriveType==DriveType.Network)
                throw new Exception(I18n.T("Choisissez un dossier local."));
            source.Configure(new ProfileStore());
            album=new Album(root,source.ApplicationToken);
            folder.Text=album.Folder;
            counter.Text=I18n.T("0 image");
            ResumeSession();
            if(source.IsRegion){previousState=WindowState;WindowState=FormWindowState.Minimized;}
        }catch(Exception e){End(Reason(e));}
    }
    void ResumeSession(){
        running=true;previous=-1;waiting=false;nextTabCheck=0;
        status.Text=source.IsRegion?I18n.T("Zone fixe active. Les raccourcis fonctionnent dans toutes les applications."):I18n.T("Revenez dans la fenêtre cible. Seul le premier plan déclenche les captures.");
        SyncShortcuts(source.Active);
        clock.Start();ControlsState();
    }
    void SuspendSession(string why){
        generation++;running=false;waiting=false;
        if(source!=null)source.Dispose();
        status.Text=why;ControlsState();
        SyncShortcuts(album!=null&&source.Active);
    }
    void Toggle(){
        if(album==null)return;
        if(running)SuspendSession(I18n.T("En pause. Les nouveaux clics sont ignorés."));
        else if(!busy){
            try{source.Start();ResumeSession();}
            catch(Exception e){status.Text=Reason(e);}
        }
    }
    void End(string why){
        clock.Stop();
        if(album!=null&&source.IsRegion&&WindowState==FormWindowState.Minimized)WindowState=previousState;
        if(album!=null)album.Dispose();
        album=null;
        SuspendSession(why);
        ResetPreview();status.Text=why;
    }
    protected override void WndProc(ref Message m){
        if(m.Msg==0x312 && album!=null){
            int action=unchecked((int)m.WParam.ToInt64()-FirstShortcut);
            if(action<0||action>=shortcuts.Length||(registered&(1<<action))==0||!source.Active)return;
            if(action==StopSession)End(I18n.T("Session terminée."));
            else if(action==PauseResume)Toggle();
            else if(running&&!busy){
                var p=Cursor.Position;
                if(action==Manual)Save(null,"manuel",false);
                else if(action==Marked){
                    if(source.CanMark(p))Save(p,"repere",false);
                    else status.Text=I18n.T("Placez la souris dans la zone à capturer avant de demander un repère.");
                }
            }
            return;
        }
        // Consuming an Alt chord in the editor must not open the system menu on key-up.
        if(m.Msg==0x112&&(m.WParam.ToInt64()&0xfff0)==0xf100&&draft!=null&&m.LParam==IntPtr.Zero)return;
        base.WndProc(ref m);
        const int WM_SETTINGCHANGE=0x001A;
        if(m.Msg==WM_SETTINGCHANGE&&IsHandleCreated&&Visible&&!Disposing)
            BeginInvoke((Action)RefreshSystemTheme);
    }
    long fitDue;
    Rectangle pendingFrame;
    async void AdjustTab(){
        var s=source;int g=generation;busy=true;
        try{
            await s.FitTab(()=>g==generation&&running);
            if(g==generation){
                note.Text=I18n.T("Onglet actif   •   ")+s.Area.Width+" × "+s.Area.Height+" px";
                status.Text=I18n.T("Cadrage adapté. La session continue.");
            }
        }catch(Exception e){if(g==generation)CaptureError(e);}
        finally{busy=false;ControlsState();}
    }
    bool checking;
    async void VerifyTab(){
        var s=source;int g=generation;checking=true;
        try{await Task.Run(()=>s.Tab.Verify());}
        catch(Exception e){if(g==generation)SuspendSession(Reason(e));}
        finally{checking=false;}
    }
    void Tick(object sender,EventArgs args){
        if(album==null)return;
        bool active=source.Active;
        SyncShortcuts(active);
        if(!running||busy)return;
        try{
            if(!active){
                previous=0;waiting=false;
                source.Target.Check(allowMinimized:true);
                if(source.Target.Minimized){
                    source.Dispose();
                    status.Text=I18n.T("Fenêtre réduite. Restaurez la fenêtre choisie pour poursuivre la capture.");
                }
                return;
            }
            if(source.NeedsTabFit){
                var frame=source.Target.WindowBounds();
                if(frame!=pendingFrame){
                    pendingFrame=frame;fitDue=watch.ElapsedMilliseconds+160;
                    source.Dispose();previous=-1;
                    status.Text=I18n.T("Adaptation du cadrage de l’onglet…");
                }else if(!checking&&watch.ElapsedMilliseconds>=fitDue){fitDue=watch.ElapsedMilliseconds+160;AdjustTab();}
                return;
            }
            pendingFrame=Rectangle.Empty;
            bool restarting=source.Tab==null&&source.NeedsRestart;
            source.AlignWindow();
            if(restarting&&!hotkeyConflict)status.Text=I18n.T("Fenêtre retrouvée. La capture reprend.");
            long now=watch.ElapsedMilliseconds;
            if(source.Tab!=null&&!checking&&now>=nextTabCheck){
                nextTabCheck=now+220;VerifyTab();
            }
            if(!running)return;
            if(automatic.Checked){
                int buttons=((GetAsyncKeyState(1)&32768)!=0?1:0)|((GetAsyncKeyState(2)&32768)!=0?2:0);
                int pressed=buttons & ~previous;
                previous=buttons;
                if(pressed!=0){
                    Point p=Cursor.Position;
                    if(source.CanMark(p)&&(!source.IsRegion||WindowState==FormWindowState.Minimized||!Bounds.Contains(p))){
                        Save(p,pressed==2?"droit":"gauche",true);return;
                    }
                }
            }
            if(waiting&&now>=due){waiting=false;Save(null,"resultat",false);return;}
            source.Update();
        } catch(Exception e){CaptureError(e);}
    }
    void CaptureError(Exception e){
        if(source==null||album==null)return;
        if(!source.IsRegion&&(e is FrameChangedException||source.Target.Minimized)){
            source.Dispose();waiting=false;
            status.Text=I18n.T("Cadrage en cours de mise à jour. Répétez la dernière action si nécessaire.");
            return;
        }
        SuspendSession(Reason(e));
    }
    async void Save(Point? point,string kind,bool click){
        if(!running||busy)return;
        busy=true;waiting=false;
        int g=generation;
        var a=album;
        var current=source;
        try{
            if(current.IsRegion&&kind=="droit"){
                var timer=Stopwatch.StartNew();
                while((Control.MouseButtons&MouseButtons.Right)!=0&&timer.ElapsedMilliseconds<1800&&g==generation)await Task.Delay(20);
                await Task.Delay(320);
                if(g!=generation)return;
            }
            using(var shot=await current.Take(false,point,click)){
                if(g!=generation)return;
                if(!current.IsRegion&&!current.Target.Hosted&&(current.Tab==null||current.Target.NotepadPlus||current.Target.Explorer&&kind=="droit")){
                    if(kind=="droit")status.Text=I18n.T("Clic droit détecté. Laissez le menu ouvert un instant.");
                    await current.Target.IncludeMenus(shot,kind=="droit",()=>g==generation&&running);
                    if(current.Tab!=null&&g==generation)await Task.Run(()=>current.Tab.Verify());
                }
                if(g!=generation)return;
                await Task.Run(()=>a.Save(shot,kind));
                counter.Text=a.Count+(a.Count==1?I18n.T(" image"):I18n.T(" images"));
                if(g!=generation)return;
                ShowImage(new Bitmap(shot.Image));
                note.Text=I18n.T("Dernière image   •   ")+a.Count.ToString("D4")+"   •   "+shot.Image.Width+" × "+shot.Image.Height+" px";
                if(source.MatchHint!=null)note.Text+="\r\n"+source.MatchHint;
                status.Text=I18n.T("Image enregistrée. Faites une courte pause entre deux clics.");
                if(click&&follow.Checked){waiting=true;due=watch.ElapsedMilliseconds+1000;}
            }
        }catch(Exception e){if(g==generation)CaptureError(e);}
        finally{busy=false;ControlsState();}
    }
}
