using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

sealed partial class OcrWindow {
    readonly ProfileStore profiles;
    readonly ComboBox selector=new FluentComboBox{DropDownStyle=ComboBoxStyle.DropDownList,AccessibleName=I18n.T("Profil OCR"),
        Anchor=AnchorStyles.Left|AnchorStyles.Right,Enabled=false};
    readonly Label profileStatus=Caption(I18n.T("Les profils sont facultatifs et protégés par votre compte Windows."));
    Button create,update,remove,share;
    OcrProfile active;
    static string Automatic { get { return I18n.T("Automatique • par capture"); } }
    static string CustomSelection { get { return I18n.T("Personnalisé • par capture"); } }
    PageProfile[] byPage;
    string[] manual;
    internal string[] ProfileChoices {get{return manual;}}
    bool HasManual {get{return manual.Any(id=>id!="");}}
    string PerCapture {get{return HasManual?CustomSelection:Automatic;}}
    bool global;
    string selectionReason;
    bool selectionWarning;
    readonly LinkLabel details=new LinkLabel{Text=I18n.T("Profils par capture…"),AutoSize=true,Anchor=AnchorStyles.Left,LinkColor=Blue};
    int CurrentIndex {get{return byPage!=null?selector.Items.IndexOf(PerCapture):active==null?0:selector.Items.IndexOf(active.Name);}}
    PageProfile[] AutomaticPages(){
        try{
            var defaults=profiles.SelectPages(session.Source,session.Rows.Count);
            if(session.SourceUnreadable)for(int i=0;i<defaults.Length;i++)
                defaults[i]=new PageProfile(defaults[i].Profile,defaults[i].Reason,I18n.T("Source illisible"));
            return defaults;
        }catch(Exception){
            return Enumerable.Repeat(new PageProfile(null,I18n.T("Sans profil"),I18n.T("Profil automatique indisponible")),session.Rows.Count).ToArray();
        }
    }
    PageProfile[] ResolvePages(){return CaptureProfiles.Resolve(profiles,AutomaticPages(),manual);}
    void ShowSelection(){
        int warnings=byPage.Count(p=>p.Warning!="");
        int count=byPage.Where(p=>p.Profile!=null).Select(p=>p.Name).Distinct().Count();
        int none=byPage.Count(p=>p.Profile==null);
        int assigned=manual.Count(id=>id!="");
        MessageForProfile(count+(count>1?I18n.T(" profils"):I18n.T(" profil"))+I18n.T(" pour ")+byPage.Length+I18n.T(" captures")+
            (none>0?"   •   "+none+I18n.T(" sans profil"):"")+
            (assigned>0?"   •   "+assigned+(assigned>1?I18n.T(" choix manuels"):I18n.T(" choix manuel")):"")+
            (warnings>0?"   •   "+warnings+I18n.T(" à vérifier"):HasManual?"":I18n.T("   •   Corrections limitées à la session.")),warnings>0||none>0);
    }
    async Task Recalculate(OcrProfile profile,PageProfile[] choices,bool reset){
        var pages=choices??Enumerable.Repeat(new PageProfile(profile,""),session.Rows.Count).ToArray();
        string before=status.Text;
        try{
            Reading(true);
            var candidate=await RecognizeProfiles(pages);
            cancellation.Token.ThrowIfCancellationRequested();
            candidate.FindPages(terms.Text,pages,reset,matchCase.Checked,wholeWord.Checked);
            report=candidate;
        }finally{
            status.Text=before;Reading(false);
            if(cancellation.IsCancellationRequested)BeginInvoke(new Action(Close));
        }
    }
    internal async void ShowDetails(){
        if(scanning||SearchPending)return;
        if(global){
            await SwitchProfile(selector.Items.IndexOf(PerCapture));
            if(global||cancellation.IsCancellationRequested)return;
        }
        try{
            var defaults=AutomaticPages();
            using(var dialog=new CapturePicker(session,profiles,defaults,manual)){
                if(dialog.ShowDialog(this)!=DialogResult.OK)return;
                ReadEdits();
                var next=CaptureProfiles.Resolve(profiles,defaults,dialog.Draft);
                await Recalculate(null,next,false);
                manual=dialog.Draft;
                active=null;byPage=next;
                LoadProfileNames();Display();ShowSelection();
            }
        }catch(Exception){
            MessageForProfile(I18n.T("Choix non appliqués. Vérifiez la disponibilité des profils et les recherches."),true);
        }
    }
    bool listing,edited;
    void AddProfileBar(TableLayoutPanel page){
        var bar=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=6,RowCount=1,Margin=Padding.Empty};
        bar.RowStyles.Add(new RowStyle(SizeType.Percent,100));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,100));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        for(int i=0;i<4;i++)bar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        var title=Caption(I18n.T("Profil OCR"));title.Font=new Font("Segoe UI",10,FontStyle.Bold);
        create=ActionFor(I18n.T("Nouveau profil…"),Blue,(s,e)=>SaveProfile(false));
        update=ActionFor(I18n.T("Mettre à jour"),Teal,(s,e)=>SaveProfile(true));
        remove=ActionFor(I18n.T("Supprimer…"),Gray,(s,e)=>RemoveProfile());
        share=ActionFor(I18n.T("Partager…"),Blue,(s,e)=>{
            grid.EndEdit();
            if(ShareWindow.Open(this,profiles,active==null?null:active.Name,report)!=null){
                LoadProfileNames();
                if(byPage!=null)ShowSelection();else MessageForProfile(I18n.T("Profil ajouté à la liste. Sélectionnez-le pour recalculer les propositions."));
            }
        });
        create.Enabled=update.Enabled=remove.Enabled=share.Enabled=false;
        bar.Controls.Add(title,0,0);bar.Controls.Add(selector,1,0);bar.Controls.Add(create,2,0);
        bar.Controls.Add(update,3,0);bar.Controls.Add(share,4,0);bar.Controls.Add(remove,5,0);
        page.Controls.Add(bar,0,2);details.Visible=false;details.Click+=(s,e)=>ShowDetails();
        var feedback=Line(profileStatus,details);
        feedback.ColumnStyles[1].SizeType=SizeType.AutoSize;
        page.Controls.Add(feedback,0,3);
        selector.SelectedIndexChanged+=async(s,e)=>{if(!listing&&!scanning)await SwitchProfile(selector.SelectedIndex);};
    }
    void MessageForProfile(string text,bool error=false){
        profileStatus.ForeColor=error?Fluent.Danger:Teal;profileStatus.Text=text;
    }
    // A session draft is committed to the editor only on acceptance of the OCR results.
    async Task ApplyDefault(PageProfile[] choices){
        LoadProfileNames();
        selector.Enabled=false;
        bool failed=false;
        try{
            if(HasManual||session.Source!=null&&session.Source.Mixed){
                if(!selector.Items.Contains(PerCapture))throw new InvalidOperationException();
                status.Text=I18n.T("Application des profils par capture…");
                await System.Threading.Tasks.Task.Run(()=>report.FindPages("",choices,true));
                byPage=choices;listing=true;selector.SelectedIndex=CurrentIndex;
                ShowSelection();return;
            }
            var choice=choices[0];
            var profile=choice.Profile;
            selectionWarning=session.SourceUnreadable||choice.Warning!="";
            selectionReason=(choice.Warning==""?"":choice.Warning+"   •   ")+choice.Reason;
            if(session.SourceUnreadable)selectionReason=I18n.T("Source illisible   •   ")+(profile==null?I18n.T("Sans profil"):I18n.T("Profil par défaut"));
            if(profile==null){
                await Task.Run(()=>report.Find(""));
                if(selectionWarning||session.Source!=null)MessageForProfile(selectionReason+I18n.T(". Vérifiez le profil avant de valider."),true);
                return;
            }
            int index=selector.Items.IndexOf(profile.Name);
            if(index<1)throw new InvalidOperationException();
            status.Text=I18n.T("Application des règles du profil OCR…");
            await System.Threading.Tasks.Task.Run(()=>report.Find("",profile,true));
            active=profile;
            listing=true;selector.SelectedIndex=index;
        }catch(Exception){failed=true;}
        finally{listing=false;selector.Enabled=selector.Items.Count>0;}
        if(failed){
            selector.Enabled=false;
            var plain=Enumerable.Repeat(new PageProfile(null,""),session.Rows.Count).ToArray();
            report=await RecognizeProfiles(plain);
            report.Find("");
            selector.Enabled=selector.Items.Count>0;
            MessageForProfile(I18n.T("Profil automatique indisponible. Analyse sans profil. Vérifiez « Profils et règles OCR… »."),true);
        }
    }
    void ShowMatches(bool automatic){
        int matches=grid.Rows.Cast<DataGridViewRow>().Count(r=>Convert.ToString(r.Cells[6].Value)==I18n.T("Reprise"));
        MessageForProfile((automatic?selectionReason+"   •   ":"")+matches+(matches>1?I18n.T(" règles reprises"):I18n.T(" règle reprise"))+
            I18n.T(" sur ")+active.Count+(automatic?I18n.T(". Vérifiez le profil sélectionné."):I18n.T(". Pour conserver vos modifications, cliquez sur « Mettre à jour ».")),automatic&&selectionWarning);
    }
    void LoadProfileNames(){
        listing=true;
        try{
            selector.Items.Clear();selector.Items.Add(I18n.T("Sans profil"));
            selector.Items.AddRange(profiles.Names());
            selector.Items.Add(PerCapture);
            selector.SelectedIndex=CurrentIndex;
            selector.Enabled=true;
        }catch(Exception){
            selector.Enabled=false;MessageForProfile(I18n.T("Dossier des profils inaccessible. L’analyse peut continuer sans profil."),true);
        }finally{listing=false;}
    }
    void ProfileActions(bool pending){
        details.Visible=!scanning;details.Enabled=!pending;
        details.Text=global?I18n.T("Revenir aux profils par capture…"):I18n.T("Profils par capture…");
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
            row.Cells[6].Value=group.PendingChoice?I18n.T("Choisir…"):I18n.T("Revoir…");
            return;
        }
        string original;
        bool enabled=Convert.ToBoolean(row.Cells[0].Value);
        var profile=byPage==null?active:group.Profile;
        row.Cells[6].Value=profile==null?"—":!profile.TryMatch(group,out original)?(enabled?I18n.T("Nouvelle"):I18n.T("Ignorée")):
            !enabled?(byPage==null?I18n.T("À retirer"):I18n.T("Ignorée")):original==Convert.ToString(row.Cells[3].Value).Trim()?I18n.T("Reprise"):
            group.Conflict&&String.IsNullOrWhiteSpace(Convert.ToString(row.Cells[3].Value))?I18n.T("Conflit"):I18n.T("Modifiée");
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
        note.Text=I18n.T("Cliquez sur « Choisir… » pour résoudre chaque conflit entre anciennes règles.");
        return true;
    }
    async Task SwitchProfile(int index){
        if(scanning||index<0||index==CurrentIndex)return;
        try{
            grid.EndEdit();
            if(edited&&MessageBox.Show(this,I18n.T("Changer de profil recalcule les propositions et abandonne les corrections du tableau non enregistrées. Continuer ?"),
                I18n.T("Changer de profil"),MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
            string name=selector.Items[index].ToString();
            var choices=name==PerCapture?ResolvePages():null;
            var next=choices!=null||index==0?null:profiles.Load(name);
            await Recalculate(next,choices,true);
            global=choices==null;active=next;byPage=choices;searched=terms.Text;searchedCase=matchCase.Checked;searchedWhole=wholeWord.Checked;edited=false;
            Display();
            if(byPage!=null)ShowSelection();
            else if(HasManual)MessageForProfile(I18n.T("Choix global pour cette analyse. Le tri conserve vos choix individuels."));
            else if(active==null)MessageForProfile(I18n.T("Sans profil. Les règles ne seront pas enregistrées automatiquement."));
            else ShowMatches(false);
        }catch(Exception){
            MessageForProfile(I18n.T("Chargement impossible. Vérifiez le compte Windows et le fichier du profil. Les propositions précédentes sont conservées."),true);
        }finally{
            listing=true;selector.SelectedIndex=CurrentIndex;listing=false;
        }
    }
    string NewName(int count){
        using(var dialog=new FluentForm(WindowRole.CreationDepuisOcr)){
            dialog.SuspendLayout();
            dialog.Text=I18n.T("ClickBadge   •   Nouveau profil OCR");dialog.Font=new Font("Segoe UI",10);
            dialog.AutoScaleDimensions=new SizeF(96,96);dialog.AutoScaleMode=AutoScaleMode.Dpi;
            dialog.ClientSize=new Size(615,262);dialog.StartPosition=FormStartPosition.CenterParent;
            dialog.ShowInTaskbar=false;dialog.BackColor=BackColor;dialog.ForeColor=Ink;
            dialog.AutoScroll=true;dialog.MinimizeBox=false;
            var box=new TextBox{AccessibleName=I18n.T("Nom du profil"),MaxLength=64,Anchor=AnchorStyles.Left|AnchorStyles.Right};
            var save=ActionFor(I18n.T("Enregistrer"),Teal,(s,e)=>dialog.DialogResult=DialogResult.OK);
            var back=ActionFor(I18n.T("Annuler"),Gray,(s,e)=>dialog.DialogResult=DialogResult.Cancel);
            var page=new TableLayoutPanel{Dock=DockStyle.Fill,MinimumSize=new Size(575,258),Padding=new Padding(16,8,16,10),RowCount=5,ColumnCount=1};
            page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
            foreach(int height in new[]{38,39,35,0,50})page.RowStyles.Add(height==0?new RowStyle(SizeType.Percent,100):new RowStyle(SizeType.Absolute,height));
            var title=Caption(I18n.T("Nom du profil   •   Évitez les données sensibles."));
            title.Font=new Font("Segoe UI",10,FontStyle.Bold);
            var hint=Caption(I18n.T("Lettres, chiffres, espaces, tirets et traits de soulignement."));
            page.Controls.Add(title,0,0);page.Controls.Add(box,0,1);page.Controls.Add(hint,0,2);
            page.Controls.Add(Caption(count+(count>1?I18n.T(" lignes cochées"):I18n.T(" ligne cochée"))+I18n.T(" à enregistrer, recherches libres comprises. Windows protège les règles pour votre compte. Le nom du profil reste visible.")),0,3);
            page.Controls.Add(Line(Caption(""),back,save),0,4);dialog.Controls.Add(page);
            save.Enabled=false;
            box.TextChanged+=(s,e)=>{
                string name=box.Text.Trim();
                bool taken=selector.Items.OfType<string>().Any(item=>String.Equals(name,item,StringComparison.OrdinalIgnoreCase));
                save.Enabled=!taken&&ProfileStore.ValidName(name);
                hint.ForeColor=save.Enabled?Teal:Fluent.Danger;
                hint.Text=taken?I18n.T("Nom déjà utilisé. Choisissez un autre nom."):save.Enabled?I18n.T("Nom disponible."):I18n.T("Commencez par une lettre ou un chiffre. Évitez les caractères spéciaux.");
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
        if(report.ReusesOriginal()){MessageForProfile(I18n.T("Corrigez le texte fictif qui reprend une valeur sensible avant d’enregistrer."),true);return;}
        int count=report.Groups.Count(g=>g.Enabled);
        if(count==0){MessageForProfile(I18n.T("Cochez au moins une ligne pour enregistrer un profil."),true);return;}
        string name;
        if(merge){
            if(active==null)return;
            name=active.Name;
            if(MessageBox.Show(this,I18n.T("Mettre à jour « ")+name+I18n.T(" » ?\n\nLes lignes cochées seront enregistrées. Les règles des lignes décochées seront retirées. Les règles absentes de cette session seront conservées."),
                I18n.T("Mettre à jour le profil OCR"),MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
        }else{
            name=NewName(count);if(name==null)return;
        }
        try{
            active=profiles.Save(name,merge?active:null,report.Groups,active==null?"":active.Recognition);
            global=true;edited=false;LoadProfileNames();Display();
            MessageForProfile(I18n.T("Profil enregistré pour votre compte Windows   •   ")+active.Count+(active.Count>1?I18n.T(" règles."):I18n.T(" règle."))+I18n.T(" Les captures restent inchangées."));
        }catch(Exception){
            MessageForProfile(I18n.T("Enregistrement impossible. Vérifiez le compte Windows, le nom et les droits du dossier, ou rechargez le profil."),true);
        }
    }
    async void RemoveProfile(){
        if(active==null)return;
        if(MessageBox.Show(this,I18n.T("Supprimer définitivement le profil « ")+active.Name+I18n.T(" », ses associations et ses ")+active.Count+I18n.T(" règle(s) ? Les propositions seront recalculées sans profil. Les PNG déjà enregistrés resteront inchangés."),
            I18n.T("Supprimer le profil OCR"),MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
        try{
            var plain=Enumerable.Repeat(new PageProfile(null,""),session.Rows.Count).ToArray();
            OcrReport candidate;
            try{
                Reading(true);
                candidate=await RecognizeProfiles(plain);
                cancellation.Token.ThrowIfCancellationRequested();
            }finally{Reading(false);if(cancellation.IsCancellationRequested)BeginInvoke(new Action(Close));}
            profiles.Delete(active);
            report=candidate;
            active=null;global=true;edited=false;
            LoadProfileNames();report.Find(searched,null,true,searchedCase,searchedWhole);Display();
            MessageForProfile(I18n.T("Profil supprimé. Les propositions ont été recalculées sans profil."));
        }catch(Exception){MessageForProfile(I18n.T("Suppression impossible. Vérifiez que le profil est disponible et à jour."),true);}
    }
}
