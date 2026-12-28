using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

sealed partial class RuleManager : FluentForm {
    static Color Ink {get{return Fluent.Ink;}}
    static Color Blue {get{return Fluent.Accent;}}
    static Color Teal {get{return Fluent.Success;}}
    static Color Gray {get{return Fluent.Subtle;}}
    static Color Off {get{return Fluent.Active;}}
    readonly ProfileStore store;
    readonly ComboBox profiles=new FluentComboBox{DropDownStyle=ComboBoxStyle.DropDownList,AccessibleName=I18n.T("Profil OCR"),Anchor=AnchorStyles.Left|AnchorStyles.Right};
    readonly ComboBox recognition=new FluentComboBox{DropDownStyle=ComboBoxStyle.DropDownList,
        AccessibleName=I18n.T("Langue de reconnaissance OCR"),Anchor=AnchorStyles.Left|AnchorStyles.Right};
    readonly TextBox filter=new TextBox{MaxLength=512,AccessibleName=I18n.T("Filtrer les règles"),Anchor=AnchorStyles.Left|AnchorStyles.Right};
    readonly CheckBox exact=Toggle(I18n.T("Source exacte")),reveal=Toggle(I18n.T("Afficher les recherches libres"));
    readonly DataGridView grid=new DataGridView();
    static Color Red {get{return Fluent.Danger;}}
    readonly Button add,edit,remove,undo,save,create,rename,duplicate,deleteProfile;
    readonly Button setDefault,clearDefault,associations;
    readonly Label defaultLabel=Caption("",true);
    string defaultName;
    bool defaultUnavailable;
    enum ProfileAction { Create, Rename, Duplicate }
    readonly Label status=Caption("",true),help=Caption(""),info=Caption("");
    RuleBook book;
    bool listing;
    ProfileRule Current {get{return grid.CurrentRow==null?null:grid.CurrentRow.Tag as ProfileRule;}}
    static Label Caption(string text,bool bold=false){
        return new Label{Text=text,UseMnemonic=false,AutoEllipsis=true,Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleLeft,
            Font=new Font("Segoe UI",10,bold?FontStyle.Bold:FontStyle.Regular),Margin=new Padding(5,0,5,0)};
    }
    static CheckBox Toggle(string text){return new CheckBox{Text=text,AutoSize=true,Anchor=AnchorStyles.Left};}
    static Button ActionFor(string text,Color color,EventHandler click){
        var b=new FluentButton{Text=text,AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,Anchor=AnchorStyles.Left,
            Padding=new Padding(9,5,9,5),FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand,BackColor=color,ForeColor=Color.White,
            Font=new Font("Segoe UI Semibold",9.5f)};
        b.FlatAppearance.BorderSize=0;b.Click+=click;return b;
    }
    static TableLayoutPanel LayoutFor(int minimum,int height,params int[] rows){
        var page=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=rows.Length,
            MinimumSize=new Size(minimum,height),Padding=new Padding(15,9,15,12)};
        page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        foreach(int h in rows)page.RowStyles.Add(h==0?new RowStyle(SizeType.Percent,100):new RowStyle(SizeType.Absolute,h));
        return page;
    }
    static TableLayoutPanel Line(params Control[] controls){
        var row=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=controls.Length,RowCount=1,Margin=Padding.Empty};
        row.RowStyles.Add(new RowStyle(SizeType.Percent,100));
        for(int i=0;i<controls.Length;i++){
            row.ColumnStyles.Add(controls[i] is Button||controls[i] is CheckBox?new ColumnStyle(SizeType.AutoSize):new ColumnStyle(SizeType.Percent,100));
            row.Controls.Add(controls[i],i,0);
        }
        return row;
    }
    static void Enable(Button button,bool state,Color color){button.Enabled=state;button.BackColor=state?color:Off;}
    static void Setup(Form dialog,string title,Size size){
        dialog.SuspendLayout();dialog.Text="ClickBadge   •   "+title;
        dialog.Font=new Font("Segoe UI",10);dialog.AutoScaleDimensions=new SizeF(96,96);dialog.AutoScaleMode=AutoScaleMode.Dpi;
        dialog.ClientSize=size;dialog.StartPosition=FormStartPosition.CenterParent;
        dialog.ForeColor=Ink;dialog.BackColor=Fluent.Canvas;dialog.AutoScroll=true;
    }
    public RuleManager(ProfileStore storage) : base(WindowRole.Profils){
        store=storage;
        Setup(this,I18n.T("Profils et règles OCR"),new Size(1024,674));
        var page=LayoutFor(905,594,48,48,40,44,44,32,0,37,48,37,49);
        var title=Caption(I18n.T("Profils et règles OCR"),true);title.Font=new Font("Segoe UI",17,FontStyle.Bold);
        create=ActionFor(I18n.T("Nouveau profil…"),Blue,(s,e)=>NameProfile(ProfileAction.Create));
        rename=ActionFor(I18n.T("Renommer…"),Blue,(s,e)=>NameProfile(ProfileAction.Rename));
        duplicate=ActionFor(I18n.T("Dupliquer…"),Blue,(s,e)=>NameProfile(ProfileAction.Duplicate));
        deleteProfile=ActionFor(I18n.T("Supprimer le profil…"),Red,(s,e)=>DeleteProfile());
        var reload=ActionFor(I18n.T("Recharger"),Gray,(s,e)=>{if(CanDiscard())LoadNames(book==null?null:book.Draft.Name);});
        page.Controls.Add(Line(title,create,rename,duplicate,deleteProfile),0,0);
        var profileLabel=Caption(I18n.T("Profil OCR"),true);
        associations=ActionFor(I18n.T("Associations…"),Teal,(s,e)=>{
            using(var dialog=new LinkWindow(store,book==null?null:book.Draft.Name))dialog.ShowDialog(this);
        });
        var bar=Line(profileLabel,profiles,associations,reload);
        bar.ColumnStyles[0].SizeType=SizeType.Absolute;bar.ColumnStyles[0].Width=113;
        page.Controls.Add(bar,0,1);
        var languageBar=Line(Caption(recognition.AccessibleName,true),recognition,Caption(I18n.T("Prioritaire pour les captures de ce profil.")));
        languageBar.ColumnStyles[0].SizeType=SizeType.Absolute;languageBar.ColumnStyles[0].Width=245;
        page.Controls.Add(languageBar,0,2);
        recognition.SelectionChangeCommitted+=(s,e)=>{
            var choice=recognition.SelectedItem as RecognitionChoice;
            if(book==null||choice==null||choice.Tag==null)return;
            book.SetRecognition(choice.Tag);RefreshRecognition();Fill(Current);
        };
        setDefault=ActionFor(I18n.T("Définir par défaut"),Teal,(s,e)=>ChangeDefault(false));
        clearDefault=ActionFor(I18n.T("Retirer le choix par défaut"),Gray,(s,e)=>ChangeDefault(true));
        page.Controls.Add(Line(defaultLabel,setDefault,clearDefault),0,3);
        var filterLabel=Caption(I18n.T("Filtrer"),true);
        var search=Line(filterLabel,filter,exact,reveal);
        search.ColumnStyles[0].SizeType=SizeType.Absolute;search.ColumnStyles[0].Width=113;
        page.Controls.Add(search,0,4);
        help.ForeColor=Gray;page.Controls.Add(help,0,5);
        grid.Dock=DockStyle.Fill;grid.BackgroundColor=Color.White;grid.BorderStyle=BorderStyle.None;
        grid.AllowUserToAddRows=grid.AllowUserToDeleteRows=grid.AllowUserToResizeRows=grid.RowHeadersVisible=false;
        grid.MultiSelect=false;grid.SelectionMode=DataGridViewSelectionMode.FullRowSelect;grid.ReadOnly=true;
        grid.ClipboardCopyMode=DataGridViewClipboardCopyMode.Disable;grid.EnableHeadersVisualStyles=false;
        grid.ColumnHeadersDefaultCellStyle.BackColor=Ink;grid.ColumnHeadersDefaultCellStyle.ForeColor=Color.White;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor=Ink;grid.ColumnHeadersDefaultCellStyle.Padding=new Padding(3,6,3,6);
        grid.ColumnHeadersHeightSizeMode=DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        grid.DefaultCellStyle.Padding=new Padding(4,0,4,0);
        grid.DefaultCellStyle.SelectionBackColor=Fluent.Selected;grid.DefaultCellStyle.SelectionForeColor=Ink;
        grid.GridColor=Fluent.Border;grid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
        string[] labels={I18n.T("Type"),I18n.T("Source"),I18n.T("Remplacement"),I18n.T("État"),I18n.T("Casse"),I18n.T("Mot entier")};
        int[] widths={17,22,25,13,10,13};
        for(int i=0;i<labels.Length;i++)grid.Columns.Add(new DataGridViewTextBoxColumn{
            HeaderText=labels[i],FillWeight=widths[i],SortMode=DataGridViewColumnSortMode.NotSortable});
        grid.Columns[4].ToolTipText=I18n.T("Respecter la casse pour cette recherche littérale");
        grid.Columns[2].DefaultCellStyle.BackColor=Fluent.Positive;
        grid.Columns[2].DefaultCellStyle.ForeColor=Teal;
        page.Controls.Add(grid,0,6);
        info.ForeColor=Gray;page.Controls.Add(info,0,7);
        add=ActionFor(I18n.T("Ajouter…"),Blue,(s,e)=>EditRule(null));
        edit=ActionFor(I18n.T("Modifier…"),Blue,(s,e)=>{if(Current!=null)EditRule(Current);});
        remove=ActionFor(I18n.T("Supprimer la règle"),Red,(s,e)=>{
            if(Current==null)return;
            book.Remove(Current);Fill(null);
        });
        undo=ActionFor(I18n.T("Annuler le geste"),Gray,(s,e)=>{book.Undo();RefreshRecognition();ClearSearch();Fill(null);});
        page.Controls.Add(Line(add,edit,remove,Caption(""),undo),0,8);
        page.Controls.Add(Caption(I18n.T("Les règles et la langue sont appliquées après enregistrement du profil. Les captures restent inchangées.")),0,9);
        save=ActionFor(I18n.T("Enregistrer le profil"),Teal,(s,e)=>Commit());
        var close=ActionFor(I18n.T("Fermer"),Gray,(s,e)=>Close());
        page.Controls.Add(Line(status,close,save),0,10);
        Controls.Add(page);
        profiles.SelectedIndexChanged+=(s,e)=>Switch();
        exact.CheckedChanged+=(s,e)=>{filter.Clear();filter.UseSystemPasswordChar=exact.Checked;Fill(null);filter.Focus();};
        filter.TextChanged+=(s,e)=>{if(!listing)Fill(null);};
        reveal.CheckedChanged+=(s,e)=>{if(!listing)Fill(Current);};
        grid.CurrentCellChanged+=(s,e)=>{if(!listing)Actions();};
        grid.CellDoubleClick+=(s,e)=>{if(e.RowIndex>=0&&Current!=null)EditRule(Current);};
        grid.KeyDown+=(s,e)=>{
            if(e.KeyCode==Keys.Enter&&Current!=null){e.SuppressKeyPress=true;EditRule(Current);}
            if(e.KeyCode==Keys.Delete&&Current!=null){e.SuppressKeyPress=true;remove.PerformClick();}
        };
        Shown+=(s,e)=>LoadNames(null);
        FormClosing+=(s,e)=>{if(!CanDiscard())e.Cancel=true;};
        ResumeLayout(true);
    }
    bool CanDiscard(){
        return book==null||!book.Dirty||MessageBox.Show(this,I18n.T("Abandonner les changements non enregistrés de ce profil ?"),
            I18n.T("Règles OCR"),MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)==DialogResult.Yes;
    }
    void ClearSearch(){
        listing=true;filter.Clear();listing=false;
    }
    void ReadDefault(){
        defaultUnavailable=false;defaultName=null;
        try{
            var profile=store.LoadDefault();
            if(profile!=null)defaultName=profile.Name;
        }catch(Exception){defaultUnavailable=true;}
        defaultLabel.ForeColor=defaultUnavailable?Red:Teal;
        defaultLabel.Text=I18n.T("Par défaut   •   ")+(defaultUnavailable?I18n.T("Profil indisponible"):defaultName??I18n.T("Sans profil"));
    }
    void ChangeDefault(bool clear){
        if(!clear&&!SavedProfile)return;
        try{
            store.SetDefault(clear?null:book.Draft);
            ReadDefault();Actions();
            if(defaultUnavailable){Error(I18n.T("Impossible de relire la préférence. Rechargez les profils."));return;}
            status.ForeColor=Teal;
            status.Text=clear?I18n.T("Sans association, les analyses démarreront sans profil."):I18n.T("Ce profil sera utilisé si aucune association ne s’applique.");
        }catch(Exception){
            ReadDefault();Actions();Error(I18n.T("Choix non enregistré. Rechargez les profils et vérifiez vos droits."));
        }
    }
    void LoadNames(string preferred,bool selectFirst=true){
        listing=true;
        profiles.Items.Clear();book=null;
        ReadDefault();
        if(preferred==null&&selectFirst)preferred=defaultName;
        try{
            var names=store.Names();
            profiles.Items.AddRange(names);
            int i=preferred==null?-1:profiles.Items.IndexOf(preferred);
            profiles.SelectedIndex=i>=0?i:selectFirst&&names.Length>0?0:-1;
            listing=false;Switch();
        }catch(Exception){ActivateBook(null);Error(I18n.T("Impossible de lire la liste des profils."));}
    }
    void Error(string text){status.ForeColor=Fluent.Danger;status.Text=text;}
    void Switch(){
        if(listing)return;
        var selected=profiles.SelectedItem as string;
        if(!CanDiscard()){
            listing=true;profiles.SelectedItem=book.Draft.Name;listing=false;return;
        }
        RuleBook next=null;
        if(selected!=null){
            try{next=new RuleBook(store,selected,false);}
            catch(Exception){
                listing=true;profiles.SelectedItem=book==null?null:book.Draft.Name;listing=false;
                if(book==null)ActivateBook(null);
                Error(I18n.T("Profil illisible ou inaccessible sous ce compte Windows."));Actions();return;
            }
        }
        ActivateBook(next);
    }
    void RefreshRecognition(){
        if(book==null){recognition.Items.Clear();recognition.Enabled=false;}
        else RecognitionChoice.Fill(recognition,book.Draft.Recognition,true);
    }
    void ActivateBook(RuleBook next){
        listing=true;
        if(book!=null&&book.NewProfile)profiles.Items.Remove(book.Draft.Name);
        book=next;
        RefreshRecognition();
        if(next!=null){
            if(next.NewProfile)profiles.Items.Add(next.Draft.Name);
            profiles.SelectedItem=next.Draft.Name;
        }
        filter.Clear();reveal.Checked=false;listing=false;Fill(null);
    }
    bool SavedProfile {get{return book!=null&&!book.NewProfile&&!book.Dirty;}}
    void NameProfile(ProfileAction action){
        bool creating=action==ProfileAction.Create,renaming=action==ProfileAction.Rename;
        if(creating?!CanDiscard():!SavedProfile)return;
        var source=creating?null:book.Draft;
        var names=profiles.Items.Cast<string>().ToArray();
        using(var dialog=new FluentForm(creating?WindowRole.CreationProfil:renaming?WindowRole.Renommage:WindowRole.Duplication)){
            Setup(dialog,creating?I18n.T("Nouveau profil"):renaming?I18n.T("Renommer le profil"):I18n.T("Dupliquer le profil"),new Size(610,245));
            var page=LayoutFor(540,237,42,38,39,46,50);
            var name=new TextBox{MaxLength=64,AccessibleName=I18n.T("Nom du profil"),Anchor=AnchorStyles.Left|AnchorStyles.Right};
            var hint=Caption(I18n.T("Le profil sera créé à l’enregistrement de la première règle."));
            var apply=ActionFor(creating?I18n.T("Continuer"):renaming?I18n.T("Renommer"):I18n.T("Dupliquer"),Teal,(s,e)=>dialog.DialogResult=DialogResult.OK);
            var back=ActionFor(I18n.T("Annuler"),Gray,(s,e)=>dialog.DialogResult=DialogResult.Cancel);
            Enable(apply,false,Teal);
            name.TextChanged+=(s,e)=>{
                string value=name.Text.Trim();
                bool valid=ProfileStore.Available(value,names,renaming?source.Name:null);
                bool same=renaming&&value==source.Name;
                Enable(apply,valid,Teal);hint.ForeColor=same?Gray:valid?Teal:Fluent.Danger;
                hint.Text=same?I18n.T("Saisissez un nouveau nom."):!ProfileStore.ValidName(value)?I18n.T("Commencez par une lettre ou un chiffre. Évitez les caractères spéciaux."):
                    !valid?I18n.T("Nom déjà utilisé ou réservé."):creating?I18n.T("Ajoutez vos règles puis enregistrez le profil."):
                    renaming?I18n.T("Les règles et les choix manuels par capture suivront le nouveau nom."):I18n.T("La copie contiendra toutes les règles et sera indépendante de l’original.");
            };
            page.Controls.Add(Caption(creating?I18n.T("Créer un profil OCR"):(renaming?I18n.T("Profil actuel"):I18n.T("Profil à copier"))+"   •   "+source.Name,true),0,0);
            page.Controls.Add(Caption((creating?I18n.T("Nom du profil"):renaming?I18n.T("Nouveau nom"):I18n.T("Nom de la copie"))+I18n.T("   •   Évitez les données sensibles.")),0,1);
            page.Controls.Add(name,0,2);page.Controls.Add(hint,0,3);page.Controls.Add(Line(Caption(""),back,apply),0,4);
            if(!creating)name.Text=renaming?source.Name:source.Name.Substring(0,Math.Min(56,source.Name.Length)).TrimEnd()+I18n.T(" - Copie");
            dialog.Shown+=(s,e)=>{name.Focus();name.SelectAll();};
            dialog.Controls.Add(page);dialog.AcceptButton=apply;dialog.CancelButton=back;dialog.ResumeLayout(true);
            if(dialog.ShowDialog(this)!=DialogResult.OK)return;
            string target=name.Text.Trim();
            try{
                if(creating){ActivateBook(new RuleBook(store,target,true));return;}
                if(renaming)store.Rename(source,target);else store.Duplicate(source,target);
                LoadNames(target,false);
                if(book!=null)status.Text=renaming?I18n.T("Profil renommé. Les choix par capture sont conservés."):I18n.T("Copie sélectionnée. L’original reste inchangé.");
            }catch(Exception){Error(I18n.T("Opération impossible. Rechargez les profils et vérifiez le nom et vos droits."));}
        }
    }
    void DeleteProfile(){
        if(!SavedProfile)return;
        var source=book.Draft;
        using(var dialog=new FluentForm(WindowRole.Suppression)){
            Setup(dialog,I18n.T("Supprimer le profil OCR"),new Size(625,247));
            var page=LayoutFor(565,240,42,57,38,31,53);
            var title=Caption(I18n.T("Supprimer définitivement ce profil local ?"),true);title.ForeColor=Red;
            page.Controls.Add(title,0,0);
            page.Controls.Add(Caption(source.Name,true),0,1);
            page.Controls.Add(Caption(source.Count==0?I18n.T("Ce profil est vide."):source.Count==1?I18n.T("Sa règle sera supprimée."):I18n.T("Ses ")+source.Count+I18n.T(" règles seront supprimées.")),0,2);
            page.Controls.Add(Caption(I18n.T("Ses associations seront retirées. Les captures restent inchangées.")),0,3);
            var cancel=ActionFor(I18n.T("Annuler"),Gray,(s,e)=>dialog.DialogResult=DialogResult.Cancel);
            var confirm=ActionFor(I18n.T("Supprimer le profil"),Red,(s,e)=>dialog.DialogResult=DialogResult.OK);
            page.Controls.Add(Line(Caption(""),cancel,confirm),0,4);
            dialog.Controls.Add(page);dialog.AcceptButton=cancel;dialog.CancelButton=cancel;
            dialog.Shown+=(s,e)=>cancel.Focus();dialog.ResumeLayout(true);
            if(dialog.ShowDialog(this)!=DialogResult.OK)return;
        }
        try{
            store.Delete(source);LoadNames(null,false);
            if(status.ForeColor==Teal)status.Text=I18n.T("Profil supprimé. Les captures restent inchangées.");
        }catch(Exception){
            Error(I18n.T("Suppression impossible. Rechargez les profils et vérifiez vos droits."));
        }
    }
    void Fill(ProfileRule focus){
        listing=true;
        try{
            grid.Rows.Clear();
            help.Text=exact.Checked?I18n.T("Saisissez la source complète pour retrouver sa règle, même si seule son empreinte a été conservée."):
                I18n.T("Filtrez par type ou remplacement. Pour retrouver une donnée connue, cochez « Source exacte ».");
            string query=filter.Text.Trim();
            if(book!=null){
                var rows=book.Draft.Rules;
                if(query.Length>0){
                    if(exact.Checked)rows=book.BySource(query);
                    else rows=rows.Where(r=>new[]{I18n.T(r.Kind),MergeItem.Describe(r.Value),reveal.Checked?r.Term:""}
                        .Any(t=>t.IndexOf(query,StringComparison.OrdinalIgnoreCase)>=0));
                }
                foreach(var rule in rows){
                    string term=rule.Term==""?I18n.T("Empreinte uniquement"):reveal.Checked?rule.Term:"••••••";
                    int i=grid.Rows.Add(I18n.T(rule.Kind),term,MergeItem.Describe(rule.Value),book.State(rule),
                        rule.Term==""?"—":rule.MatchCase?I18n.T("Oui"):I18n.T("Non"),rule.Term==""?"—":rule.WholeWord?I18n.T("Oui"):I18n.T("Non"));
                    grid.Rows[i].Height=grid.Font.Height+16;grid.Rows[i].Tag=rule;
                    if(rule==focus)grid.CurrentCell=grid.Rows[i].Cells[0];
                }
            }
            info.Text=book==null?(profiles.Items.Count==0?I18n.T("Créez un profil pour ajouter vos premières règles."):I18n.T("Choisissez un profil dans la liste ou créez-en un.")) :
                I18n.T("Règles affichées   ")+grid.Rows.Count+" / "+book.Draft.Count+I18n.T("     •     Recherches libres   ")+book.Draft.Terms.Count()+
                I18n.T("     •     Suppressions en attente   ")+book.Removed;
            status.ForeColor=Teal;
            status.Text=book==null?I18n.T("Aucun profil sélectionné."):book.NewProfile&&book.Draft.Count==0?I18n.T("Cliquez sur « Ajouter… » pour créer la première règle."):
                book.Dirty?I18n.T("Enregistrez ou annulez les changements pour gérer le profil."):book.Draft.Count==0?I18n.T("Profil vide. Ajoutez une règle."):I18n.T("Profil à jour.");
        }catch(System.Text.RegularExpressions.RegexMatchTimeoutException){Error(I18n.T("Simplifiez la valeur recherchée."));}
        finally{listing=false;Actions();}
    }
    void Actions(){
        Enable(associations,book==null||SavedProfile,Teal);
        Enable(setDefault,SavedProfile&&book.Draft.Name!=defaultName,Teal);
        Enable(clearDefault,defaultName!=null||defaultUnavailable,Gray);
        Enable(add,book!=null,Blue);Enable(edit,Current!=null,Blue);
        Enable(rename,SavedProfile,Blue);Enable(duplicate,SavedProfile,Blue);Enable(deleteProfile,SavedProfile,Red);
        Enable(remove,Current!=null,Red);
        Enable(undo,book!=null&&book.Dirty,Gray);
        Enable(save,book!=null&&book.Dirty&&(!book.NewProfile||book.Draft.Count>0),Teal);
    }
    void Commit(){
        if(book==null||!book.Dirty)return;
        if(book.Draft.Count==0&&MessageBox.Show(this,I18n.T("Enregistrer ce profil sans aucune règle ? Le profil restera disponible."),
            I18n.T("Retirer toutes les règles"),MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
        try{
            book.Save();Fill(Current);
            status.Text=I18n.T("Profil enregistré. Les règles seront disponibles à la prochaine détection OCR.");
        }catch(Exception){Error(I18n.T("Échec de l’enregistrement. Vérifiez vos droits et la version du profil avant de recharger."));}
    }
    void EditRule(ProfileRule previous){
        using(var dialog=new RuleDialog(book,previous)){
            if(dialog.ShowDialog(this)!=DialogResult.OK)return;
            ClearSearch();Fill(dialog.Result);
        }
    }
    internal sealed class RuleDialog : FluentForm {
        readonly RuleBook book;
        readonly ProfileRule previous;
        readonly TextBox source=new TextBox{Anchor=AnchorStyles.Left|AnchorStyles.Right,MaxLength=512,UseSystemPasswordChar=true,AccessibleName=I18n.T("Source à rechercher")};
        readonly TextBox replacement=new TextBox{Anchor=AnchorStyles.Left|AnchorStyles.Right,MaxLength=512,AccessibleName=I18n.T("Texte fictif")};
        readonly CheckBox change=Toggle(I18n.T("Changer la source")),show=Toggle(I18n.T("Afficher la saisie")),literal=Toggle(I18n.T("Forcer la recherche littérale")),wholeWord=Toggle(I18n.T("Mot entier uniquement")),matchCase=Toggle(I18n.T("Respecter la casse")),mask=Toggle(I18n.T("Masque opaque"));
        readonly Label kind=Caption(""),message=Caption("",true);
        readonly Button apply;
        public ProfileRule Result {get;private set;}
        internal RuleDialog(RuleBook draft,ProfileRule item) : base(item==null?WindowRole.AjoutRegle:WindowRole.ModificationRegle){
            book=draft;previous=item;
            bool adding=item==null;
            Setup(this,adding?I18n.T("Ajouter une règle"):I18n.T("Modifier une règle"),new Size(710,434));
            var page=LayoutFor(656,424,49,38,40,36,49,37,40,62,52);
            var title=Caption(adding?I18n.T("Ajouter une règle"):I18n.T("Modifier une règle"),true);title.Font=new Font("Segoe UI",16,FontStyle.Bold);
            page.Controls.Add(title,0,0);
            page.Controls.Add(Line(Caption(I18n.T("Source à rechercher"),true),change,show),0,1);
            page.Controls.Add(source,0,2);page.Controls.Add(Line(literal,matchCase,wholeWord),0,3);
            page.Controls.Add(Caption(I18n.T("Une recherche littérale conserve le texte saisi dans le profil chiffré. Il sera accessible aux destinataires en cas de partage.")),0,4);
            page.Controls.Add(Line(Caption(I18n.T("Texte fictif"),true),kind,mask),0,5);
            page.Controls.Add(replacement,0,6);page.Controls.Add(message,0,7);
            apply=ActionFor(adding?I18n.T("Ajouter"):I18n.T("Valider"),Teal,(s,e)=>ApplyRule());
            var back=ActionFor(I18n.T("Annuler"),Gray,(s,e)=>DialogResult=DialogResult.Cancel);
            page.Controls.Add(Line(Caption(I18n.T("Enregistrement définitif dans la fenêtre des règles")),back,apply),0,8);
            Controls.Add(page);AcceptButton=apply;CancelButton=back;
            change.Checked=adding;change.Visible=!adding;
            if(!adding){replacement.Text=item.Value;mask.Checked=item.Value.Length==0;literal.Checked=item.Term!="";matchCase.Checked=item.MatchCase;wholeWord.Checked=item.WholeWord;}
            foreach(var input in new[]{source,replacement})input.TextChanged+=(s,e)=>RefreshFields();
            bool literalBeforeCase=literal.Checked;
            change.CheckedChanged+=(s,e)=>{
                if(!change.Checked){matchCase.Checked=previous.MatchCase;wholeWord.Checked=previous.WholeWord;literal.Checked=previous.Term!="";literalBeforeCase=literal.Checked;}
                source.Text=change.Checked?previous.Term:"";RefreshFields();
                if(change.Checked)source.Focus();
            };
            show.CheckedChanged+=(s,e)=>source.UseSystemPasswordChar=!show.Checked;
            EventHandler optionsChanged=(s,e)=>{
                if(matchCase.Checked||wholeWord.Checked){if(!literal.Checked)literalBeforeCase=false;literal.Checked=true;}
                else literal.Checked=literalBeforeCase;
                RefreshFields();
            };
            matchCase.CheckedChanged+=optionsChanged;wholeWord.CheckedChanged+=optionsChanged;
            literal.CheckedChanged+=(s,e)=>{
                if(!literal.Checked){literalBeforeCase=false;matchCase.Checked=false;wholeWord.Checked=false;}
                else if(!matchCase.Checked&&!wholeWord.Checked)literalBeforeCase=true;
                RefreshFields();
            };
            mask.CheckedChanged+=(s,e)=>RefreshFields();
            Shown+=(s,e)=>{if(adding)source.Focus();else if(!mask.Checked)replacement.Focus();};
            RefreshFields();ResumeLayout(true);
        }
        void RefreshFields(){
            bool changing=change.Checked;
            source.Enabled=show.Enabled=changing;
            wholeWord.Enabled=matchCase.Enabled=changing||(previous!=null&&previous.Term.Length>0);
            literal.Enabled=changing;
            replacement.Enabled=!mask.Checked;
            bool hasSource=!changing||!String.IsNullOrWhiteSpace(source.Text);
            try{
                string type=changing&&hasSource?OcrReport.Manual(source.Text,literal.Checked,matchCase.Checked,wholeWord.Checked).Kind:null;
                kind.Text=!changing?I18n.T("Source conservée"):!hasSource?I18n.T("Saisissez la source."):
                    type==OcrReport.Exact?I18n.T("Type   •   Texte (Aa)"):
                    type==OcrReport.Custom?I18n.T("Type   •   Recherche littérale"):I18n.T("Type")+"   •   "+I18n.T(type);
                message.ForeColor=Gray;
                message.Text=mask.Checked?I18n.T("La zone sera remplacée par un rectangle opaque."):
                    I18n.T("Saisissez la valeur de substitution ou cochez « Masque opaque ».");
                Enable(apply,hasSource&&(mask.Checked||!String.IsNullOrWhiteSpace(replacement.Text)),Teal);
            }catch(System.Text.RegularExpressions.RegexMatchTimeoutException){
                kind.Text=I18n.T("Saisie trop complexe.");Enable(apply,false,Teal);
            }
        }
        void ApplyRule(){
            try{
                bool caseChanged=previous!=null&&previous.Term!=""&&(matchCase.Checked!=previous.MatchCase||wholeWord.Checked!=previous.WholeWord);
                string term=change.Checked?source.Text:caseChanged?previous.Term:null;
                Result=book.Set(previous,term,mask.Checked?"":replacement.Text,literal.Checked,matchCase.Checked,wholeWord.Checked);
                DialogResult=DialogResult.OK;
            }catch(ArgumentException ex){message.ForeColor=Fluent.Danger;message.Text=ex.Message;}
            catch(Exception){message.ForeColor=Fluent.Danger;message.Text=I18n.T("Règle non ajoutée. Vérifiez la saisie et la taille du profil.");}
        }
    }
}
