using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

sealed class MergeWindow : FluentForm {
    static Color Ink {get{return Fluent.Ink;}}
    static Color Blue {get{return Fluent.Accent;}}
    static Color Teal {get{return Fluent.Success;}}
    static Color Gray {get{return Fluent.Subtle;}}
    static Color Off {get{return Fluent.Active;}}
    readonly MergePlan plan;
    readonly string[] existing;
    readonly DataGridView grid=new DataGridView();
    readonly CheckBox conflicts=new CheckBox{Text=I18n.T("Conflits uniquement"),AutoSize=true,Anchor=AnchorStyles.Left};
    readonly Label summary,progress,notice;
    readonly TextBox name=new TextBox{Anchor=AnchorStyles.Left|AnchorStyles.Right,AccessibleName=I18n.T("Nom du nouveau profil"),MaxLength=64};
    readonly TextBox custom=new TextBox{Anchor=AnchorStyles.Left|AnchorStyles.Right,AccessibleName=I18n.T("Autre texte fictif"),MaxLength=512};
    readonly Button local,received,mask,set,save;
    bool filling;
    public string OutputName {get{return name.Text.Trim();}}
    MergeItem Current {get{return grid.CurrentRow==null?null:(MergeItem)grid.CurrentRow.Tag;}}
    static Label Caption(string text,bool bold=false){
        return new Label{Text=text,UseMnemonic=false,AutoEllipsis=true,Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleLeft,
            Font=new Font("Segoe UI",10,bold?FontStyle.Bold:FontStyle.Regular),Margin=new Padding(5,0,5,0)};
    }
    static Button ActionFor(string text,Color color,EventHandler click){
        var b=new FluentButton{Text=text,AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,Anchor=AnchorStyles.Left,
            Padding=new Padding(9,5,9,5),FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand,BackColor=color,ForeColor=Color.White,
            Font=new Font("Segoe UI Semibold",9.5f)};
        b.FlatAppearance.BorderSize=0;b.Click+=click;return b;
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
    public MergeWindow(MergePlan source,string[] names) : base(WindowRole.Fusion){
        plan=source;existing=names;
        SuspendLayout();Text=I18n.T("ClickBadge   •   Fusion des profils OCR");
        Font=new Font("Segoe UI",10);AutoScaleDimensions=new SizeF(96,96);AutoScaleMode=AutoScaleMode.Dpi;
        ClientSize=new Size(1060,670);StartPosition=FormStartPosition.CenterParent;
        ForeColor=Ink;BackColor=Fluent.Canvas;AutoScroll=true;
        var page=new TableLayoutPanel{Dock=DockStyle.Fill,Padding=new Padding(15,9,15,12),ColumnCount=1,RowCount=10,MinimumSize=new Size(910,540)};
        page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        foreach(int h in new[]{46,31,34,32,0,50,37,35,42,49})
            page.RowStyles.Add(h==0?new RowStyle(SizeType.Percent,100):new RowStyle(SizeType.Absolute,h));
        var title=Caption(I18n.T("Comparer les règles OCR"));title.Font=new Font("Segoe UI",17,FontStyle.Bold);
        page.Controls.Add(Line(title,conflicts),0,0);
        page.Controls.Add(Caption(I18n.T("Profil local   •   ")+plan.Local.Name+I18n.T("      /      Profil à ajouter   •   ")+
            (plan.OtherLocal?plan.Incoming.Name:I18n.T("Fichier importé"))),0,1);
        summary=Caption(I18n.T("Règles locales   ")+plan.Local.Count+I18n.T("      •      Ajouts   ")+plan.Added+I18n.T("      •      Doublons écartés   ")+
            plan.Duplicates+I18n.T("      •      Conflits   ")+plan.Conflicts+I18n.T("      •      Total après fusion   ")+plan.Items.Count,true);
        summary.ForeColor=Teal;page.Controls.Add(summary,0,2);
        page.Controls.Add(Caption(I18n.T("Cliquez sur une valeur locale ou importée pour la retenir. Vous pouvez aussi sélectionner la ligne et utiliser les commandes ci-dessous.")),0,3);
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
        string[] labels={I18n.T("État"),I18n.T("Type"),I18n.T("Valeur locale"),I18n.T("Valeur importée"),I18n.T("Valeur retenue")};
        int[] widths={12,16,24,24,24};
        for(int i=0;i<labels.Length;i++)grid.Columns.Add(new DataGridViewTextBoxColumn{
            HeaderText=labels[i],FillWeight=widths[i],SortMode=DataGridViewColumnSortMode.NotSortable});
        grid.Columns[4].DefaultCellStyle.BackColor=Fluent.Positive;
        grid.Columns[4].DefaultCellStyle.ForeColor=Teal;
        page.Controls.Add(grid,0,4);
        local=ActionFor(I18n.T("Valeur locale"),Blue,(s,e)=>Choose(true));
        received=ActionFor(I18n.T("Valeur importée"),Blue,(s,e)=>Choose(false));
        mask=ActionFor(I18n.T("Masque opaque"),Ink,(s,e)=>Decide(""));
        set=ActionFor(I18n.T("Retenir ce texte"),Teal,(s,e)=>Decide(custom.Text.Trim()));
        page.Controls.Add(Line(local,received,mask,custom,set),0,5);
        notice=Caption("");notice.ForeColor=Gray;page.Controls.Add(notice,0,6);
        page.Controls.Add(Caption(I18n.T("Nom du profil fusionné   •   Les deux profils sources restent intacts."),true),0,7);
        page.Controls.Add(name,0,8);
        var cancel=ActionFor(I18n.T("Annuler"),Gray,(s,e)=>Close());CancelButton=cancel;
        save=ActionFor(I18n.T("Créer le profil fusionné"),Teal,(s,e)=>{if(save.Enabled)DialogResult=DialogResult.OK;});
        progress=Caption("",true);page.Controls.Add(Line(progress,cancel,save),0,9);
        Controls.Add(page);
        grid.CurrentCellChanged+=(s,e)=>{if(!filling)SelectRow();};
        grid.CellClick+=(s,e)=>{if(e.RowIndex>=0&&(e.ColumnIndex==2||e.ColumnIndex==3))Choose(e.ColumnIndex==2);};
        custom.TextChanged+=(s,e)=>Enable(set,!String.IsNullOrWhiteSpace(custom.Text)&&Current!=null,Teal);
        conflicts.Enabled=plan.Conflicts>0;conflicts.CheckedChanged+=(s,e)=>FillRows();
        name.TextChanged+=(s,e)=>CheckReady();
        Shown+=(s,e)=>{name.Text=SuggestName();FillRows();};
        ResumeLayout(true);
    }
    string SuggestName(){
        var stem=plan.Local.Name.Substring(0,Math.Min(45,plan.Local.Name.Length)).TrimEnd()+I18n.T(" - Fusion");
        var candidate=stem;
        for(int i=2;existing.Contains(candidate,StringComparer.OrdinalIgnoreCase);i++)candidate=stem+" "+i;
        return candidate;
    }
    static void Enable(Button button,bool state,Color color){button.Enabled=state;button.BackColor=state?color:Off;}
    static string ListValues(string[] values){
        return values.Length==0?"—":String.Join("  /  ",values.Select(MergeItem.Describe));
    }
    void FillRows(){
        filling=true;grid.Rows.Clear();
        foreach(var item in plan.Items.Where(i=>!conflicts.Checked||i.Conflict).OrderByDescending(i=>i.Conflict)){
            int id=grid.Rows.Add(item.Kind,I18n.T(item.Rule.Kind),ListValues(item.Local),ListValues(item.Incoming),"");
            var row=grid.Rows[id];row.Tag=item;row.Height=grid.Font.Height+16;RefreshRow(row);
        }
        if(grid.Rows.Count!=0)grid.CurrentCell=grid.Rows[0].Cells[0];
        filling=false;SelectRow();CheckReady();
    }
    static void RefreshRow(DataGridViewRow row){
        var item=(MergeItem)row.Tag;
        row.Cells[4].Value=MergeItem.Describe(item.Choice);
        row.Cells[4].Style.ForeColor=item.Choice==null?Fluent.Danger:Teal;
        row.Cells[4].Style.BackColor=item.Choice==null?Fluent.Warning:Fluent.Positive;
        row.Cells[0].Value=item.Conflict&&item.Choice!=null?I18n.T("Résolu"):item.Kind;
    }
    void SelectRow(){
        var item=Current;custom.Clear();
        Enable(local,item!=null&&item.Local.Length!=0,Blue);
        Enable(received,item!=null&&item.Incoming.Length!=0,Blue);
        Enable(mask,item!=null,Ink);Enable(set,false,Teal);
    }
    void Choose(bool keepLocal){
        var item=Current;if(item==null)return;
        var options=keepLocal?item.Local:item.Incoming;
        if(options.Length==1)Decide(options[0]);
        else if(options.Length>1){
            var menu=new ContextMenuStrip();
            foreach(var value in options){
                string choice=value;
                menu.Items.Add(MergeItem.Describe(value).Replace("&","&&"),null,(s,e)=>Decide(choice));
            }
            menu.Closed+=(s,e)=>menu.Dispose();
            var b=keepLocal?local:received;menu.Show(b,0,b.Height);
        }
    }
    void Decide(string choice){
        if(Current==null)return;
        Current.Choice=choice;custom.Clear();RefreshRow(grid.CurrentRow);CheckReady();
    }
    void CheckReady(){
        int pending=plan.Pending;
        bool valid=ProfileStore.ValidName(OutputName)&&!ProfileStore.ReservedName(OutputName)
            &&!existing.Contains(OutputName,StringComparer.OrdinalIgnoreCase);
        Enable(save,valid&&pending==0,Teal);
        progress.ForeColor=save.Enabled?Teal:Fluent.Danger;
        progress.Text=!valid?I18n.T("Choisissez un nouveau nom disponible."):pending>0?pending+(pending==1?I18n.T(" conflit à résoudre"):I18n.T(" conflits à résoudre")):
            I18n.T("Tous les choix sont renseignés. Vérifiez la colonne « Valeur retenue ».");
        var shared=new System.Collections.Generic.HashSet<string>(plan.Items.Where(i=>!String.IsNullOrEmpty(i.Choice))
            .GroupBy(i=>i.Choice,StringComparer.OrdinalIgnoreCase).Where(g=>g.Count()>1).Select(g=>g.Key),StringComparer.OrdinalIgnoreCase);
        foreach(DataGridViewRow row in grid.Rows){
            var item=(MergeItem)row.Tag;
            bool repeated=item.Choice!=null&&shared.Contains(item.Choice);
            row.Cells[4].Style.BackColor=item.Choice==null||repeated?Fluent.Warning:Fluent.Positive;
            row.Cells[4].ToolTipText=repeated?I18n.T("Même texte fictif pour plusieurs données distinctes."):MergeItem.Describe(item.Choice);
        }
        notice.Text=plan.Legacy>0?I18n.T("Anciennes règles à vérifier par OCR (")+plan.Legacy+")."+(shared.Count>0?I18n.T(" Certains textes fictifs sont utilisés plusieurs fois."):I18n.T(" Les conflits restants seront signalés lors de la détection.")):
            shared.Count>0?I18n.T("Même texte fictif pour des données distinctes (en orange). Pour les différencier, saisissez un autre texte."):
            I18n.T("Pour changer une proposition, sélectionnez la ligne, saisissez un autre texte puis cliquez sur « Retenir ce texte ».");
    }
}
