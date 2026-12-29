using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

sealed class NoteCanvas : ImageCanvas {
    internal readonly List<TextNote> Items;
    internal int Index=-1;
    internal Action<int> SelectItem;
    internal Action Changed;
    bool tip;
    Point offset;
    internal NoteCanvas(Bitmap image,List<TextNote> items):base(image){
        Items=items;AccessibleName=I18n.T("Annotations textuelles");
    }
    internal TextNote Current {get{return Index<0?null:Items[Index];}}
    internal Rectangle BoundsInPixels {get{return new Rectangle(Point.Empty,image.Size);}}
    internal void Fit(TextNote n){
        var box=n.Box();
        n.Position=new Point(Limit(n.Position.X,0,image.Width-box.Width),Limit(n.Position.Y,0,image.Height-box.Height));
        n.Tip=new Point(Limit(n.Tip.X,0,image.Width-1),Limit(n.Tip.Y,0,image.Height-1));
    }
    protected override void OnMouseDown(MouseEventArgs e){
        base.OnMouseDown(e);
        if(e.Button!=MouseButtons.Left||!View.Contains(e.Location))return;
        var p=Pixel(e.Location);
        tip=false;
        for(int i=Items.Count-1;i>=0;i--){
            var n=Items[i];
            float hit=10*Unit*image.Width/View.Width;
            if(n.Arrow&&Math.Abs(n.Tip.X-p.X)<=hit&&Math.Abs(n.Tip.Y-p.Y)<=hit)tip=true;
            else if(!n.Box().Contains(p))continue;
            SelectItem(i);
            offset=new Point(p.X-n.Position.X,p.Y-n.Position.Y);
            Capture=true;return;
        }
        if(Current==null)return;
        tip=Current.Arrow;
        offset=Point.Empty;Capture=true;Drag(p);
    }
    void Drag(Point p){
        if(Current==null)return;
        if(tip)Current.Tip=p;
        else Current.Position=new Point(p.X-offset.X,p.Y-offset.Y);
        Fit(Current);Changed();
    }
    protected override void OnMouseMove(MouseEventArgs e){
        base.OnMouseMove(e);
        if(Capture&&e.Button==MouseButtons.Left)Drag(Pixel(e.Location));
    }
    protected override void OnMouseUp(MouseEventArgs e){Capture=false;base.OnMouseUp(e);}
    protected override void OnPaint(PaintEventArgs e){
        var g=e.Graphics;var v=View;
        g.DrawImage(image,v);
        var state=g.Save();
        g.SetClip(v);g.TranslateTransform(v.X,v.Y);g.ScaleTransform(v.Width/image.Width,v.Height/image.Height);
        foreach(var n in Items)n.Paint(g);
        g.Restore(state);
        if(Current==null)return;
        var box=Rectangle.Round(OnScreen(Current.Box()));
        using(var outline=new Pen(Color.DeepSkyBlue,2){DashStyle=DashStyle.Dot}){
            g.DrawRectangle(outline,Rectangle.Inflate(box,3,3));
            if(Current.Arrow){
                var p=OnScreen(new Rectangle(Current.Tip,Size.Empty));
                g.DrawEllipse(outline,p.X-6,p.Y-6,12,12);
            }
        }
    }
}

