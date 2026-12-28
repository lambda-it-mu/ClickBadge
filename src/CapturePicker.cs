using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

sealed partial class OcrWindow {
    // All changes stay in this draft until the operator validates the dialog.
    internal sealed class CapturePicker : FluentForm {
        readonly CaptureSession session;
        readonly ProfileStore store;
        readonly PageProfile[] automatic;
        readonly string[] original;
        internal readonly string[] Draft;
        internal readonly DataGridView table=new DataGridView();
        internal readonly ComboBox choice=new FluentComboBox{DropDownStyle=ComboBoxStyle.DropDownList,
            AccessibleName=I18n.T("Profil à appliquer à la sélection"),Anchor=AnchorStyles.Left|AnchorStyles.Right};
        internal readonly Button assign,restore,save;
        readonly Label summary=Caption(""),selection=Caption("");
        internal CapturePicker(CaptureSession source,ProfileStore profiles,PageProfile[] defaults,string[] current) : base(WindowRole.ChoixCaptures){
            session=source;store=profiles;automatic=defaults;original=current;
            Draft=(string[])current.Clone();
            SuspendLayout();
            Text=I18n.T("ClickBadge   •   Profil de chaque capture");
            Font=new Font("Segoe UI",10f);
            AutoScaleDimensions=new SizeF(96,96);AutoScaleMode=AutoScaleMode.Dpi;
            ClientSize=new Size(965,555);StartPosition=FormStartPosition.CenterParent;
            ShowInTaskbar=false;ForeColor=Ink;BackColor=Fluent.Canvas;AutoScroll=true;
            var page=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=7,
                MinimumSize=new Size(880,425),Padding=new Padding(16,10,16,12)};
            page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
            foreach(int h in new[]{47,37,0,38,53,37,55})
                page.RowStyles.Add(h==0?new RowStyle(SizeType.Percent,100):new RowStyle(SizeType.Absolute,h));
            var title=Caption(I18n.T("Choisir un profil par capture"));
            title.Font=new Font("Segoe UI",16,FontStyle.Bold);
            page.Controls.Add(title,0,0);
            page.Controls.Add(Caption(I18n.T("Sélectionnez une ou plusieurs lignes avec Ctrl ou Maj. Ctrl+A sélectionne toutes les captures.")),0,1);
            table.Dock=DockStyle.Fill;table.BackgroundColor=Color.White;table.BorderStyle=BorderStyle.None;
            table.MultiSelect=true;table.SelectionMode=DataGridViewSelectionMode.FullRowSelect;
            table.RowHeadersVisible=table.AllowUserToAddRows=table.AllowUserToDeleteRows=table.AllowUserToResizeRows=false;
            table.ReadOnly=true;table.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
            table.EnableHeadersVisualStyles=false;table.ClipboardCopyMode=DataGridViewClipboardCopyMode.Disable;
            table.ColumnHeadersDefaultCellStyle.BackColor=Ink;table.ColumnHeadersDefaultCellStyle.ForeColor=Color.White;
            table.ColumnHeadersDefaultCellStyle.SelectionBackColor=Ink;
            table.ColumnHeadersDefaultCellStyle.Padding=new Padding(5,7,5,7);
            table.ColumnHeadersHeightSizeMode=DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            table.DefaultCellStyle.Padding=new Padding(5,0,5,0);
            table.DefaultCellStyle.SelectionBackColor=Fluent.Selected;
            table.DefaultCellStyle.SelectionForeColor=Ink;table.GridColor=Fluent.Border;
            string[] headings={I18n.T("Capture"),I18n.T("Profil retenu"),I18n.T("Profil automatique"),I18n.T("Origine du choix"),I18n.T("À vérifier"),I18n.T("Langue OCR")};
            int[] weights={11,21,21,20,20,17};
            for(int j=0;j<headings.Length;j++)table.Columns.Add(new DataGridViewTextBoxColumn{
                HeaderText=headings[j],FillWeight=weights[j],SortMode=DataGridViewColumnSortMode.NotSortable});
            page.Controls.Add(table,0,2);
            selection.ForeColor=Blue;page.Controls.Add(selection,0,3);
            choice.Items.Add(I18n.T("Sans profil"));choice.Items.AddRange(store.Names());
            assign=ActionFor(I18n.T("Affecter à la sélection"),Blue,(s,e)=>Change(false));
            restore=ActionFor(I18n.T("Rétablir l’automatique"),Gray,(s,e)=>Change(true));
            var bar=Line(choice,assign,restore);
            bar.ColumnStyles[0].SizeType=SizeType.Percent;bar.ColumnStyles[0].Width=100;
            page.Controls.Add(bar,0,4);
            summary.ForeColor=Teal;page.Controls.Add(summary,0,5);
            var cancel=ActionFor(I18n.T("Annuler"),Gray,(s,e)=>DialogResult=DialogResult.Cancel);
            save=ActionFor(I18n.T("Valider les choix"),Teal,(s,e)=>DialogResult=DialogResult.OK);
            page.Controls.Add(Line(Caption(I18n.T("Les associations aux sites et aux applications restent inchangées.")),cancel,save),0,6);
            Controls.Add(page);CancelButton=cancel;
            for(int i=0;i<source.Rows.Count;i++){
                int row=table.Rows.Add(source.Rows[i].Number.ToString("D4"),"",defaults[i].Name,"","");
                table.Rows[row].Height=table.Font.Height+18;
            }
            RefreshDraft();
            table.SelectionChanged+=(s,e)=>UpdateButtons();
            choice.SelectedIndexChanged+=(s,e)=>UpdateButtons();
            Shown+=(s,e)=>{
                int first=source.Rows.FindIndex(r=>r.Present);
                if(first>=0)table.CurrentCell=table.Rows[first].Cells[0];
                UpdateButtons();
            };
            ResumeLayout(true);
        }
        int[] Selected(){
            return table.SelectedRows.Cast<DataGridViewRow>().Where(r=>session.Rows[r.Index].Present).Select(r=>r.Index).ToArray();
        }
        void UpdateButtons(){
            var rows=Selected();
            selection.Text=rows.Length==1?I18n.T("1 capture sélectionnée"):rows.Length+I18n.T(" captures sélectionnées");
            if(rows.Length<table.SelectedRows.Count)selection.Text+=I18n.T("   •   Les images absentes sont ignorées.");
            assign.Enabled=rows.Length>0&&choice.SelectedIndex>=0;
            restore.Enabled=rows.Any(i=>Draft[i]!="");
            save.Enabled=!Draft.SequenceEqual(original);
        }
        void Change(bool reset){
            var selected=Selected();
            if(selected.Length==0||(!reset&&choice.SelectedIndex<0))return;
            try{
                string key=reset?"":choice.SelectedIndex==0?CaptureProfiles.None:CaptureProfiles.Key(store.Load(choice.Text));
                foreach(int i in selected)Draft[i]=key;
                RefreshDraft();
            }catch(Exception){
                summary.Text=I18n.T("Profil indisponible. Vérifiez le profil et rouvrez la liste.");
                summary.ForeColor=Fluent.Danger;save.Enabled=false;
            }
        }
        void RefreshDraft(){
            var effective=CaptureProfiles.Resolve(store,automatic,Draft);
            var installed=OcrLanguage.Installed();
            for(int i=0;i<effective.Length;i++){
                var row=table.Rows[i];
                var profile=effective[i];
                row.Cells[1].Value=profile.Name;
                string tag=profile.Profile==null?"":profile.Profile.Recognition;
                bool missing=tag!=""&&!installed.Any(l=>OcrLanguage.Same(l.LanguageTag,tag));
                row.Cells[5].Value=tag==""?I18n.T("Réglage général"):tag;
                if(missing)row.Cells[5].Value=tag+" • "+I18n.T("Choix indisponible");
                row.Cells[3].Value=profile.Reason;
                row.Cells[4].Value=session.Rows[i].Present?profile.Warning:I18n.T("Image absente");
                row.DefaultCellStyle.ForeColor=!session.Rows[i].Present||missing||profile.Warning!=""?Fluent.Danger:
                    Draft[i]==""?Ink:Teal;
                row.Cells[1].Style.BackColor=Draft[i]==""?Fluent.Card:Fluent.Positive;
            }
            int n=Draft.Count(k=>k!="");
            summary.Text=n+(n>1?I18n.T(" choix manuels"):I18n.T(" choix manuel"))+I18n.T("   •   Validez puis préparez les remplacements pour conserver vos choix au tri.");
            summary.ForeColor=Teal;
            UpdateButtons();
        }
    }
}
