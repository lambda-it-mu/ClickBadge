using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Threading;
using System.Threading.Tasks;

// The check mark and caption scale with the dialog font on the current monitor.
sealed class NumberingBox : CheckBox {
    const TextFormatFlags Flags=TextFormatFlags.NoPrefix|TextFormatFlags.SingleLine|TextFormatFlags.VerticalCenter;
    public NumberingBox(){DoubleBuffered=true;Cursor=Cursors.Hand;SetStyle(ControlStyles.ResizeRedraw,true);}
    int Side {get{return Math.Max(12,(int)Math.Round(Font.Height*.94));}}
    public override Size GetPreferredSize(Size proposedSize){
        var label=TextRenderer.MeasureText(Text,Font,Size.Empty,Flags);
        return new Size(label.Width+Side+Side/2+6,Math.Max(Side,label.Height)+8);
    }
    protected override void OnPaint(PaintEventArgs e){
        var g=e.Graphics;
        g.Clear(Parent.BackColor);
        int d=Side;
        var box=new Rectangle(2,(Height-d)/2,d,d);
        Color ink=Enabled?Fluent.Ink:Fluent.Disabled;
        Color accent=Enabled?Fluent.Accent:Fluent.Disabled;
        Fluent.Box(g,box,d*.22f,Checked?accent:Fluent.Input,Checked?accent:ink);
        if(Checked){
            var state=g.Save();
            g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using(var pen=new Pen(Fluent.OnAccent,Math.Max(1.6f,d*.12f))){
                pen.LineJoin=System.Drawing.Drawing2D.LineJoin.Round;
                g.DrawLines(pen,new[]{new PointF(box.X+.20f*d,box.Y+.49f*d),new PointF(box.X+.42f*d,box.Y+.70f*d),
                    new PointF(box.X+.79f*d,box.Y+.28f*d)});
            }
            g.Restore(state);
        }
        int x=box.Right+d/2;
        TextRenderer.DrawText(g,Text,Font,new Rectangle(x,0,Math.Max(0,Width-x),Height),ink,Flags);
        if(Focused&&ShowFocusCues)ControlPaint.DrawFocusRectangle(g,Rectangle.Inflate(ClientRectangle,-1,-1),ink,Parent.BackColor);
    }
}

