using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

sealed partial class OcrWindow {
    readonly ProfileStore profiles;
    readonly ComboBox selector=new FluentComboBox{DropDownStyle=ComboBoxStyle.DropDownList,AccessibleName="Profil OCR",
        Anchor=AnchorStyles.Left|AnchorStyles.Right,Enabled=false};
    readonly Label profileStatus=Caption("Les profils sont facultatifs et protégés par votre compte Windows.");
    Button create,update,remove,share;
    OcrProfile active;
    const string Automatic="Automatique • par capture";
    const string CustomSelection="Personnalisé • par capture";
    PageProfile[] byPage;
    string[] manual;
    internal string[] ProfileChoices {get{return manual;}}
    bool HasManual {get{return manual.Any(id=>id!="");}}
    string PerCapture {get{return HasManual?CustomSelection:Automatic;}}
    bool global;
    string selectionReason;
    bool selectionWarning;
    readonly LinkLabel details=new LinkLabel{Text="Profils par capture…",AutoSize=true,Anchor=AnchorStyles.Left,LinkColor=Blue};
    int CurrentIndex {get{return byPage!=null?selector.Items.IndexOf(PerCapture):active==null?0:selector.Items.IndexOf(active.Name);}}
    PageProfile[] AutomaticPages(){
        try{
            var defaults=profiles.SelectPages(session.Source,session.Rows.Count);
            if(session.SourceUnreadable)for(int i=0;i<defaults.Length;i++)
                defaults[i]=new PageProfile(defaults[i].Profile,defaults[i].Reason,"Source illisible");
            return defaults;
        }catch(Exception){
            return Enumerable.Repeat(new PageProfile(null,"Sans profil","Profil automatique indisponible"),session.Rows.Count).ToArray();
        }
    }
    PageProfile[] ResolvePages(){return CaptureProfiles.Resolve(profiles,AutomaticPages(),manual);}
    void ShowSelection(){
        int warnings=byPage.Count(p=>p.Warning!="");
        int count=byPage.Where(p=>p.Profile!=null).Select(p=>p.Name).Distinct().Count();
        int none=byPage.Count(p=>p.Profile==null);
        int assigned=manual.Count(id=>id!="");
        MessageForProfile(count+(count>1?" profils":" profil")+" pour "+byPage.Length+" captures"+
            (none>0?"   •   "+none+" sans profil":"")+
            (assigned>0?"   •   "+assigned+(assigned>1?" choix manuels":" choix manuel"):"")+
            (warnings>0?"   •   "+warnings+" à vérifier":HasManual?"":"   •   Corrections limitées à la session."),warnings>0||none>0);
    }
    internal void ShowDetails(){
        if(scanning||SearchPending)return;
        if(global){
            selector.SelectedItem=PerCapture;
            if(global)return;
        }
        try{
            var defaults=AutomaticPages();
            using(var dialog=new CapturePicker(session,profiles,defaults,manual)){
                if(dialog.ShowDialog(this)!=DialogResult.OK)return;
                ReadEdits();
                var next=CaptureProfiles.Resolve(profiles,defaults,dialog.Draft);
                report.FindPages(searched,next,false,searchedCase,searchedWhole);
                manual=dialog.Draft;
                active=null;byPage=next;
                LoadProfileNames();Display();ShowSelection();
            }
        }catch(Exception){
            MessageForProfile("Choix non appliqués. Vérifiez la disponibilité des profils et les recherches.",true);
        }
    }
    bool listing,edited;
    void AddProfileBar(TableLayoutPanel page){
        var bar=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=6,RowCount=1,Margin=Padding.Empty};
        bar.RowStyles.Add(new RowStyle(SizeType.Percent,100));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,100));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        for(int i=0;i<4;i++)bar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        var title=Caption("Profil OCR");title.Font=new Font("Segoe UI",10,FontStyle.Bold);
        create=ActionFor("Nouveau profil…",Blue,(s,e)=>SaveProfile(false));
        update=ActionFor("Mettre à jour",Teal,(s,e)=>SaveProfile(true));
        remove=ActionFor("Supprimer…",Gray,(s,e)=>RemoveProfile());
        share=ActionFor("Partager…",Blue,(s,e)=>{
            grid.EndEdit();
            if(ShareWindow.Open(this,profiles,active==null?null:active.Name,report)!=null){
                LoadProfileNames();
                if(byPage!=null)ShowSelection();else MessageForProfile("Profil ajouté à la liste. Sélectionnez-le pour recalculer les propositions.");
            }
        });
        create.Enabled=update.Enabled=remove.Enabled=share.Enabled=false;
        bar.Controls.Add(title,0,0);bar.Controls.Add(selector,1,0);bar.Controls.Add(create,2,0);
        bar.Controls.Add(update,3,0);bar.Controls.Add(share,4,0);bar.Controls.Add(remove,5,0);
        page.Controls.Add(bar,0,2);details.Visible=false;details.Click+=(s,e)=>ShowDetails();
        var feedback=Line(profileStatus,details);
        feedback.ColumnStyles[1].SizeType=SizeType.AutoSize;
        page.Controls.Add(feedback,0,3);
        selector.SelectedIndexChanged+=(s,e)=>{if(!listing&&!scanning)SwitchProfile();};
    }
    void MessageForProfile(string text,bool error=false){
        profileStatus.ForeColor=error?Fluent.Danger:Teal;profileStatus.Text=text;
    }
    // A session draft is committed to the editor only on acceptance of the OCR results.
    async System.Threading.Tasks.Task ApplyDefault(){
        LoadProfileNames();
        selector.Enabled=false;
        try{
            var choices=ResolvePages();
            if(HasManual||session.Source!=null&&session.Source.Mixed){
                if(!selector.Items.Contains(PerCapture))throw new InvalidOperationException();
                status.Text="Application des profils par capture…";
                await System.Threading.Tasks.Task.Run(()=>report.FindPages("",choices,true));
                byPage=choices;listing=true;selector.SelectedIndex=CurrentIndex;
                ShowSelection();return;
            }
            var choice=choices[0];
            var profile=choice.Profile;
            selectionWarning=session.SourceUnreadable||choice.Warning!="";
            selectionReason=(choice.Warning==""?"":choice.Warning+"   •   ")+choice.Reason;
            if(session.SourceUnreadable)selectionReason="Source illisible   •   "+(profile==null?"Sans profil":"Profil par défaut");
            if(profile==null){
                if(selectionWarning||session.Source!=null)MessageForProfile(selectionReason+". Vérifiez le profil avant de valider.",true);
                return;
            }
            int index=selector.Items.IndexOf(profile.Name);
            if(index<1)throw new InvalidOperationException();
            status.Text="Application des règles du profil OCR…";
            await System.Threading.Tasks.Task.Run(()=>report.Find("",profile,true));
            active=profile;
            listing=true;selector.SelectedIndex=index;
        }catch(Exception){
            MessageForProfile("Profil automatique indisponible. Analyse sans profil. Vérifiez « Profils et règles OCR… ».",true);
        }finally{
            listing=false;selector.Enabled=selector.Items.Count>0;
        }
    }
    void ShowMatches(bool automatic){
        int matches=grid.Rows.Cast<DataGridViewRow>().Count(r=>Convert.ToString(r.Cells[6].Value)=="Reprise");
        MessageForProfile((automatic?selectionReason+"   •   ":"")+matches+(matches>1?" règles reprises":" règle reprise")+
            " sur "+active.Count+(automatic?". Vérifiez le profil sélectionné.":". Pour conserver vos modifications, cliquez sur « Mettre à jour »."),automatic&&selectionWarning);
    }
    void LoadProfileNames(){
        listing=true;
        try{
            selector.Items.Clear();selector.Items.Add("Sans profil");
            selector.Items.AddRange(profiles.Names());
            selector.Items.Add(PerCapture);
            selector.SelectedIndex=CurrentIndex;
            selector.Enabled=true;
        }catch(Exception){
            selector.Enabled=false;MessageForProfile("Dossier des profils inaccessible. L’analyse peut continuer sans profil.",true);
        }finally{listing=false;}
    }
    void ProfileActions(bool pending){
        details.Visible=!scanning;details.Enabled=!pending;
        details.Text=global?"Revenir aux profils par capture…":"Profils par capture…";
        share.Enabled=!scanning;
        create.Enabled=byPage==null&&!scanning&&!pending&&report.Groups.Count>0;
        update.Enabled=create.Enabled&&active!=null;
        remove.Enabled=!scanning&&active!=null;
        var off=Fluent.Active;
        create.BackColor=create.Enabled?Blue:off;update.BackColor=update.Enabled?Teal:off;
        remove.BackColor=remove.Enabled?Gray:off;
    }
    void MarkRule(DataGridViewRow row){
        var group=(OcrGroup)row.Tag;
        if(group.Choices!=null){
            row.Cells[6].Value=group.PendingChoice?"Choisir…":"Revoir…";
            return;
        }
        string original;
        bool enabled=Convert.ToBoolean(row.Cells[0].Value);
        var profile=byPage==null?active:group.Profile;
        row.Cells[6].Value=profile==null?"—":!profile.TryMatch(group,out original)?(enabled?"Nouvelle":"Ignorée"):
            !enabled?(byPage==null?"À retirer":"Ignorée"):original==Convert.ToString(row.Cells[3].Value).Trim()?"Reprise":
            group.Conflict&&String.IsNullOrWhiteSpace(Convert.ToString(row.Cells[3].Value))?"Conflit":"Modifiée";
    }
    void ResolveLater(DataGridViewRow row){
        var group=(OcrGroup)row.Tag;
        if(group.Choices==null)return;
        var menu=new ContextMenuStrip();
        foreach(var value in group.Choices.Concat(new[]{""}).Distinct(StringComparer.Ordinal)){
            string choice=value;
            menu.Items.Add(MergeItem.Describe(choice).Replace("&","&&"),null,(s,e)=>SelectLater(row,choice));
        }
        menu.Closed+=(s,e)=>menu.Dispose();
        var pos=grid.GetCellDisplayRectangle(6,row.Index,true);
        menu.Show(grid,pos.Left,pos.Bottom);
    }
    internal void SelectLater(DataGridViewRow row,string choice){
        var group=(OcrGroup)row.Tag;
        group.PendingChoice=false;group.Substitute=choice;
        row.Cells[3].Value=choice;row.Cells[3].ReadOnly=false;
        MarkRule(row);edited=true;UpdateActions();
    }
    bool MissingChoices(){
        if(!report.Groups.Any(g=>g.Enabled&&g.PendingChoice))return false;
        note.Text="Cliquez sur « Choisir… » pour résoudre chaque conflit entre anciennes règles.";
        return true;
    }
    void SwitchProfile(){
        if(selector.SelectedIndex<0)return;
        int previous=CurrentIndex;
        if(selector.SelectedIndex==previous)return;
        try{
            grid.EndEdit();
            if(edited&&MessageBox.Show(this,"Changer de profil recalcule les propositions et abandonne les corrections du tableau non enregistrées. Continuer ?",
                "Changer de profil",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
            var choices=selector.SelectedItem.ToString()==PerCapture?ResolvePages():null;
            var next=choices!=null||selector.SelectedIndex==0?null:profiles.Load(selector.SelectedItem.ToString());
            if(choices!=null)report.FindPages(terms.Text,choices,true,matchCase.Checked,wholeWord.Checked);
            else report.Find(terms.Text,next,true,matchCase.Checked,wholeWord.Checked);
            global=choices==null;active=next;byPage=choices;searched=terms.Text;searchedCase=matchCase.Checked;searchedWhole=wholeWord.Checked;edited=false;
            Display();
            if(byPage!=null)ShowSelection();
            else if(HasManual)MessageForProfile("Choix global pour cette analyse. Le tri conserve vos choix individuels.");
            else if(active==null)MessageForProfile("Sans profil. Les règles ne seront pas enregistrées automatiquement.");
            else ShowMatches(false);
        }catch(Exception){
            MessageForProfile("Chargement impossible. Vérifiez le compte Windows et le fichier du profil. Les propositions précédentes sont conservées.",true);
        }finally{
            listing=true;selector.SelectedIndex=CurrentIndex;listing=false;
        }
    }
    string NewName(int count){
        using(var dialog=new FluentForm(WindowRole.CreationDepuisOcr)){
            dialog.SuspendLayout();
            dialog.Text="ClickBadge   •   Nouveau profil OCR";dialog.Font=new Font("Segoe UI",10);
            dialog.AutoScaleDimensions=new SizeF(96,96);dialog.AutoScaleMode=AutoScaleMode.Dpi;
            dialog.ClientSize=new Size(615,262);dialog.StartPosition=FormStartPosition.CenterParent;
            dialog.ShowInTaskbar=false;dialog.BackColor=BackColor;dialog.ForeColor=Ink;
            dialog.AutoScroll=true;dialog.MinimizeBox=false;
            var box=new TextBox{AccessibleName="Nom du profil",MaxLength=64,Anchor=AnchorStyles.Left|AnchorStyles.Right};
            var save=ActionFor("Enregistrer",Teal,(s,e)=>dialog.DialogResult=DialogResult.OK);
            var back=ActionFor("Annuler",Gray,(s,e)=>dialog.DialogResult=DialogResult.Cancel);
            var page=new TableLayoutPanel{Dock=DockStyle.Fill,MinimumSize=new Size(575,258),Padding=new Padding(16,8,16,10),RowCount=5,ColumnCount=1};
            page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
            foreach(int height in new[]{38,39,35,0,50})page.RowStyles.Add(height==0?new RowStyle(SizeType.Percent,100):new RowStyle(SizeType.Absolute,height));
            var title=Caption("Nom du profil   •   Évitez les données sensibles.");
            title.Font=new Font("Segoe UI",10,FontStyle.Bold);
            var hint=Caption("Lettres, chiffres, espaces, tirets et traits de soulignement.");
            page.Controls.Add(title,0,0);page.Controls.Add(box,0,1);page.Controls.Add(hint,0,2);
            page.Controls.Add(Caption(count+(count>1?" lignes cochées":" ligne cochée")+" à enregistrer, recherches libres comprises. Windows protège les règles pour votre compte. Le nom du profil reste visible."),0,3);
            page.Controls.Add(Line(Caption(""),back,save),0,4);dialog.Controls.Add(page);
            save.Enabled=false;
            box.TextChanged+=(s,e)=>{
                string name=box.Text.Trim();
                bool taken=selector.Items.OfType<string>().Any(item=>String.Equals(name,item,StringComparison.OrdinalIgnoreCase));
                save.Enabled=!taken&&ProfileStore.ValidName(name);
                hint.ForeColor=save.Enabled?Teal:Fluent.Danger;
                hint.Text=taken?"Nom déjà utilisé. Choisissez un autre nom.":save.Enabled?"Nom disponible.":"Commencez par une lettre ou un chiffre. Évitez les caractères spéciaux.";
            };
            dialog.AcceptButton=save;dialog.CancelButton=back;dialog.Shown+=(s,e)=>box.Focus();
            dialog.ResumeLayout(true);
            return dialog.ShowDialog(this)==DialogResult.OK?box.Text.Trim():null;
        }
    }
    void SaveProfile(bool merge){
        if(byPage!=null||SearchPending)return;
        ReadEdits();
        if(MissingChoices())return;
        if(report.ReusesOriginal()){MessageForProfile("Corrigez le texte fictif qui reprend une valeur sensible avant d’enregistrer.",true);return;}
        int count=report.Groups.Count(g=>g.Enabled);
        if(count==0){MessageForProfile("Cochez au moins une ligne pour enregistrer un profil.",true);return;}
        string name;
        if(merge){
            if(active==null)return;
            name=active.Name;
            if(MessageBox.Show(this,"Mettre à jour « "+name+" » ?\n\nLes lignes cochées seront enregistrées. Les règles des lignes décochées seront retirées. Les règles absentes de cette session seront conservées.",
                "Mettre à jour le profil OCR",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
        }else{
            name=NewName(count);if(name==null)return;
        }
        try{
            active=profiles.Save(name,merge?active:null,report.Groups);
            global=true;edited=false;LoadProfileNames();Display();
            MessageForProfile("Profil enregistré pour votre compte Windows   •   "+active.Count+(active.Count>1?" règles.":" règle.")+" Les captures restent inchangées.");
        }catch(Exception){
            MessageForProfile("Enregistrement impossible. Vérifiez le compte Windows, le nom et les droits du dossier, ou rechargez le profil.",true);
        }
    }
    void RemoveProfile(){
        if(active==null)return;
        if(MessageBox.Show(this,"Supprimer définitivement le profil « "+active.Name+" », ses associations et ses "+active.Count+" règle(s) ? Les propositions seront recalculées sans profil. Les PNG déjà enregistrés resteront inchangés.",
            "Supprimer le profil OCR",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
        try{
            profiles.Delete(active);
            active=null;global=true;edited=false;
            LoadProfileNames();report.Find(searched,null,true,searchedCase,searchedWhole);Display();
            MessageForProfile("Profil supprimé. Les propositions ont été recalculées sans profil.");
        }catch(Exception){MessageForProfile("Suppression impossible. Vérifiez que le profil est disponible et à jour.",true);}
    }
}
