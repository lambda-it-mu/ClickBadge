using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Runtime.InteropServices;

static class Shortcuts {
    const string FileName="raccourcis.txt";
    const Keys AltGr=Keys.Control|Keys.Alt;
    internal static Keys[] Defaults(){
        return new[]{Keys.Alt|Keys.Q,Keys.Alt|Keys.Z,Keys.Alt|Keys.D,Keys.Alt|Keys.F};
    }
    internal static bool Allowed(Keys chord){
        int letter=(int)(chord&Keys.KeyCode);
        var mods=chord&Keys.Modifiers;
        return letter>='A'&&letter<='Z'&&(mods==Keys.Control||mods==Keys.Alt||mods==AltGr);
    }
    internal static string Label(Keys chord){
        var mods=chord&Keys.Modifiers;
        return (mods==Keys.Control?"Ctrl":mods==Keys.Alt?"Alt":"Alt Gr")+" + "+(char)(chord&Keys.KeyCode);
    }
    static bool Valid(Keys[] values){
        return values.Length==4&&values.All(Allowed)&&values.Distinct().Count()==4;
    }
    internal static Keys[] Load(){
        string value=LocalPreference.Read(FileName,64);
        if(value==null||value.Length!=8)return Defaults();
        var result=new Keys[4];
        for(int i=0;i<4;i++){
            char prefix=value[2*i];
            var mod=prefix=='C'?Keys.Control:prefix=='A'?Keys.Alt:prefix=='G'?AltGr:Keys.None;
            result[i]=mod|(Keys)value[2*i+1];
        }
        return Valid(result)?result:Defaults();
    }
    internal static bool Save(Keys[] values){
        if(!Valid(values))return false;
        string data="";
        foreach(Keys key in values){
            var mods=key&Keys.Modifiers;
            data+=(mods==Keys.Control?"C":mods==Keys.Alt?"A":"G")+(char)(key&Keys.KeyCode);
        }
        return LocalPreference.Write(FileName,data);
    }
    [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr h,int id,uint mods,uint key);
    [DllImport("user32.dll")] internal static extern bool UnregisterHotKey(IntPtr h,int id);
    internal static bool Register(IntPtr window,int id,Keys chord){
        if(!Allowed(chord))return false;
        uint mods=(chord&Keys.Modifiers)==Keys.Control?2u:(chord&Keys.Modifiers)==Keys.Alt?1u:3u;
        return RegisterHotKey(window,id,0x4000u|mods,(uint)(chord&Keys.KeyCode)); // MOD_NOREPEAT
    }
    internal static string Unavailable(IntPtr window,Keys[] values){
        const int probe=100;
        foreach(var chord in values){
            if(!Register(window,probe,chord))return Label(chord)+I18n.T(" est indisponible dans Windows.");
            UnregisterHotKey(window,probe);
        }
        return null;
    }
}

