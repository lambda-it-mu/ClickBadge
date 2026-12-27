using System;
using System.IO;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

internal static partial class I18n {
    internal const string Windows="Windows", French="fr-FR", American="en-US";
    internal const string FileName="language.txt";
    internal static string Choice {get;private set;}
    internal static string Language {get;private set;}
    static readonly string SystemLanguage=CultureInfo.CurrentUICulture.Name;

    internal static string Resolve(string preference,string systemLanguage){
        if(preference==French||preference==American)return preference;
        return String.Equals(systemLanguage,"fr",StringComparison.OrdinalIgnoreCase)||
            (!String.IsNullOrEmpty(systemLanguage)&&systemLanguage.StartsWith("fr-",StringComparison.OrdinalIgnoreCase))
            ?French:American;
    }

    internal static void Select(string preference){
        Choice=preference==French||preference==American?preference:Windows;
        Language=Resolve(Choice,SystemLanguage);
        // Keep dates, persisted identifiers and the Windows OCR engine independent of the UI.
        CultureInfo.DefaultThreadCurrentUICulture=CultureInfo.GetCultureInfo(Language);
        System.Threading.Thread.CurrentThread.CurrentUICulture=CultureInfo.DefaultThreadCurrentUICulture;
    }

    internal static void Initialize(bool save){
        string pref=LocalPreference.Read(FileName,32);
        if(pref==null){
            try{
                string folder=LocalPreference.Folder;
                pref=Directory.Exists(folder)&&Directory.GetFileSystemEntries(folder).Length!=0?French:Windows;
                if(save&&!File.Exists(Path.Combine(folder,FileName)))LocalPreference.Write(FileName,pref);
            }catch(IOException){}catch(UnauthorizedAccessException){}catch(System.Security.SecurityException){}
        }
        Select(pref);
    }

    internal static string T(string french){
        string translated;
        return Language==American&&french!=null&&English.TryGetValue(french,out translated)?translated:french;
    }
}

partial class Dashboard {
    internal sealed class State {
        internal string Language,Root,Folder;
        internal IntPtr TargetHandle;
        internal int Mode;
        internal bool Automatic,Follow;
        internal ScreenArea Area;
    }
    internal State Reopen {get;private set;}
    readonly ComboBox languageChoice=new FluentComboBox{
        Name="Language",DropDownStyle=ComboBoxStyle.DropDownList,
        Anchor=AnchorStyles.Left|AnchorStyles.Right,Font=new Font("Segoe UI",10)
    };

    TableLayoutPanel BuildLanguageSettings(){
        var card=Stack(new[]{0},new[]{42,0,257},true);
        card.Padding=new Padding(6,1,10,1);
        card.Controls.Add(Symbol("\uE774",15,()=>Blue),0,0);
        card.Controls.Add(Caption(I18n.T("Langue de l’application"),10,()=>Ink,true),1,0);
        languageChoice.AccessibleName=I18n.T("Choisir la langue de l’interface");
        string[] choices={I18n.Windows,I18n.French,I18n.American};
        languageChoice.Items.AddRange(new[]{I18n.T("Utiliser la langue de Windows"),"Français","English (United States)"});
        languageChoice.SelectedIndex=Math.Max(0,Array.IndexOf(choices,I18n.Choice));
        languageChoice.SelectionChangeCommitted+=(s,e)=>{
            if(languageChoice.SelectedIndex<0)return;
            var selected=choices[languageChoice.SelectedIndex];
            BeginInvoke(new Action(()=>ChangeLanguage(selected)));
        };
        card.Controls.Add(languageChoice,2,0);
        return card;
    }

    internal void ChangeLanguage(string choice){
        if(IsDisposed||Reopen!=null||choice==I18n.Choice)return;
        if(busy||album!=null||!LocalPreference.Write(I18n.FileName,choice)){
            languageChoice.SelectedIndex=I18n.Choice==I18n.French?1:I18n.Choice==I18n.American?2:0;
            if(!busy&&album==null)MessageBox.Show(this,I18n.T("Impossible d’enregistrer la langue. Vérifiez le dossier des préférences."),
                "ClickBadge",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            return;
        }
        var target=windows.SelectedItem as Target;
        Reopen=new State{Language=choice,Root=root,Folder=folder.Text,
            TargetHandle=target==null?IntPtr.Zero:target.Handle,Mode=mode.SelectedIndex,
            Automatic=automatic.Checked,Follow=follow.Checked,Area=areaChoice};
        Close();
    }

    internal void Restore(State state){
        Shown+=(s,e)=>{
            root=state.Root;folder.Text=state.Folder;
            automatic.Checked=state.Automatic;follow.Checked=state.Follow;
            int index=-1;
            for(int i=0;i<windows.Items.Count;i++)
                if(((Target)windows.Items[i]).Handle==state.TargetHandle){index=i;break;}
            windows.SelectedIndex=index;
            mode.SelectedIndex=state.Mode;
            areaChoice=state.Area;
            ResetPreview();
            ShowPage(true);
            languageChoice.Focus();
        };
    }
}
