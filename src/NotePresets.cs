using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

sealed partial class NoteWindow {
    readonly Dictionary<TextNote,NoteStyle> original=new Dictionary<TextNote,NoteStyle>();
    readonly Dictionary<TextNote,string> chosen=new Dictionary<TextNote,string>();
    readonly ComboBox presets=ListBoxFor();
    readonly Label styleLabel=Caption(I18n.T("Style"));
    readonly TextBox styleName=new TextBox{MaxLength=StyleFiles.NameLength,Visible=false,
        Anchor=AnchorStyles.Left|AnchorStyles.Right,AccessibleName=I18n.T("Nom du style")};
    readonly Button saveAs=ButtonFor(I18n.T("Enregistrer sous…")),manage=ButtonFor(I18n.T("Gérer ▾"));
    readonly ContextMenuStrip menu=new ContextMenuStrip();
    readonly ToolStripMenuItem updateStyle=new ToolStripMenuItem(I18n.T("Mettre à jour…"));
    readonly ToolStripMenuItem undoImport=new ToolStripMenuItem(I18n.T("Historique des imports…"));
    ToolStripItem renameStyle,removeStyle,exportStyles;
    TableLayoutPanel styleRow,fields,actions;
    NoteLibrary library;
    bool listing,naming,renaming;
    string SelectedStyle {get{return presets.SelectedIndex>0?(string)presets.SelectedItem:null;}}
    bool ValidStyle {get{return canvas.Current!=null&&ink.Valid&&(transparent.Checked||paper.Valid);}}
    void BuildStyles(TableLayoutPanel page,TableLayoutPanel side,TableLayoutPanel buttons){
        fields=side;actions=buttons;
        styleRow=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=5,RowCount=1,Margin=Padding.Empty};
        styleRow.RowStyles.Add(new RowStyle(SizeType.Percent,100));
        styleRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,165));
        styleRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        styleRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,0));
        styleRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,183));
        styleRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,134));
        page.Controls.Add(styleRow,0,0);page.SetColumnSpan(styleRow,2);
        presets.AccessibleName=I18n.T("Styles d’annotations textuelles");
        styleRow.Controls.Add(styleLabel,0,0);styleRow.Controls.Add(presets,1,0);styleRow.Controls.Add(styleName,2,0);
        styleRow.Controls.Add(saveAs,3,0);styleRow.Controls.Add(manage,4,0);
        saveAs.BackColor=Fluent.Accent;
        saveAs.Click+=(s,e)=>{if(naming)SaveStyle();else BeginName(false);};
        manage.Click+=(s,e)=>{if(naming)EndName();else menu.Show(manage,0,manage.Height);};
        updateStyle.Click+=(s,e)=>ChangeStyle(false);
        menu.Items.Add(updateStyle);
        renameStyle=menu.Items.Add(I18n.T("Renommer…"),null,(s,e)=>BeginName(true));
        removeStyle=menu.Items.Add(I18n.T("Supprimer…"),null,(s,e)=>ChangeStyle(true));
        menu.Items.Add(new ToolStripSeparator());
        exportStyles=menu.Items.Add(I18n.T("Exporter des styles…"),null,(s,e)=>ExchangeStyles(false));
        menu.Items.Add(I18n.T("Importer des styles…"),null,(s,e)=>ExchangeStyles(true));
        undoImport.Click+=(s,e)=>UndoImports();
        menu.Items.Add(undoImport);
        Disposed+=(s,e)=>menu.Dispose();
        styleName.TextChanged+=(s,e)=>RefreshStyles();
        presets.SelectedIndexChanged+=(s,e)=>UseStyle();
        presets.SelectionChangeCommitted+=(s,e)=>UseStyle();
        try{library=new NoteLibrary();}
        catch(Exception ex){if(!MarkerWindow.StorageError(ex))throw;}
        ListStyles();
    }
    void ListStyles(){
        listing=true;
        presets.Items.Clear();
        presets.Items.Add(library==null?I18n.T("Styles indisponibles"):I18n.T("Réglages à l’ouverture"));
        if(library!=null)foreach(string name in library.Names)presets.Items.Add(name);
        listing=false;ShowChoice();
    }
    void ShowChoice(){
        listing=true;
        string name;
        presets.SelectedIndex=canvas.Current!=null&&chosen.TryGetValue(canvas.Current,out name)?presets.Items.IndexOf(name):0;
        listing=false;
    }
    NoteStyle SelectedSettings(){
        return SelectedStyle==null?original[canvas.Current]:library.Get(SelectedStyle);
    }
    void UseStyle(){
        if(listing||loading||naming||canvas.Current==null||library==null||presets.SelectedIndex<0)return;
        if(SelectedStyle==null)chosen.Remove(canvas.Current);
        else chosen[canvas.Current]=SelectedStyle;
        SelectedSettings().Apply(canvas.Current);
        LoadNote(canvas.Index);
    }
    void RefreshStyles(){
        bool available=library!=null&&canvas.Current!=null;
        styleRow.Enabled=library!=null;
        presets.Enabled=available;
        renameStyle.Enabled=removeStyle.Enabled=available&&SelectedStyle!=null;
        exportStyles.Enabled=library!=null&&library.Names.Any();
        undoImport.Enabled=library!=null&&library.CanUndo;
        undoImport.ToolTipText=undoImport.Enabled?I18n.T("Choisir les imports à annuler et vérifier les styles concernés."):I18n.T("Aucun import à annuler dans cette bibliothèque.");
        if(!available){updateStyle.Enabled=saveAs.Enabled=false;styleLabel.Text=I18n.T("Style");return;}
        bool changed=SelectedSettings().Encode()!=new NoteStyle(canvas.Current).Encode();
        styleLabel.Text=naming?I18n.T("Nom du style"):changed?I18n.T("Style modifié"):I18n.T("Style");
        saveAs.Enabled=naming?!String.IsNullOrWhiteSpace(styleName.Text):ValidStyle;
        updateStyle.Enabled=SelectedStyle!=null&&ValidStyle&&changed;
    }
    void BeginName(bool rename){
        naming=true;renaming=rename;
        styleName.Text=rename?SelectedStyle:"";
        styleRow.ColumnStyles[1].Width=0;styleRow.ColumnStyles[2].Width=100;
        presets.Visible=false;styleName.Visible=true;
        saveAs.Text=rename?I18n.T("Renommer"):I18n.T("Créer");manage.Text=I18n.T("Annuler");
        fields.Enabled=canvas.Enabled=actions.Enabled=false;
        AcceptButton=saveAs;hint.ForeColor=Fluent.Subtle;
        hint.Text=rename?(library.UndoTouches(SelectedStyle)?I18n.T("Les imports liés à ce style ne pourront plus être annulés."):
            I18n.T("Le changement de nom est enregistré immédiatement.")):
            I18n.T("Le style conserve la mise en forme, sans le texte ni les positions.");
        RefreshStyles();styleName.Focus();styleName.SelectAll();
    }
    void EndName(){
        naming=false;renaming=false;
        styleRow.ColumnStyles[2].Width=0;styleRow.ColumnStyles[1].Width=100;
        styleName.Visible=false;presets.Visible=true;
        saveAs.Text=I18n.T("Enregistrer sous…");manage.Text=I18n.T("Gérer ▾");
        fields.Enabled=canvas.Enabled=actions.Enabled=true;AcceptButton=ok;
        RefreshView();presets.Focus();
    }
    protected override bool ProcessCmdKey(ref Message msg,Keys key){
        if(naming&&key==Keys.Escape){EndName();return true;}
        return base.ProcessCmdKey(ref msg,key);
    }
    void SaveStyle(){
        try{
            if(renaming){
                string old=SelectedStyle;
                string name=library.Rename(old,styleName.Text);
                foreach(var n in Result.Where(n=>chosen.ContainsKey(n)&&chosen[n]==old))chosen[n]=name;
            }else chosen[canvas.Current]=library.Create(styleName.Text,new NoteStyle(canvas.Current));
            ListStyles();EndName();
            if(ok.Enabled)hint.Text=I18n.T("Style enregistré pour ce compte Windows.");
        }catch(Exception ex){StyleError(ex);}
    }
    void ChangeStyle(bool delete){
        string name=SelectedStyle;
        if(name==null||(!delete&&!ValidStyle))return;
        string question=delete?I18n.T("Supprimer le style « ")+name+" » ?":
            I18n.T("Remplacer le style « ")+name+I18n.T(" » par les réglages affichés ?");
        question+=I18n.T("\n\nLes sessions enregistrées et les préférences resteront inchangées.");
        if(library.UndoTouches(name))question+=I18n.T("\nLes imports liés à ce style ne pourront plus être annulés.");
        if(MessageBox.Show(this,question,presets.AccessibleName,MessageBoxButtons.YesNo,MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
        try{
            if(delete){
                library.Remove(name);
                foreach(var n in Result.Where(n=>chosen.ContainsKey(n)&&chosen[n]==name))chosen.Remove(n);
                ListStyles();
            }else library.Update(name,new NoteStyle(canvas.Current));
            RefreshView();
            if(ok.Enabled)hint.Text=delete?I18n.T("Style supprimé. Les réglages affichés sont conservés."):
                I18n.T("Style mis à jour pour ce compte Windows.");
        }catch(Exception ex){StyleError(ex);}
    }
    void StyleError(Exception ex){
        if(!MarkerWindow.StorageError(ex)&&!(ex is InvalidOperationException))throw ex;
        MessageBox.Show(this,ex is ArgumentException||ex is InvalidOperationException?ex.Message:
            I18n.T("Enregistrement impossible. Vérifiez le dossier de préférences."),presets.AccessibleName,MessageBoxButtons.OK,MessageBoxIcon.Warning);
        if(naming)styleName.Focus();
    }
    void UndoImports(){
        if(naming||library==null||!library.CanUndo)return;
        int count;
        using(var dialog=new StyleExchangeWindow<NoteStyle>(library,library.UndoPreview(),false,undoing:true)){
            if(dialog.ShowDialog(this)!=DialogResult.OK)return;
            count=dialog.Count;
        }
        // Keep the draft formatting, including on captions that used a removed copy.
        var remaining=new HashSet<string>(library.Names,StringComparer.OrdinalIgnoreCase);
        foreach(var n in chosen.Keys.ToArray())if(!remaining.Contains(chosen[n]))chosen.Remove(n);
        ListStyles();
        RefreshStyles();
        ShowTransferResult((count==1?I18n.T("Dernier import annulé."):count+I18n.T(" imports annulés."))+I18n.T(" Les sessions restent inchangées."));
    }
    void ExchangeStyles(bool import){
        if(library==null||naming)return;
        string result=StyleExchangeWindow<NoteStyle>.Exchange(this,library,import,SelectedStyle);
        if(result==null)return;
        if(import){ListStyles();RefreshStyles();}
        ShowTransferResult(result);
    }
    void ShowTransferResult(string result){
        if(ok.Enabled||canvas.Current!=null&&canvas.Current.Text.Length==0){
            hint.ForeColor=Fluent.Subtle;
            hint.Text=result;
        }
    }
}