partial class Dashboard {
    readonly string[] shortcutNames={I18n.T("Capture manuelle"),I18n.T("Capture avec repère"),I18n.T("Pause / reprise"),I18n.T("Arrêt")};
    readonly Label[] shortcutLabels=new Label[4],shortcutActions=new Label[4];
    // Help must remain available while the capture target has focus.
    readonly ToolTip shortcutTips=new ToolTip{ShowAlways=true,InitialDelay=450,ReshowDelay=100,AutoPopDelay=10000};
    readonly string[] shortcutHelp={
        I18n.T(" pour capturer la zone (fenêtre ou onglet)."),
        I18n.T(" pour capturer la zone (fenêtre ou onglet) en marquant l’emplacement de la souris."),
        I18n.T(" pour suspendre les captures pendant une saisie confidentielle.\r\nAppuyez de nouveau pour reprendre les captures."),
        I18n.T(" pour terminer la session.")
    };
    void RefreshShortcutRail(){
        for(int i=0;i<shortcuts.Length;i++){
            string label=Shortcuts.Label(shortcuts[i]);
            shortcutLabels[i].Text=label;
            string help=label+shortcutHelp[i];
            if(ZoneMode&&i<2)help=help.Replace(I18n.T("la zone (fenêtre ou onglet)"),I18n.T("la zone de l’écran"));
            foreach(var part in new[]{shortcutLabels[i],shortcutActions[i]}){
                shortcutTips.SetToolTip(part,help);
                part.AccessibleDescription=help;
            }
        }
    }
    readonly FluentButton[] editShortcut=new FluentButton[4];
    Keys[] shortcuts=Shortcuts.Load(),draft;
    int listening=-1;
    TableLayoutPanel shortcutPage;
    Label shortcutMessage;
    FluentButton saveShortcuts,openShortcuts,resetShortcuts,backShortcuts;
    TableLayoutPanel BuildShortcuts(){
        var page=Stack(new[]{46,44,52,52,52,52,52,0,44},new[]{0});
        page.Padding=new Padding(16,3,16,12);
        page.Controls.Add(Caption(I18n.T("Raccourcis clavier"),17,()=>Ink,true),0,0);
        page.Controls.Add(Caption(I18n.T("Choisissez une commande, puis appuyez sur Ctrl, Alt ou Alt Gr avec une lettre de A à Z."),10,()=>Gray),0,1);
        string[] icons={"\uE722","\uE77C","\uE769","\uE71A"};
        for(int i=0;i<4;i++){
            int index=i;
            var row=Stack(new[]{0},new[]{42,0,161},true);
            row.Margin=new Padding(0,2,0,2);
            row.Padding=new Padding(6,1,10,1);
            row.Controls.Add(Symbol(icons[i],14,()=>Blue),0,0);
            row.Controls.Add(Caption(shortcutNames[i],10,()=>Ink,true),1,0);
            var button=editShortcut[i]=Command("",null,(s,e)=>{
                listening=listening==index?-1:index;
                UpdateEditor();
            });
            button.Leave+=(s,e)=>{if(listening==index){listening=-1;UpdateEditor();}};
            row.Controls.Add(button,2,0);page.Controls.Add(row,0,i+2);
        }
        shortcutMessage=Caption("",9.6f,()=>Blue,true);
        page.Controls.Add(shortcutMessage,0,6);
        var warning=Stack(new[]{0},new[]{40,0},true);
        warning.Padding=new Padding(4,2,10,2);
        warning.Controls.Add(Symbol("\uE946",14,()=>Blue),0,0);
        warning.Controls.Add(Caption(I18n.T("Ces touches ont priorité sur la fenêtre cible ou, en mode Zone de l’écran, dans toutes les applications. Alt Gr équivaut à Ctrl + Alt."),9.3f,()=>Ink),1,0);
        page.Controls.Add(warning,0,7);
        var actions=Stack(new[]{0},new[]{252,0,100,124});
        resetShortcuts=Command(I18n.T("Rétablir les raccourcis par défaut"),null,(s,e)=>{
            draft=Shortcuts.Defaults();listening=-1;UpdateEditor();
        });
        resetShortcuts.Margin=new Padding(0,5,0,5);
        actions.Controls.Add(resetShortcuts,0,0);
        backShortcuts=Command(I18n.T("Retour"),null,(s,e)=>ShowPage(true));
        actions.Controls.Add(backShortcuts,2,0);
        saveShortcuts=Command(I18n.T("Enregistrer"),null,(s,e)=>SaveShortcuts());
        actions.Controls.Add(saveShortcuts,3,0);
        page.Controls.Add(actions,0,8);
        return page;
    }
    void EditShortcuts(){
        if(album!=null||busy)return;
        SetResetPrompt(false);
        draft=(Keys[])shortcuts.Clone();listening=-1;
        settingsPage.Visible=false;shortcutPage.Visible=true;
        UpdateEditor();editShortcut[0].Focus();
    }
    void UpdateEditor(string error=null){
        if(draft==null)return;
        bool duplicate=false;
        for(int i=0;i<4;i++){
            var button=editShortcut[i];
            bool repeated=draft.Count(k=>k==draft[i])>1;
            duplicate|=repeated;
            button.Text=i==listening?I18n.T("En attente…"):Shortcuts.Label(draft[i]);
            button.AccessibleName=shortcutNames[i]+", "+button.Text+I18n.T(", modifier");
            button.Glyph=i==listening?null:"\uE70F";
            button.BackColor=i==listening?Jade:repeated?Fluent.Danger:Fluent.Input;
            button.Invalidate();
        }
        if(error==null&&listening<0&&duplicate)error=I18n.T("Raccourci en double. Modifiez l’une des commandes en rouge.");
        bool changed=!draft.SequenceEqual(shortcuts);
        backShortcuts.AccessibleName=backShortcuts.Text=changed||listening>=0?I18n.T("Annuler"):I18n.T("Retour");
        saveShortcuts.Enabled=!duplicate&&listening<0&&changed;
        saveShortcuts.BackColor=Jade;
        shortcutMessage.ForeColor=error==null?Blue:Fluent.Danger;
        shortcutMessage.Text=error??(listening>=0?I18n.T("Appuyez sur le raccourci souhaité ou sur Échap pour annuler la saisie."):
            changed?I18n.T("Enregistrez pour appliquer ces raccourcis aux prochaines sessions."):I18n.T("Ces raccourcis sont enregistrés pour votre compte Windows."));
    }
    bool ShortcutInput(Keys key){
        if(key==Keys.Escape){
            if(listening<0)ShowPage(true);
            else{listening=-1;UpdateEditor();}
            return true;
        }
        if(listening<0||key==Keys.Tab||key==(Keys.Shift|Keys.Tab))return false;
        var code=key&Keys.KeyCode;
        if(code==Keys.ControlKey||code==Keys.Menu||code==Keys.ShiftKey)return true;
        if(!Shortcuts.Allowed(key)||(GetAsyncKeyState((int)Keys.LWin)&0x8000)!=0||(GetAsyncKeyState((int)Keys.RWin)&0x8000)!=0){
            UpdateEditor(I18n.T("Utilisez Ctrl, Alt ou Alt Gr avec une lettre de A à Z, sans Maj."));
            return true;
        }
        draft[listening]=key;listening=-1;
        UpdateEditor();
        return true;
    }
    void SaveShortcuts(){
        if(!saveShortcuts.Enabled||album!=null||draft==null)return;
        string error=Shortcuts.Unavailable(Handle,draft);
        if(error!=null){UpdateEditor(error+I18n.T(" Choisissez un autre raccourci."));return;}
        if(!Shortcuts.Save(draft)){UpdateEditor(I18n.T("Enregistrement impossible. Vérifiez vos droits d’accès."));return;}
        shortcuts=(Keys[])draft.Clone();
        RefreshShortcutRail();
        UpdateEditor();
    }

