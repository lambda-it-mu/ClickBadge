using System;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

sealed partial class OcrWindow : FluentForm {
    static Color Ink {get{return Fluent.Ink;}}
    static Color Blue {get{return Fluent.Accent;}}
    static Color Teal {get{return Fluent.Success;}}
    static Color Gray {get{return Fluent.Subtle;}}
    readonly CaptureSession session;
    readonly MaskPlan[] prior;
    OcrReport report;
    readonly CancellationTokenSource cancellation=new CancellationTokenSource();
    readonly DataGridView grid=new DataGridView();
    readonly TextBox terms=new TextBox{Anchor=AnchorStyles.Left|AnchorStyles.Right,MaxLength=512,AccessibleName=I18n.T("Textes complémentaires séparés par un point-virgule"),Enabled=false};
    readonly CheckBox matchCase=new CheckBox{AutoSize=true,Anchor=AnchorStyles.Left,Text=I18n.T("Respecter la casse"),Enabled=false};
    readonly CheckBox reveal=new CheckBox{AutoSize=true,Anchor=AnchorStyles.Left,Text=I18n.T("Afficher les valeurs lues"),Enabled=false};
    readonly Button accept,cancel,search;
    readonly Label status=Caption(I18n.T("Préparation du moteur OCR local…"));
    readonly Label note=Caption("");
    bool scanning=true;
    string searched="";
    readonly CheckBox wholeWord=new CheckBox{AutoSize=true,Anchor=AnchorStyles.Left,Text=I18n.T("Mot entier uniquement"),Enabled=false};
    bool searchedCase,searchedWhole;
    bool SearchPending {get{return terms.Text!=searched||(!String.IsNullOrWhiteSpace(terms.Text)&&(matchCase.Checked!=searchedCase||wholeWord.Checked!=searchedWhole));}}
    public MaskPlan[] Result {get;private set;}
    static Label Caption(string text){
        return new Label{Text=text,UseMnemonic=false,AutoEllipsis=true,Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleLeft,Margin=new Padding(5,0,5,0)};
    }
    static Button ActionFor(string text,Color color,EventHandler click){
        var b=new FluentButton{Text=text,BackColor=color,ForeColor=Color.White,Font=new Font("Segoe UI Semibold",9.5f),
            Anchor=AnchorStyles.Left,AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,Padding=new Padding(9,5,9,5),FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand};
        b.FlatAppearance.BorderSize=0;b.Click+=click;return b;
    }
    static TableLayoutPanel Line(params Control[] controls){
        var line=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=controls.Length,RowCount=1,Margin=Padding.Empty};
        line.RowStyles.Add(new RowStyle(SizeType.Percent,100));
        for(int i=0;i<controls.Length;i++){
            line.ColumnStyles.Add(controls[i] is Label||controls[i] is TextBox?new ColumnStyle(SizeType.Percent,100):new ColumnStyle(SizeType.AutoSize));
            line.Controls.Add(controls[i],i,0);
        }
        return line;
    }
    public OcrWindow(CaptureSession source,MaskPlan[] existing,ProfileStore store) : base(WindowRole.Detection){
        profiles=store;manual=(string[])source.Choices.Clone();
        session=source;prior=existing;report=new OcrReport(source.Rows.Count);
        SuspendLayout();Text=I18n.T("ClickBadge   •   Détection OCR");
        Font=new Font("Segoe UI",10f);
        AutoScaleDimensions=new SizeF(96,96);AutoScaleMode=AutoScaleMode.Dpi;
        ClientSize=new Size(1040,694);StartPosition=FormStartPosition.CenterParent;
        ForeColor=Ink;BackColor=Fluent.Canvas;AutoScroll=true;
        var page=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=11,Padding=new Padding(15,9,15,12),MinimumSize=new Size(920,563)};
        page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        foreach(int h in new[]{47,32,47,30,31,45,34,0,32,30,51})
            page.RowStyles.Add(h==0?new RowStyle(SizeType.Percent,100):new RowStyle(SizeType.Absolute,h));
        var title=Caption(I18n.T("Détecter et remplacer dans la session"));title.Font=new Font("Segoe UI",16,FontStyle.Bold);
        page.Controls.Add(Line(title,reveal),0,0);
        status.Font=new Font("Segoe UI",10,FontStyle.Bold);status.ForeColor=Teal;page.Controls.Add(status,0,1);
        AddProfileBar(page);
        page.Controls.Add(Caption(I18n.T("Recherche complémentaire   •   Ajoutez des noms ou des références séparés par un point-virgule.")),0,4);
        search=ActionFor(I18n.T("Rechercher"),Blue,(s,e)=>FindTerms());search.Enabled=false;
        terms.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;FindTerms();}};
        terms.TextChanged+=(s,e)=>UpdateActions();
        wholeWord.CheckedChanged+=(s,e)=>UpdateActions();
        matchCase.CheckedChanged+=(s,e)=>UpdateActions();
        page.Controls.Add(Line(terms,matchCase,wholeWord,search),0,5);
        page.Controls.Add(Caption(I18n.T("Modifiez le texte fictif pour les captures de la ligne. Videz la cellule pour masquer ou décochez pour ignorer.")),0,6);
        grid.Dock=DockStyle.Fill;grid.BackgroundColor=Color.White;grid.BorderStyle=BorderStyle.None;
        grid.AllowUserToAddRows=grid.AllowUserToDeleteRows=grid.AllowUserToResizeRows=grid.RowHeadersVisible=false;
        grid.MultiSelect=false;grid.EnableHeadersVisualStyles=false;
        grid.ClipboardCopyMode=DataGridViewClipboardCopyMode.Disable;
        grid.ColumnHeadersDefaultCellStyle.BackColor=Ink;grid.ColumnHeadersDefaultCellStyle.ForeColor=Color.White;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor=Ink;grid.ColumnHeadersDefaultCellStyle.Padding=new Padding(3,6,3,6);
        grid.ColumnHeadersHeightSizeMode=DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        grid.DefaultCellStyle.Padding=new Padding(4,0,4,0);
        grid.DefaultCellStyle.SelectionBackColor=Fluent.Selected;grid.DefaultCellStyle.SelectionForeColor=Ink;
        grid.GridColor=Fluent.Border;grid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
        grid.EditMode=DataGridViewEditMode.EditOnEnter;
        grid.Columns.Add(new DataGridViewCheckBoxColumn{HeaderText=I18n.T("Traiter"),FillWeight=9});
        string[] labels={I18n.T("Type"),I18n.T("Valeur lue"),I18n.T("Texte fictif"),I18n.T("Nombre"),I18n.T("Captures"),I18n.T("Profil")};
        float[] sizes={17,25,30,10,12,12};
        for(int i=0;i<labels.Length;i++)grid.Columns.Add(new DataGridViewTextBoxColumn{
            HeaderText=labels[i],FillWeight=sizes[i],ReadOnly=i!=2,MaxInputLength=512,SortMode=DataGridViewColumnSortMode.NotSortable});
        grid.Columns.Add(new DataGridViewTextBoxColumn{HeaderText=I18n.T("Profil OCR"),FillWeight=21,ReadOnly=true,Visible=false,
            SortMode=DataGridViewColumnSortMode.NotSortable});
        grid.Columns[7].DisplayIndex=1;
        grid.Columns[3].DefaultCellStyle.BackColor=Fluent.Positive;
        grid.Columns[3].DefaultCellStyle.ForeColor=Teal;
        grid.Columns[4].DefaultCellStyle.Alignment=DataGridViewContentAlignment.MiddleCenter;
        grid.CellValueChanged+=(s,e)=>{
            if(e.RowIndex<0||e.RowIndex>=grid.Rows.Count||(e.ColumnIndex!=0&&e.ColumnIndex!=3))return;
            var row=grid.Rows[e.RowIndex];
            if(row.Tag==null)return;
            edited=true;MarkRule(row);
        };
        grid.CellContentClick+=(s,e)=>{if(e.ColumnIndex==6&&e.RowIndex>=0)ResolveLater(grid.Rows[e.RowIndex]);};
        page.Controls.Add(grid,0,7);
        reveal.CheckedChanged+=(s,e)=>ShowOriginals();
        note.ForeColor=Gray;page.Controls.Add(note,0,8);
        page.Controls.Add(Caption(I18n.T("Vérifiez chaque aperçu ensuite. L’OCR peut manquer des données ou confondre des caractères.")),0,9);
        accept=ActionFor(I18n.T("Préparer les remplacements"),Teal,(s,e)=>AcceptChanges());accept.Enabled=false;
        cancel=ActionFor(I18n.T("Annuler"),Gray,(s,e)=>Close());
        page.Controls.Add(Line(Caption(I18n.T("Traitement local   •   Aucune capture modifiée à cette étape")),cancel,accept),0,10);
        Controls.Add(page);
        Shown+=async(s,e)=>await Scan();
        FormClosing+=(s,e)=>{
            if(scanning){
                e.Cancel=true;cancel.Enabled=false;cancellation.Cancel();
                status.Text=I18n.T("Annulation après l’image en cours…");
            }
        };
        Disposed+=(s,e)=>cancellation.Dispose();
        ResumeLayout(true);
    }
    protected override bool ProcessCmdKey(ref Message msg,Keys key){
        if(key==Keys.Escape&&!grid.IsCurrentCellInEditMode){Close();return true;}
        return base.ProcessCmdKey(ref msg,key);
    }
    Task<OcrReport> RecognizeProfiles(PageProfile[] choices){
        IProgress<string> progress=new Progress<string>(message=>{
            if(scanning&&!cancellation.IsCancellationRequested)status.Text=message;
        });
        return report.ForProfiles(session,choices,cancellation.Token,(n,total)=>
            progress.Report(I18n.T("Lecture locale des captures   •   ")+n+" / "+total));
    }
    void Reading(bool busy){
        scanning=busy;
        grid.Enabled=terms.Enabled=wholeWord.Enabled=matchCase.Enabled=search.Enabled=reveal.Enabled=!busy;
        selector.Enabled=!busy&&selector.Items.Count>0;
        if(busy){accept.Enabled=false;ProfileActions(true);}
        else UpdateActions();
    }
    async Task Scan(){
        try{
            var choices=ResolvePages();
            report=await RecognizeProfiles(choices);
            cancellation.Token.ThrowIfCancellationRequested();
            await ApplyDefault(choices);
            cancellation.Token.ThrowIfCancellationRequested();
            scanning=false;terms.Enabled=wholeWord.Enabled=matchCase.Enabled=search.Enabled=reveal.Enabled=true;
            Display();
            if(active!=null)ShowMatches(true);
            if(session.ChoicesUnreadable)MessageForProfile(I18n.T("Choix manuels illisibles. Vérifiez les profils de chaque capture avant de valider."),true);
        }catch(OperationCanceledException){scanning=false;Close();}
        catch(Exception ex){
            scanning=false;status.ForeColor=Fluent.Danger;status.Text=I18n.T("Analyse interrompue. Les zones existantes sont conservées.");
            note.Text=ex is InvalidOperationException?ex.Message:I18n.T("Vérifiez les fichiers de la session et la disponibilité de l’OCR Windows.");
            cancel.Text=I18n.T("Fermer");
        }
    }
    void ShowOriginals(){
        foreach(DataGridViewRow row in grid.Rows)
            row.Cells[2].Value=reveal.Checked?((OcrGroup)row.Tag).Original:"••••••";
    }
    void Display(){
        grid.Rows.Clear();
        grid.Columns[7].Visible=byPage!=null;
        grid.Columns[6].HeaderText=byPage==null?I18n.T("Profil"):I18n.T("Règle");
        grid.Columns[2].FillWeight=byPage!=null?15:25;
        grid.Columns[4].HeaderText=byPage==null?I18n.T("Nombre"):I18n.T("Nb");
        foreach(var group in report.Groups){
            var files=group.Hits.Select(h=>session.Rows[h.Index].Number).Distinct();
            int id=grid.Rows.Add(group.Enabled,I18n.T(group.Kind),"",group.Substitute,group.Hits.Count,String.Join(", ",files),"",group.Profile==null?I18n.T("Sans profil"):group.Profile.Name);
            if(OcrReport.IsLiteral(group.Kind))grid.Rows[id].Cells[1].ToolTipText=I18n.T(group.Kind);
            grid.Rows[id].Height=grid.Font.Height+16;grid.Rows[id].Tag=group;
            if(group.Choices!=null){
                grid.Rows[id].Cells[6]=new DataGridViewButtonCell();
                grid.Rows[id].Cells[3].ReadOnly=group.PendingChoice;
            }
            MarkRule(grid.Rows[id]);
        }
        ShowOriginals();
        int hits=report.Groups.Sum(g=>g.Hits.Count);
        status.ForeColor=report.LanguageFallback?Fluent.Danger:Teal;
        status.Text=(report.LanguageFallback?I18n.T("Repli OCR • "):I18n.T("OCR Windows   •   "))+report.Language+"   /   "+report.Scanned+(report.Scanned>1?I18n.T(" captures lues"):I18n.T(" capture lue"))+
            "   /   "+report.Groups.Count+(report.Groups.Count>1?I18n.T(" valeurs"):I18n.T(" valeur"))+"   /   "+hits+(hits>1?I18n.T(" occurrences"):I18n.T(" occurrence"));
        UpdateActions();
    }
    void UpdateActions(){
        if(scanning)return;
        bool pending=SearchPending;
        ProfileActions(pending);
        bool changed=!manual.SequenceEqual(session.Choices);
        accept.Enabled=!pending&&(report.Groups.Count>0||changed);
        note.Text=pending?I18n.T("Cliquez sur Rechercher pour actualiser les résultats."):
            report.Groups.Any(g=>g.PendingChoice&&g.Enabled)?I18n.T("Anciennes règles en conflit. Cliquez sur « Choisir… » pour chaque ligne concernée."):
            report.Groups.Any(g=>g.Conflict)?I18n.T("Conflit avec une valeur lue. Un masque opaque remplace le texte concerné. Vérifiez la ligne avant de valider."):
            report.Empty>0?report.Empty+I18n.T(" capture(s) sans texte lisible. Vérifiez-les manuellement."):
            report.Groups.Count==0&&changed?I18n.T("Aucun résultat OCR. Préparez les remplacements pour conserver les choix de profils au tri."):
            report.Groups.Count==0?I18n.T("Aucune valeur reconnue. Essayez une recherche complémentaire ou les zones manuelles."):
            I18n.T("Les zones manuelles sont conservées. Seules les captures cochées dans le tri seront enregistrées.");
    }
    void ReadEdits(){
        grid.EndEdit();
        foreach(DataGridViewRow row in grid.Rows){
            var group=(OcrGroup)row.Tag;
            group.Enabled=Convert.ToBoolean(row.Cells[0].Value);
            group.Substitute=Convert.ToString(row.Cells[3].Value).Trim();
            if(group.Substitute.Length>0)group.Conflict=false;
        }
    }
    void FindTerms(){
        if(scanning)return;
        ReadEdits();
        try{
            if(byPage==null)report.Find(terms.Text,active,false,matchCase.Checked,wholeWord.Checked);
            else report.FindPages(terms.Text,byPage,false,matchCase.Checked,wholeWord.Checked);
            searched=terms.Text;searchedCase=matchCase.Checked;searchedWhole=wholeWord.Checked;Display();
        }catch(System.Text.RegularExpressions.RegexMatchTimeoutException){
            note.Text=I18n.T("Recherche trop longue. Réduisez le nombre de termes.");accept.Enabled=false;ProfileActions(true);
        }
    }
    void AcceptChanges(){
        if(scanning||!accept.Enabled)return;
        ReadEdits();
        if(MissingChoices())return;
        if(report.ReusesOriginal()){
            note.Text=I18n.T("Un texte fictif correspond à une valeur détectée. Modifiez-le ou laissez la cellule vide.");return;
        }
        if(prior.Any(p=>p!=null&&p.HasOcr)&&MessageBox.Show(this,
            I18n.T("Remplacer les zones OCR en attente, y compris les corrections individuelles ? Les zones tracées manuellement resteront en place."),
            I18n.T("Nouvelle analyse"),MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
        Result=report.Build(prior);DialogResult=DialogResult.OK;
    }
}