sealed class SortWindow : FluentForm {
    static Color Ink {get{return Fluent.Ink;}}
    static Color Blue {get{return Fluent.Accent;}}
    static Color Teal {get{return Fluent.Success;}}
    static Color Gray {get{return Fluent.Subtle;}}
    static Color Pale {get{return Fluent.Canvas;}}
    readonly DataGridView grid=new DataGridView();
    readonly PictureBox picture=new PictureBox{Dock=DockStyle.Fill,SizeMode=PictureBoxSizeMode.Zoom,BackColor=Fluent.Preview};
    readonly CheckBox badges=new NumberingBox{Text=I18n.T("Numéroter aussi les images sans clic"),AutoSize=true,Checked=true,Anchor=AnchorStyles.Left};
    readonly Label location=Caption(""),info=Caption(""),summary=Caption(""),hint=Caption("");
    readonly Button apply,copy,choose,reset,results,crop,clearCrops,mask,ocr,markers,titles,notes;
    MarkerPlan draft;
    bool targeted,numberingChanged,hasNotes;
    bool PreserveOthers {get{return (targeted||session.TitlesChanged||hasNotes)&&!numberingChanged;}}
    readonly Label markerSummary=Caption("");
    readonly Label cropInfo=Caption("");
    CropPlan[] crops;
    MaskPlan[] masks;
    Rectangle?[] visible;
    string[] problems;
    readonly SemaphoreSlim previewGate=new SemaphoreSlim(1);
    CaptureSession session;
    bool updating,working;
    int request;
    int[] numbers;
    public string Output{get;private set;}
    public int Count{get;private set;}
    static Label Caption(string text){
        return new Label{Text=text,UseMnemonic=false,AutoEllipsis=true,Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleLeft,Margin=new Padding(5,0,5,0)};
    }
    Button ButtonFor(string text,Color color,EventHandler click){
        var b=new FluentButton{Text=text,AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,Anchor=AnchorStyles.Left,Padding=new Padding(9,4,9,4),
            ForeColor=Color.White,BackColor=color,FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand,Font=new Font("Segoe UI Semibold",9.5f)};
        b.FlatAppearance.BorderSize=0;b.Click+=click;return b;
    }
    static TableLayoutPanel Line(params Control[] controls){
        var t=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=controls.Length,RowCount=1,Margin=Padding.Empty};
        t.RowStyles.Add(new RowStyle(SizeType.Percent,100));
        for(int i=0;i<controls.Length;i++){
            t.ColumnStyles.Add(controls[i] is Label?new ColumnStyle(SizeType.Percent,100):new ColumnStyle(SizeType.AutoSize));
            t.Controls.Add(controls[i],i,0);
        }
        return t;
    }
    readonly ProfileStore profiles;
    public SortWindow(ProfileStore store=null) : base(WindowRole.Tri){
        profiles=store??new ProfileStore();
        SuspendLayout();
        Text=I18n.T("ClickBadge   •   Modifier les captures");
        Font=new Font("Segoe UI",10f);
        AutoScaleDimensions=new SizeF(96,96);
        AutoScaleMode=AutoScaleMode.Dpi;
        ClientSize=new Size(1024,682);
        StartPosition=FormStartPosition.CenterParent;
        BackColor=Pale;ForeColor=Ink;
        AutoScroll=true;
        choose=ButtonFor(I18n.T("Autre session…"),Blue,(s,e)=>{
            var dir=Choose(this,Directory.GetParent(session.Folder).FullName);
            if(dir!=null&&CanDiscardMasks())LoadSession(dir,this);
        });
        reset=ButtonFor(I18n.T("Tout garder"),Gray,(s,e)=>SelectAll(true));
        results=ButtonFor(I18n.T("Retirer les résultats"),Gray,(s,e)=>SelectAll(false));
        apply=ButtonFor(I18n.T("Appliquer le tri"),Teal,async(s,e)=>await Commit(false));
        copy=ButtonFor(I18n.T("Créer une copie triée"),Blue,async(s,e)=>await Commit(true));
        var cancel=ButtonFor(I18n.T("Fermer"),Gray,(s,e)=>{if(!working)Close();});
        var title=Caption(I18n.T("Trier, recadrer, masquer ou remplacer"));
        title.Font=new Font("Segoe UI",17,FontStyle.Bold);
        var page=new TableLayoutPanel{Dock=DockStyle.Fill,Padding=new Padding(15,9,15,12),ColumnCount=1,RowCount=8,MinimumSize=new Size(930,507)};
        page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        foreach(int h in new[]{48,30,31,0,48,49,32,49})page.RowStyles.Add(h==0?new RowStyle(SizeType.Percent,100):new RowStyle(SizeType.Absolute,h));
        ocr=ButtonFor(I18n.T("Détection OCR…"),Teal,async(s,e)=>await Detect());
        page.Controls.Add(Line(title,ocr,choose),0,0);
        location.ForeColor=Gray;
        page.Controls.Add(location,0,1);
        page.Controls.Add(Caption(I18n.T("Pour les repères, sélectionnez plusieurs lignes avec Ctrl ou Maj. La case Garder sert au tri. Suppr retire la ligne active.")),0,2);
        var body=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,RowCount=1,Margin=Padding.Empty};
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,345));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        body.RowStyles.Add(new RowStyle(SizeType.Percent,100));
        grid.Dock=DockStyle.Fill;grid.BackgroundColor=Color.White;
        grid.AllowUserToAddRows=grid.AllowUserToDeleteRows=grid.AllowUserToResizeRows=grid.AllowUserToResizeColumns=grid.RowHeadersVisible=false;
        grid.BorderStyle=BorderStyle.None;grid.MultiSelect=true;grid.SelectionMode=DataGridViewSelectionMode.FullRowSelect;
        grid.EnableHeadersVisualStyles=false;
        grid.ColumnHeadersDefaultCellStyle.BackColor=Ink;grid.ColumnHeadersDefaultCellStyle.ForeColor=Color.White;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor=Ink;
        grid.ColumnHeadersDefaultCellStyle.Alignment=DataGridViewContentAlignment.MiddleCenter;
        grid.ColumnHeadersHeightSizeMode=DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        grid.ColumnHeadersDefaultCellStyle.Padding=new Padding(1,6,1,6);
        grid.DefaultCellStyle.Alignment=DataGridViewContentAlignment.MiddleCenter;
        grid.DefaultCellStyle.SelectionBackColor=Fluent.Selected;
        grid.DefaultCellStyle.SelectionForeColor=Ink;
        grid.CellBorderStyle=DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor=Fluent.Border;
        grid.Columns.Add(new DataGridViewCheckBoxColumn{HeaderText=I18n.T("Garder"),Name="keep",FillWeight=21});
        grid.Columns.Add(new DataGridViewTextBoxColumn{HeaderText=I18n.T("Avant"),ReadOnly=true,FillWeight=20});
        grid.Columns.Add(new DataGridViewTextBoxColumn{HeaderText=I18n.T("Après"),ReadOnly=true,FillWeight=21});
        grid.Columns.Add(new DataGridViewTextBoxColumn{HeaderText=I18n.T("Action"),ReadOnly=true,FillWeight=38});
        foreach(DataGridViewColumn col in grid.Columns)col.SortMode=DataGridViewColumnSortMode.NotSortable;
        grid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
        grid.CurrentCellDirtyStateChanged+=(s,e)=>{if(grid.IsCurrentCellDirty)grid.CommitEdit(DataGridViewDataErrorContexts.Commit);};
        grid.CellValueChanged+=(s,e)=>{if(!updating&&e.RowIndex>=0&&e.ColumnIndex==0)Renumber();};
        grid.SelectionChanged+=(s,e)=>UpdateSelection();
        grid.CurrentCellChanged+=(s,e)=>{if(!updating)Preview();};
        grid.KeyDown+=(s,e)=>{
            if(e.KeyCode==Keys.Space&&grid.CurrentCell!=null&&grid.CurrentCell.ColumnIndex!=0){
                e.SuppressKeyPress=true;
                var cell=grid.CurrentRow.Cells[0];
                if(!cell.ReadOnly)cell.Value=!(bool)cell.Value;
                return;
            }
            if(e.KeyCode!=Keys.Delete||grid.CurrentRow==null)return;
            e.SuppressKeyPress=true;
            int i=grid.CurrentRow.Index;
            grid.Rows[i].Cells[0].Value=false;
            if(i+1<grid.Rows.Count)grid.CurrentCell=grid.Rows[i+1].Cells[0];
        };
        body.Controls.Add(grid,0,0);
        var right=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=2,Margin=new Padding(8,0,0,0)};
        right.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        right.RowStyles.Add(new RowStyle(SizeType.Percent,100));right.RowStyles.Add(new RowStyle(SizeType.Absolute,44));
        titles=ButtonFor(I18n.T("Titre…"),Blue,(s,e)=>EditTitle());
        notes=ButtonFor(I18n.T("Texte…"),Teal,async(s,e)=>await EditNotes());
        right.Controls.Add(picture,0,0);right.Controls.Add(Line(info,titles,notes),0,1);
        body.Controls.Add(right,1,0);page.Controls.Add(body,0,3);
        crop=ButtonFor(I18n.T("Recadrer…"),Blue,async(s,e)=>await EditCrop());
        mask=ButtonFor(I18n.T("Masquer ou remplacer…"),Teal,async(s,e)=>await EditMasks());
        clearCrops=ButtonFor(I18n.T("Annuler les recadrages"),Gray,(s,e)=>{
            Array.Clear(crops,0,crops.Length);Array.Clear(problems,0,problems.Length);Renumber();
        });
        picture.DoubleClick+=async(s,e)=>{if(crop.Enabled)await EditCrop();};
        page.Controls.Add(Line(crop,mask,clearCrops,cropInfo),0,4);
        summary.Font=new Font("Segoe UI",10,FontStyle.Bold);summary.ForeColor=Teal;
        page.Controls.Add(Line(reset,results,summary,badges),0,5);
        hint.ForeColor=Gray;page.Controls.Add(hint,0,6);
        markers=ButtonFor(I18n.T("Repères…"),Blue,(s,e)=>{
            if(working||session==null)return;
            var ids=SelectedMarkers();
            if(ids.Length==0)return;
            int current=grid.CurrentRow==null?0:session.Rows[grid.CurrentRow.Index].Number;
            var initial=draft.For(ids.Contains(current)?current:ids[0]);
            bool mixed=ids.Any(id=>draft.For(id).Encode()!=initial.Encode());
            using(var dialog=new MarkerWindow(initial,false,draft.Base,ids.Length,mixed)){
                if(dialog.ShowDialog(this)!=DialogResult.OK)return;
                if(dialog.WholeSession){
                    if(draft.HasCustom&&MessageBox.Show(this,I18n.T("Remplacer tous les repères personnalisés de cette session ?"),
                        I18n.T("Repères de la session"),MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
                    draft=new MarkerPlan(dialog.Result);targeted=false;
                }
                else{
                    foreach(int id in ids)draft.Set(id,dialog.Result);
                    targeted=true;
                }
                Renumber();
            }
        });
        page.Controls.Add(Line(markers,markerSummary,cancel,copy,apply),0,7);
        Controls.Add(page);
        badges.CheckedChanged+=(s,e)=>{if(!updating&&session!=null){numberingChanged=true;Renumber();}};
        Shown+=(s,e)=>{grid.RowTemplate.Height=Math.Max(Font.Height,grid.Font.Height)+12;foreach(DataGridViewRow row in grid.Rows)row.Height=grid.RowTemplate.Height;Preview();grid.Focus();};
        FormClosing+=(s,e)=>{
            if(working||(Output==null&&e.CloseReason==CloseReason.UserClosing&&!CanDiscardMasks())){
                e.Cancel=true;return;
            }
            request++;ShowImage(null);
        };
        ResumeLayout(true);
    }
    void EditTitle(){
        if(working||session==null)return;
        var ids=new System.Collections.Generic.HashSet<int>(SelectedMarkers());
        var rows=session.Rows.Where(r=>ids.Contains(r.Number)).ToArray();
        if(rows.Length==0)return;
        string first=rows[0].Title;
        using(var dialog=new TitleWindow(rows.All(r=>r.Title==first)?first:null,rows.Length,session.StripMetadata)){
            if(dialog.ShowDialog(this)!=DialogResult.OK)return;
            session.StripMetadata=dialog.Strip;
            if(!dialog.Strip)foreach(var row in rows)row.Title=dialog.Result;
            Renumber();
        }
    }
    int[] SelectedMarkers(){
        return grid.SelectedRows.Cast<DataGridViewRow>().Where(row=>row.Index>=0&&numbers[row.Index]>0)
            .Select(row=>session.Rows[row.Index].Number).OrderBy(n=>n).ToArray();
    }
    void UpdateSelection(){
        if(updating||working||session==null||markers==null)return;
        int n=SelectedMarkers().Length;
        titles.Enabled=markers.Enabled=n>0;
        markerSummary.Text=n==0?I18n.T("Sélectionnez une ligne à garder."):n==1?I18n.T("1 capture sélectionnée"):n+I18n.T(" captures sélectionnées");
    }
    bool CanDiscardMasks(){
        return masks==null||(!masks.Any(m=>m!=null)&&!session.Rows.Any(r=>r.NotesChanged)&&!session.TitlesChanged&&!session.ChoicesChanged&&draft.Same(session.Markers))||MessageBox.Show(this,
            (session.Rows.Any(r=>r.NotesChanged)?I18n.T("Annotations textuelles")+"\n":"")+(session.TitlesChanged?I18n.T("Modifications des titres ou métadonnées en attente.")+"\n":"")+I18n.T("Les repères, zones et choix de profils en attente ne sont pas enregistrés. Pour les conserver, choisissez « Créer une copie triée » ou « Appliquer le tri ».\n\nAbandonner les modifications ?"),
            I18n.T("Modifications non enregistrées"),MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)==DialogResult.Yes;
    }
    public static string Choose(IWin32Window owner,string start){
        using(var dialog=new FolderBrowserDialog{Description=I18n.T("Choisissez la session contenant Etapes.csv, ou son dossier Annotes ou Originaux."),
            ShowNewFolderButton=false,SelectedPath=Directory.Exists(start)?start:""}){
            return dialog.ShowDialog(owner)==DialogResult.OK?dialog.SelectedPath:null;
        }
    }
    public bool LoadSession(string path,IWin32Window owner){
        try{
            var next=new CaptureSession(path);
            updating=true;request++;ShowImage(null);
            session=next;draft=next.Markers.Copy();targeted=draft.HasCustom;numberingChanged=false;
            location.Text=session.Folder;
            numbers=new int[session.Rows.Count];
            masks=new MaskPlan[numbers.Length];
            crops=new CropPlan[numbers.Length];problems=new string[numbers.Length];visible=new Rectangle?[numbers.Length];
            grid.Rows.Clear();
            foreach(var r in session.Rows){
                int i=grid.Rows.Add(r.Present,r.Number.ToString("D4"),"",r.Present?r.ActionName:I18n.T("Incomplète"));
                grid.Rows[i].Height=Math.Max(Font.Height,grid.Font.Height)+12;
                if(!r.Present){
                    grid.Rows[i].ReadOnly=true;
                    grid.Rows[i].Cells[0].ToolTipText=I18n.T("Original ou annotation absent. Étape exclue.");
                }
            }
            int first=session.Rows.FindIndex(r=>r.Present);
            grid.CurrentCell=grid.Rows[Math.Max(0,first)].Cells[0];
            updating=false;Renumber();return true;
        }catch(Exception e){
            MessageBox.Show(owner,e.Message,I18n.T("Ouverture impossible"),MessageBoxButtons.OK,MessageBoxIcon.Warning);return false;
        }finally{updating=false;}
    }
    void SelectAll(bool all){
        updating=true;
        for(int i=0;i<numbers.Length;i++){
            var row=session.Rows[i];
            if(all||row.Kind=="resultat")grid.Rows[i].Cells[0].Value=all&&row.Present;
        }
        updating=false;Renumber();
    }
    void Renumber(){
        int n=0,missing=0,conflicts=0,framed=0,masked=0;
        for(int i=0;i<numbers.Length;i++){
            var row=grid.Rows[i];
            if(!session.Rows[i].Present)missing++;
            bool keep=session.Rows[i].Present&&(bool)row.Cells[0].Value;
            numbers[i]=keep?++n:0;
            var capture=session.Rows[i];
            bool individual=draft.Custom(capture.Number);
            row.Cells[3].Value=capture.ActionName+(individual?"  ◆":"");
            row.Cells[3].ToolTipText=individual?I18n.T("Repère personnalisé"):I18n.T("Style de la session");
            row.Cells[1].ToolTipText=session.StripMetadata?"":capture.Title;
            row.Cells[2].Value=keep?n.ToString("D4"):"—";
            row.DefaultCellStyle.BackColor=keep?Fluent.Card:Fluent.DangerFill;
            row.DefaultCellStyle.ForeColor=keep?Ink:Fluent.Danger;
            row.Cells[2].ToolTipText="";
            if(keep&&masks[i]!=null){
                masked++;row.Cells[2].ToolTipText=I18n.T("Masque ou texte fictif prévu");
                row.DefaultCellStyle.ForeColor=Teal;
            }
            if(keep && crops[i]!=null){
                framed++;
                row.Cells[2].ToolTipText=masks[i]==null?I18n.T("Recadrage prévu"):I18n.T("Recadrage et zones prévus");
                row.DefaultCellStyle.ForeColor=Teal;
                if(problems[i]!=null){
                    conflicts++;
                    row.Cells[2].Value="!";
                    row.Cells[2].ToolTipText=problems[i];
                    row.DefaultCellStyle.ForeColor=Fluent.Danger;
                    row.DefaultCellStyle.BackColor=Fluent.Warning;
                }
            }
        }
        hasNotes=session.Rows.Any(r=>r.Notes.Count!=0||r.SavedNotes.Count!=0);
        Count=n;UpdateSelection();
        summary.Text="  "+n+I18n.T(" à garder   ·   ")+(numbers.Length-n)+I18n.T(" à retirer")+(missing>0?I18n.T(" dont ")+missing+I18n.T(" incomplètes"):"");
        apply.Enabled=n>0&&!session.HasOtherFiles&&conflicts==0;copy.Enabled=n>0&&conflicts==0;
        clearCrops.Enabled=crops.Any(c=>c!=null);
        clearCrops.BackColor=clearCrops.Enabled?Gray:Fluent.Active;
        cropInfo.ForeColor=conflicts>0?Fluent.Danger:Ink;
        cropInfo.Text=conflicts>0?"  "+conflicts+I18n.T(" cadre(s) à ajuster. Vérifiez les lignes « ! »."):
            framed+masked>0?I18n.T("  Recadrage sur ")+framed+" / "+n+I18n.T("   •   Zones sur ")+masked+" / "+n:
            I18n.T("  Modifiez une seule capture ou toute la session.");
        hint.Text=n==0?I18n.T("Conservez au moins une capture complète."):session.ChoicesUnreadable?
            I18n.T("Choix de profils illisibles. Vérifiez l’OCR avant de créer une copie."):session.HasOtherFiles?
            I18n.T("Des fichiers supplémentaires sont présents. Seule la copie triée est disponible."):
            session.StripMetadata?I18n.T("Retirer les titres et les métadonnées texte, EXIF et date de tous les PNG de la session"):
            targeted&&PreserveOthers?I18n.T("◆ Repère personnalisé. Les autres vues sans clic conservent leur numérotation sauf si vous modifiez la case ci-dessus."):
            session.ChoicesChanged?I18n.T("Les choix de profils seront enregistrés avec les captures conservées lors du tri."):
            I18n.T("Appliquer le tri remplace la session et conserve une sauvegarde complète à côté du dossier initial.");
        Preview();
    }
    void ShowImage(Image b){
        var old=picture.Image;picture.Image=b;if(old!=null)old.Dispose();
    }
    void Working(bool state){
        working=state;
        if(state){request++;ShowImage(null);}
        foreach(Control item in new Control[]{grid,apply,copy,reset,results,choose,badges,crop,clearCrops,mask,ocr,markers,titles,notes})item.Enabled=!state;
    }
    async Task Detect(){
        if(working||session==null)return;
        Working(true);info.Text=I18n.T("Détection OCR…");
        await previewGate.WaitAsync();
        try{
            using(var dialog=new OcrWindow(session,masks,profiles)){
                if(dialog.ShowDialog(this)!=DialogResult.OK)return;
                masks=dialog.Result;
                session.SetChoices(dialog.ProfileChoices);
                int first=Array.FindIndex(masks,m=>m!=null&&m.HasOcr);
                if(first>=0&&numbers[first]>0)grid.CurrentCell=grid.Rows[first].Cells[0];
            }
        }catch(Exception){
            MessageBox.Show(this,I18n.T("L’analyse OCR n’a pas pu aboutir. Vérifiez le moteur OCR Windows et les fichiers de la session."),
                I18n.T("Détection OCR"),MessageBoxButtons.OK,MessageBoxIcon.Warning);
        }finally{
            previewGate.Release();Working(false);Renumber();
        }
    }
    async Task EditNotes(){
        if(working||grid.CurrentRow==null)return;
        int i=grid.CurrentRow.Index;
        if(numbers[i]==0)return;
        Working(true);info.Text=I18n.T("Chargement…");
        await previewGate.WaitAsync();
        try{
            var row=session.Rows[i];
            using(var shot=await Task.Run(()=>row.Clean(problems[i]==null?crops[i]:null,masks[i]))){
                var style=draft.For(row.Number);
                bool same=style.Encode()==session.Markers.For(row.Number).Encode();
                CaptureRow.Draw(shot.Image,shot.Click,numbers[i],same&&!numberingChanged?shot.HasBadge:badges.Checked,style);
                using(var dialog=new NoteWindow(shot,row.InFrame(shot.Area))){
                    if(dialog.ShowDialog(this)!=DialogResult.OK)return;
                    row.Notes=dialog.Result.Select(n=>n.Move(shot.Area.X,shot.Area.Y)).ToList();
                }
            }
            if(problems[i]!=null)await SetCrop(i,crops[i],false);
        }catch(Exception e){
            MessageBox.Show(this,e.Message,I18n.T("Annotations textuelles"),MessageBoxButtons.OK,MessageBoxIcon.Warning);
        }finally{
            previewGate.Release();Working(false);Renumber();
        }
    }
    async Task EditMasks(){
        if(working||grid.CurrentRow==null)return;
        int i=grid.CurrentRow.Index;
        if(numbers[i]==0)return;
        Working(true);info.Text=I18n.T("Chargement des zones…");
        await previewGate.WaitAsync();
        try{
            var row=session.Rows[i];
            using(var shot=await Task.Run(()=>row.Clean())){
                visible[i]=shot.Area;
                Rectangle? frame=null;
                if(crops[i]!=null&&problems[i]==null)frame=crops[i].Region(shot.Image.Size);
                using(var dialog=new MaskWindow(shot,masks[i],frame,row.Name)){
                    if(dialog.ShowDialog(this)!=DialogResult.OK)return;
                    if(!dialog.ForAll){
                        masks[i]=dialog.Result;
                        if(dialog.SessionTint.HasValue)for(int j=0;j<masks.Length;j++)
                            if(masks[j]!=null)masks[j]=masks[j].Recolor(dialog.SessionTint.Value);
                        return;
                    }
                    if(masks.Any(m=>m!=null)){
                        string question=dialog.Result==null?I18n.T("Retirer les masques et textes fictifs manuels en attente de toute la session ?"):
                            I18n.T("Remplacer les zones manuelles sur toutes les captures par celles de cette image ?");
                        if(masks.Any(m=>m!=null&&m.HasOcr))question+=I18n.T(" Les zones OCR des autres captures resteront à leurs propres positions.");
                        if(MessageBox.Show(this,question,I18n.T("Zones de toute la session"),MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
                    }
                    for(int j=0;j<masks.Length;j++)if(session.Rows[j].Present)
                        masks[j]=j==i?dialog.Result:MaskPlan.FixedForOther(masks[j],dialog.Result);
                }
            }
        }catch(Exception e){
            MessageBox.Show(this,e.Message,I18n.T("Modification des zones impossible"),MessageBoxButtons.OK,MessageBoxIcon.Warning);
        }finally{
            previewGate.Release();Working(false);Renumber();
        }
    }
    async Task EditCrop(){
        if(working||grid.CurrentRow==null)return;
        int i=grid.CurrentRow.Index;
        if(numbers[i]==0)return;
        Working(true);info.Text=I18n.T("Chargement du cadre…");
        await previewGate.WaitAsync();
        try{
            var row=session.Rows[i];
            using(var shot=await Task.Run(()=>row.Clean(null,masks[i])))
            using(var dialog=new CropWindow(shot,crops[i],row.Name)){
                visible[i]=shot.Area;
                if(dialog.ShowDialog(this)!=DialogResult.OK)return;
                info.ForeColor=Ink;
                await SetCrop(i,dialog.Result,dialog.ForAll);
            }
        }catch(Exception e){
            MessageBox.Show(this,e.Message,I18n.T("Recadrage impossible"),MessageBoxButtons.OK,MessageBoxIcon.Warning);
        }finally{
            previewGate.Release();Working(false);Renumber();
        }
    }
    // Validate all selected frames in memory before allowing any file writes.
    internal async Task SetCrop(int selected,CropPlan plan,bool batch){
        var rows=session.Rows;
        int first=-1;
        var next=(CropPlan[])crops.Clone();
        var errors=(string[])problems.Clone();
        for(int i=0;i<rows.Count;i++){
            if((!batch&&i!=selected)||!rows[i].Present)continue;
            next[i]=plan;errors[i]=null;
            if(plan==null)continue;
            var row=rows[i];
            try{
                if(!visible[i].HasValue){
                    info.Text=I18n.T("Contrôle des repères   •   ")+(i+1)+" / "+rows.Count;
                    visible[i]=await Task.Run(()=>{using(var shot=row.Clean())return shot.Area;});
                }
                plan.Validate(visible[i].Value,row.Click);
                var frame=plan.Region(visible[i].Value.Size);
                frame.Offset(visible[i].Value.Location);
                if(row.Notes.Any(n=>!n.Fits(frame)))throw new InvalidDataException(TextNote.FitMessage);
            }catch(Exception ex){
                errors[i]=ex.Message;
                if(numbers[i]>0&&first<0)first=i;
            }
        }
        crops=next;problems=errors;
        if(first>=0)grid.CurrentCell=grid.Rows[first].Cells[0];
    }
    async void Preview(){
        if(!Visible||working||updating||session==null||grid.CurrentRow==null)return;
        int i=grid.CurrentRow.Index,id=numbers[i],key=++request;
        var row=session.Rows[i];bool add=badges.Checked;
        var style=draft.For(row.Number);
        bool original=PreserveOthers&&style.Encode()==session.Markers.For(row.Number).Encode();
        var plan=crops[i];string error=problems[i];
        var zones=masks[i];
        notes.Enabled=id>0;notes.BackColor=notes.Enabled?Teal:Fluent.Active;
        mask.Enabled=id>0;mask.BackColor=mask.Enabled?Teal:Fluent.Active;
        crop.Enabled=id>0;crop.BackColor=crop.Enabled?Blue:Fluent.Active;
        ShowImage(null);info.Text=I18n.T("Chargement…");
        if(!row.Present){info.ForeColor=Fluent.Danger;info.Text=I18n.T("Fichier manquant. Cette étape sera retirée du CSV.");return;}
        await Task.Delay(70);
        if(key!=request)return;
        await previewGate.WaitAsync();
        try{
            if(key!=request)return;
            Bitmap image=await Task.Run(()=>{
                if(id==0&&zones==null){using(var old=row.ReadImage(false))return new Bitmap(old.Image);}
                using(var clean=row.Clean(error==null?plan:null,zones)){
                    CaptureRow.Draw(clean.Image,clean.Click,id==0?row.Number:id,original?clean.HasBadge:add,style);
                    if(row.Notes.Count!=0)TextNote.Render(clean.Image,row.InFrame(clean.Area));
                    return new Bitmap(clean.Image);
                }
            });
            if(key!=request){image.Dispose();return;}
            ShowImage(image);
            string title=session.StripMetadata?"":row.Title;
            info.ForeColor=id==0||error!=null?Fluent.Danger:Ink;
            info.Text=id==0?I18n.T("À retirer   •   ")+row.Name:error!=null?I18n.T("Avant recadrage   •   ")+error:
                (title.Length==0?"":title+"   •   ")+(plan==null?I18n.T("Aperçu"):I18n.T("Recadrée"))+"   •   "+row.FileName(id)+"   •   "+image.Width+" × "+image.Height+" px"+
                (zones==null?"":"   •   "+zones.Count+(zones.Count>1?I18n.T(" zones"):I18n.T(" zone"))+(zones.TextCount==0?"":I18n.T(" dont ")+zones.TextCount+(zones.TextCount>1?I18n.T(" textes"):I18n.T(" texte"))));
        }catch(Exception e){if(key==request){info.ForeColor=Fluent.Danger;info.Text=e.Message;}}
        finally{previewGate.Release();}
    }
    async Task Commit(bool asCopy){
        if(working||Count==0)return;
        int removed=numbers.Length-Count;
        int framed=crops.Where((plan,i)=>plan!=null&&numbers[i]>0).Count();
        int masked=masks.Where((plan,i)=>plan!=null&&numbers[i]>0).Count();
        string message=Count+I18n.T(" capture(s) conservée(s), ")+removed+I18n.T(" retirée(s), ")+framed+I18n.T(" recadrée(s).\n\n")+
            (asCopy?I18n.T("Créer une nouvelle session triée à côté de la session actuelle ? La session initiale restera intacte."):
            I18n.T("Remplacer la session et renuméroter les fichiers, les repères et le CSV ?\n\nUne sauvegarde complète, y compris les captures retirées, restera dans un dossier voisin."));
        if(!draft.Same(session.Markers))message+=I18n.T("\n\nLes styles des repères seront enregistrés avec les captures conservées.");
        if(session.ChoicesChanged)message+=I18n.T("\n\nLes choix manuels de profils seront enregistrés dans la session de sortie. Les associations automatiques resteront inchangées.");
        if(session.Rows.Where((r,i)=>numbers[i]>0).Any(r=>r.Notes.Count!=0))
            message+="\n\n"+I18n.T("Vérifiez les textes visibles dans Annotes et enregistrés dans Annotations.txt.");
        if(session.StripMetadata)message+="\n\n"+I18n.T("Retirer les titres et les métadonnées texte, EXIF et date de tous les PNG de la session");
        else if(session.Rows.Where((r,i)=>numbers[i]>0).Any(r=>r.Title!=""))message+="\n\n"+I18n.T("Vérifiez les titres du CSV et des PNG avant diffusion.");
        if(masked>0)message+=I18n.T("\n\nMasques ou textes fictifs sur ")+masked+" / "+Count+I18n.T(" captures dans Originaux et Annotes. Vérifiez chaque image avant diffusion. ")+
            (asCopy?I18n.T("La session initiale"):I18n.T("La sauvegarde"))+I18n.T(" conserve les données avant modification.");
        if(MessageBox.Show(this,message,I18n.T("Confirmer le tri"),MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
        bool[] keep=numbers.Select(v=>v>0).ToArray();
        bool add=badges.Checked,preserve=PreserveOthers;
        var outputPlan=draft.Copy();
        Working(true);info.Text=I18n.T("Préparation des fichiers…");
        await previewGate.WaitAsync();
        try{
            Output=await Task.Run(()=>session.ApplyMarkers(keep,add,asCopy,(n,total)=>BeginInvoke(new Action(()=>info.Text=I18n.T("Traitement   •   ")+n+" / "+total)),crops,masks,outputPlan,preserve));
        }catch(Exception e){
            MessageBox.Show(this,e.Message,I18n.T("Tri interrompu"),MessageBoxButtons.OK,MessageBoxIcon.Warning);
        }finally{
            Working(false);previewGate.Release();
        }
        if(Output==null){Renumber();return;}
        MessageBox.Show(this,I18n.T("Session triée\n")+Output+(asCopy?"":I18n.T("\n\nSauvegarde de la session initiale\n")+session.Backup),
            I18n.T("Tri terminé"),MessageBoxButtons.OK,MessageBoxIcon.Information);
        DialogResult=DialogResult.OK;
    }
}