sealed partial class NoteWindow : FluentForm {
    readonly NoteCanvas canvas;
    readonly ComboBox selection=ListBoxFor(),face=ListBoxFor();
    readonly NumericUpDown size=new NumericUpDown{Minimum=8,Maximum=72,Value=20,Anchor=AnchorStyles.Left|AnchorStyles.Right};
    readonly TextBox text=new TextBox{MaxLength=CaptureTitle.Limit,Anchor=AnchorStyles.Left|AnchorStyles.Right};
    readonly ColorField ink=new ColorField(I18n.T("Couleur du texte"),Color.Black),paper=new ColorField(I18n.T("Couleur du fond"),Color.White);
    readonly CheckBox border=Option(I18n.T("Bordure")),arrow=Option(I18n.T("Flèche")),transparent=Option(I18n.T("Fond transparent"));
    readonly Label hint=Caption("");
    readonly Button add=ButtonFor(I18n.T("Ajouter")),remove=ButtonFor(I18n.T("Supprimer")),ok=ButtonFor(I18n.T("Appliquer"));
    bool loading;
    internal List<TextNote> Result {get{return canvas.Items;}}
    static Label Caption(string value){return new Label{Text=value,Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleLeft,UseMnemonic=false};}
    static ComboBox ListBoxFor(){return new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Anchor=AnchorStyles.Left|AnchorStyles.Right};}
    static CheckBox Option(string label){return new CheckBox{Text=label,Dock=DockStyle.Fill};}
    static Button ButtonFor(string label){return new FluentButton{Text=label,Dock=DockStyle.Fill,BackColor=Fluent.Subtle};}
    internal NoteWindow(Shot shot,IEnumerable<TextNote> notes):base(WindowRole.Textes){
        SuspendLayout();Text=I18n.T("Annotations textuelles");
        Font=new Font("Segoe UI",10);StartPosition=FormStartPosition.CenterParent;
        AutoScaleDimensions=new SizeF(96,96);AutoScaleMode=AutoScaleMode.Dpi;AutoScroll=true;
        BackColor=Fluent.Canvas;ClientSize=new Size(1040,660);
        canvas=new NoteCanvas(shot.Image,notes.Select(n=>n.Move(0,0)).ToList());
        var page=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,RowCount=4,MinimumSize=new Size(830,628),Padding=new Padding(14)};
        page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));page.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,340));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute,48));page.RowStyles.Add(new RowStyle(SizeType.Absolute,40));page.RowStyles.Add(new RowStyle(SizeType.Percent,100));page.RowStyles.Add(new RowStyle(SizeType.Absolute,52));
        var intro=Caption(I18n.T("Faites glisser le texte. Pour viser avec la flèche, cliquez sur la cible ou déplacez la pointe."));
        page.Controls.Add(intro,0,1);page.SetColumnSpan(intro,2);
        page.Controls.Add(canvas,0,2);
        var side=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,RowCount=11,Padding=new Padding(9,0,0,0),Margin=Padding.Empty};
        side.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50));side.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50));
        foreach(int h in new[]{40,44,32,40,40,40,42,42,37,37,0})
            side.RowStyles.Add(h==0?new RowStyle(SizeType.Percent,100):new RowStyle(SizeType.Absolute,h));
        side.Controls.Add(selection,0,0);side.SetColumnSpan(selection,2);
        side.Controls.Add(add,0,1);side.Controls.Add(remove,1,1);
        selection.AccessibleName=Text;
        text.AccessibleName=I18n.T("Texte de l’annotation");
        side.Controls.Add(Caption(text.AccessibleName),0,2);side.SetColumnSpan(side.GetControlFromPosition(0,2),2);
        side.Controls.Add(text,0,3);side.SetColumnSpan(text,2);
        face.Items.AddRange(TextNote.Fonts);
        var labels=new[]{I18n.T("Police"),I18n.T("Taille (px)"),I18n.T("Couleur du texte"),I18n.T("Couleur du fond")};
        var fields=new Control[]{face,size,ink,paper};
        for(int i=0;i<fields.Length;i++){
            fields[i].AccessibleName=labels[i];side.Controls.Add(Caption(labels[i]),0,i+4);side.Controls.Add(fields[i],1,i+4);
        }
        side.Controls.Add(border,0,8);side.Controls.Add(arrow,1,8);side.Controls.Add(transparent,0,9);side.SetColumnSpan(transparent,2);
        page.Controls.Add(side,1,2);
        page.Controls.Add(hint,0,3);
        var buttons=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,RowCount=1,Padding=new Padding(9,0,0,0)};
        buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50));buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50));
        var cancel=ButtonFor(I18n.T("Annuler"));cancel.DialogResult=DialogResult.Cancel;
        ok.BackColor=Fluent.Accent;ok.DialogResult=DialogResult.OK;AcceptButton=ok;CancelButton=cancel;
        buttons.Controls.Add(cancel,0,0);buttons.Controls.Add(ok,1,0);page.Controls.Add(buttons,1,3);
        BuildStyles(page,side,buttons);
        Controls.Add(page);
        selection.SelectedIndexChanged+=(s,e)=>{if(!loading)LoadNote(selection.SelectedIndex);};
        canvas.SelectItem=i=>selection.SelectedIndex=i;
        canvas.Changed=RefreshView;
        add.Click+=(s,e)=>NewNote();
        remove.Click+=(s,e)=>{
            int index=canvas.Index;
            original.Remove(canvas.Current);chosen.Remove(canvas.Current);
            Result.RemoveAt(index);Rebuild(Math.Min(Result.Count-1,index));
        };
        text.TextChanged+=UpdateNote;face.SelectedIndexChanged+=UpdateNote;size.ValueChanged+=UpdateNote;
        ink.Changed+=UpdateNote;paper.Changed+=UpdateNote;
        border.CheckedChanged+=UpdateNote;transparent.CheckedChanged+=UpdateNote;arrow.CheckedChanged+=UpdateNote;
        foreach(var n in Result)original[n]=new NoteStyle(n);
        if(Result.Count==0)NewNote();else Rebuild(0);
        Shown+=(s,e)=>{text.Focus();text.SelectAll();};
        ResumeLayout(true);
    }
    void NewNote(){
        var r=canvas.BoundsInPixels;
        var n=new TextNote{Position=new Point(16+Result.Count*14,16+Result.Count*38),Tip=new Point(r.Width/2,r.Height/2)};
        canvas.Fit(n);original[n]=new NoteStyle(n);Result.Add(n);Rebuild(Result.Count-1);text.Focus();text.SelectAll();
    }
    void Rebuild(int index){
        loading=true;selection.Items.Clear();
        for(int i=0;i<Result.Count;i++)selection.Items.Add((i+1)+"  ·  "+Result[i].Text);
        selection.SelectedIndex=index;loading=false;LoadNote(index);
    }
    void LoadNote(int index){
        loading=true;canvas.Index=index;
        var n=canvas.Current??new TextNote();
        text.Text=n.Text;size.Value=n.Size;face.SelectedIndex=n.Face;ink.Value=n.Ink;paper.Value=n.Paper;
        border.Checked=n.Border;arrow.Checked=n.Arrow;transparent.Checked=n.Transparent;
        ShowChoice();loading=false;RefreshView();
    }
    void UpdateNote(object sender,EventArgs e){
        var n=canvas.Current;
        if(loading||n==null)return;
        n.Text=text.Text;n.Face=face.SelectedIndex;n.Size=(int)size.Value;
        n.Ink=ink.Value;n.Paper=paper.Value;n.Border=border.Checked;n.Transparent=transparent.Checked;
        if(arrow.Checked&&!n.Arrow&&n.Tip==Point.Empty)n.Tip=new Point(canvas.BoundsInPixels.Width/2,canvas.BoundsInPixels.Height/2);
        n.Arrow=arrow.Checked;
        loading=true;selection.Items[canvas.Index]=(canvas.Index+1)+"  ·  "+n.Text;loading=false;
        canvas.Fit(n);RefreshView();
    }
    void RefreshView(){
        bool has=canvas.Current!=null;
        foreach(Control c in new Control[]{remove,text,size,face,ink,arrow,transparent,border,selection})c.Enabled=has;
        paper.Enabled=has&&!transparent.Checked;
        bool valid=!has||(ink.Valid&&(transparent.Checked||paper.Valid)&&!text.Text.Any(char.IsControl));
        bool fits=Result.All(n=>n.Fits(canvas.BoundsInPixels));
        ok.Enabled=valid&&fits;
        add.Enabled=ok.Enabled&&Result.Count<TextNote.Maximum;
        hint.ForeColor=ok.Enabled?Fluent.Subtle:Fluent.Danger;
        hint.Text=!valid?I18n.T("Vérifiez le texte et les couleurs."):has&&text.Text.Trim().Length==0?I18n.T("Texte de l’annotation"):
            !fits?TextNote.FitMessage:I18n.T("Visible dans Annotes uniquement. Pour cacher des données, utilisez un masque.");
        RefreshStyles();canvas.Invalidate();
    }
}