    // RegisterHotKey is global. Area mode spans applications, window modes require focus.
    const int FirstShortcut=7;
    const int Manual=0,Marked=1,PauseResume=2,StopSession=3;
    int requested,registered;
    void SyncShortcuts(bool active){
        int wanted=!active?0:running?15:(1<<PauseResume)|(1<<StopSession);
        if(wanted==requested)return;
        requested=wanted;
        string failed=null;
        for(int i=0;i<4;i++){
            int bit=1<<i;
            if((wanted&bit)==0){
                if((registered&bit)!=0)Shortcuts.UnregisterHotKey(Handle,FirstShortcut+i);
                registered&=~bit;
            }else if((registered&bit)==0){
                if(Shortcuts.Register(Handle,FirstShortcut+i,shortcuts[i]))registered|=bit;
                else failed=Shortcuts.Label(shortcuts[i]);
            }
        }
        hotkeyConflict=failed!=null;
        keys.ForeColor=hotkeyConflict?Fluent.Danger:Gray;
        keys.Text=hotkeyConflict?failed+I18n.T(" indisponible"):active&&source!=null&&source.IsRegion?I18n.T("Toutes les applications"):I18n.T("Sur la cible au premier plan");
        if(hotkeyConflict)status.Text=keys.Text+I18n.T(". Utilisez les boutons Pause et Arrêter.");
    }
    protected override void OnHandleDestroyed(EventArgs e){
        SyncShortcuts(false);
        base.OnHandleDestroyed(e);
    }
}
