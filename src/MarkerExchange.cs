using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

enum MarkerAction { Add, Keep, Replace, Copy }

sealed class MarkerTransfer {
    internal readonly string Name,LocalName,CopyName;
    internal readonly MarkerStyle Style,LocalStyle;
    internal readonly MarkerAction Action;
    internal readonly bool HasCopy;
    internal bool Conflict {get{return LocalStyle!=null&&LocalStyle.Encode()!=Style.Encode();}}
    internal bool Skipped {get{return Action==MarkerAction.Keep;}}
    internal string Target {get{return Action==MarkerAction.Copy?CopyName:LocalName??Name;}}
    internal MarkerTransfer(string name,MarkerStyle style,string localName=null,MarkerStyle localStyle=null,
        string copyName=null,MarkerAction action=MarkerAction.Add,bool hasCopy=false){
        Name=name;Style=style;LocalName=localName;LocalStyle=localStyle;CopyName=copyName;Action=action;HasCopy=hasCopy;
    }
    internal MarkerTransfer Resolve(MarkerAction action){
        if(!Conflict||(action!=MarkerAction.Keep&&action!=MarkerAction.Replace&&action!=MarkerAction.Copy))
            throw new InvalidOperationException(I18n.T("Ce choix nécessite deux styles différents de même nom."));
        return new MarkerTransfer(Name,Style,LocalName,LocalStyle,CopyName,action,HasCopy);
    }
}

sealed partial class MarkerLibrary {
    internal static string ExchangeFilter { get { return I18n.T("Styles de repères ClickBadge (*.cbstyles)|*.cbstyles"); } }
    const string ExchangeHeader="ClickBadge-Styles/1";
    internal MarkerTransfer[] ExportList(){
        return items.Select(p=>new MarkerTransfer(p.Key,p.Value)).ToArray();
    }
    static string ExchangePath(string path){
        path=Path.GetFullPath(path);
        if(!String.Equals(Path.GetExtension(path),".cbstyles",StringComparison.OrdinalIgnoreCase)||
            path.IndexOf(':',2)>=0||path.StartsWith(@"\\?\",StringComparison.Ordinal)||path.StartsWith(@"\\.\",StringComparison.Ordinal))
            throw new InvalidDataException(I18n.T("Choisissez un fichier .cbstyles."));
        return path;
    }
    internal static void Export(string path,MarkerTransfer[] selection){
        path=ExchangePath(path);
        if(selection.Length==0)throw new InvalidOperationException(I18n.T("Cochez au moins un style."));
        string data=ExchangeHeader+"\t"+selection.Length.ToString(CultureInfo.InvariantCulture)+"\n"+
            String.Concat(selection.Select(p=>p.Name+"\t"+p.Style.Encode()+"\n"));
        byte[] bytes=Utf8.GetBytes(data);
        if(bytes.Length>MaxBytes+128)throw new InvalidDataException(I18n.T("Sélection trop volumineuse."));
        string temporary=Path.Combine(Path.GetDirectoryName(path),Guid.NewGuid().ToString("N")+".tmp");
        bool created=false;
        try{
            using(var output=new FileStream(temporary,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
                created=true;output.Write(bytes,0,bytes.Length);output.Flush(true);
            }
            File.Move(temporary,path);created=false;
        }finally{if(created)File.Delete(temporary);}
    }
    static SortedDictionary<string,MarkerStyle> ReadExchange(string path){
        path=ExchangePath(path);
        if((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException();
        string text;
        using(var file=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read)){
            if(file.Length==0||file.Length>MaxBytes+128)throw new InvalidDataException();
            using(var reader=new StreamReader(file,Utf8,false))text=reader.ReadToEnd();
        }
        if(!text.EndsWith("\n",StringComparison.Ordinal))throw new InvalidDataException();
        var result=new SortedDictionary<string,MarkerStyle>(StringComparer.OrdinalIgnoreCase);
        using(var reader=new StringReader(text)){
            string[] header=reader.ReadLine().Split('\t');
            int count;
            if(header.Length!=2||header[0]!=ExchangeHeader||
                !Int32.TryParse(header[1],NumberStyles.None,CultureInfo.InvariantCulture,out count)||
                count<=0||count>text.Length/32)throw new InvalidDataException();
            ReadEntries(reader,result,true);
            if(result.Count!=count)throw new InvalidDataException();
        }
        return result;
    }
    internal MarkerTransfer[] PreviewImport(string path){
        var incoming=ReadExchange(path);
        var preference=MarkerConflictPreference.Load();
        var reserved=new HashSet<string>(incoming.Keys,StringComparer.OrdinalIgnoreCase);
        var names=items.Keys.ToDictionary(n=>n,StringComparer.OrdinalIgnoreCase);
        var result=new List<MarkerTransfer>();
        foreach(var pair in incoming){
            string local;
            if(!names.TryGetValue(pair.Key,out local)){
                result.Add(new MarkerTransfer(pair.Key,pair.Value));
                continue;
            }
            var existing=items[local];
            if(existing.Encode()==pair.Value.Encode()){
                result.Add(new MarkerTransfer(pair.Key,pair.Value,local,existing,null,MarkerAction.Keep));
                continue;
            }
            string target;
            bool hasCopy=false;
            for(int index=2;;index++){
                string suffix=" ("+index.ToString(CultureInfo.InvariantCulture)+")";
                int length=Math.Min(NameLength-suffix.Length,pair.Key.Length);
                if(Char.IsHighSurrogate(pair.Key[length-1]))length--;
                target=pair.Key.Substring(0,length).TrimEnd()+suffix;
                MarkerStyle found;
                if(items.TryGetValue(target,out found)){
                    if(found.Encode()==pair.Value.Encode())hasCopy=true;
                }else if(reserved.Add(target))break;
            }
            var action=hasCopy&&preference==MarkerAction.Copy?MarkerAction.Keep:preference;
            result.Add(new MarkerTransfer(pair.Key,pair.Value,local,existing,target,action,hasCopy));
        }
        return result.ToArray();
    }
    internal void Import(MarkerTransfer[] selection){
        if(selection.Length==0)throw new InvalidOperationException(I18n.T("Cochez au moins un style."));
        var next=new SortedDictionary<string,MarkerStyle>(items,items.Comparer);
        var targets=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach(var entry in selection){
            string name=ValidName(entry.Target);
            if(!targets.Add(name)||entry.Skipped)throw new InvalidOperationException(I18n.T("Ce style est déjà présent."));
            if(entry.Action==MarkerAction.Replace){
                MarkerStyle local;
                if(!entry.Conflict||!items.TryGetValue(name,out local)||entry.LocalStyle.Encode()!=local.Encode())
                    throw new InvalidOperationException(I18n.T("Le style à remplacer a changé. Rouvrez l’import."));
                next[name]=entry.Style;
            }else{
                if(next.ContainsKey(name))throw new InvalidOperationException(I18n.T("Ce style existe déjà. Rouvrez l’import."));
                next.Add(name,entry.Style);
            }
        }
        var previous=new SortedDictionary<string,MarkerStyle>(items.Comparer);
        foreach(string name in targets)previous.Add(name,items.ContainsKey(name)?items[name]:null);
        Commit(next,PushImport(previous));
    }
}

sealed partial class MarkerWindow {
    void ExchangeStyles(bool import){
        if(library==null||naming)return;
        MarkerTransfer[] rows;
        if(import){
            using(var file=new OpenFileDialog{Title=I18n.T("Ouvrir des styles de repères"),Filter=MarkerLibrary.ExchangeFilter,
                RestoreDirectory=true,CheckFileExists=true,Multiselect=false}){
                if(file.ShowDialog(this)!=DialogResult.OK)return;
                try{rows=library.PreviewImport(file.FileName);}
                catch(Exception ex){
                    if(!StorageError(ex)&&!(ex is NotSupportedException))throw;
                    MessageBox.Show(this,I18n.T("Fichier .cbstyles inaccessible, incomplet ou incompatible. Aucun style importé."),
                        I18n.T("Import de styles"),MessageBoxButtons.OK,MessageBoxIcon.Warning);
                    return;
                }
            }
        }else rows=library.ExportList();
        using(var dialog=new MarkerExchangeWindow(library,rows,import,SelectedName)){
            if(dialog.ShowDialog(this)!=DialogResult.OK)return;
            if(import)ListStyles(SelectedName);
            hint.Text=import?dialog.Count+(dialog.Count>1?I18n.T(" styles importés."):I18n.T(" style importé."))+I18n.T(" Choisissez un style dans la liste."):
                dialog.Count+(dialog.Count>1?I18n.T(" styles exportés."):I18n.T(" style exporté."))+I18n.T(" Le fichier est prêt à partager.");
        }
    }
}

sealed class MarkerExchangeWindow : FluentForm {
    internal static string Keep { get { return I18n.T("Conserver"); } }
    internal static string Replace { get { return I18n.T("Remplacer"); } }
    internal static string Copy { get { return I18n.T("Créer une copie"); } }
    readonly MarkerLibrary library;
    readonly MarkerTransfer[] choices;
    readonly ContextMenuStrip conflictMenu;
    readonly Button allConflicts;
    readonly PictureBox localPreview=new PictureBox{Dock=DockStyle.Fill,SizeMode=PictureBoxSizeMode.Zoom,AccessibleName=I18n.T("Style existant")};
    readonly Label localLabel=Caption(I18n.T("Existant")),incomingLabel=Caption(I18n.T("Reçu"));
    readonly TableLayoutPanel comparison=new TableLayoutPanel{Dock=DockStyle.Fill,RowCount=2,ColumnCount=2};
    MarkerTransfer[] rows;
    readonly ComboBox history;
    readonly bool import,undo;
    readonly DataGridView grid=new DataGridView();
    readonly PictureBox preview=new PictureBox{Dock=DockStyle.Fill,SizeMode=PictureBoxSizeMode.Zoom};
    readonly Label summary=Caption(""),details=Caption("");
    readonly Button accept;
    bool updating;
    internal int Count {get;private set;}
    static Label Caption(string text){
        return new Label{Text=text,UseMnemonic=false,AutoEllipsis=true,Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleLeft};
    }
    static Button ActionFor(string label,Color color,EventHandler action){
        var button=new FluentButton{Text=label,BackColor=color,ForeColor=Color.White,AutoSize=true,
            AutoSizeMode=AutoSizeMode.GrowAndShrink,Padding=new Padding(9,4,9,4),Anchor=AnchorStyles.Left,Cursor=Cursors.Hand};
        button.Click+=action;return button;
    }
    internal MarkerExchangeWindow(MarkerLibrary book,MarkerTransfer[] entries,bool importing,string selected=null,bool undoing=false)
        :base(WindowRole.PartageStyles){
        library=book;rows=entries;choices=entries.ToArray();import=importing;undo=undoing;
        SuspendLayout();
        string title=undo?I18n.T("Historique des imports (")+book.UndoCount+")":import?I18n.T("Importer des styles"):I18n.T("Exporter des styles");
        Text="ClickBadge   •   "+title;
        Font=new Font("Segoe UI",10);StartPosition=FormStartPosition.CenterParent;
        AutoScaleDimensions=new SizeF(96,96);AutoScaleMode=AutoScaleMode.Dpi;AutoScroll=true;
        BackColor=Fluent.Canvas;ClientSize=new Size(734,508);
        var page=new TableLayoutPanel{Dock=DockStyle.Fill,Padding=new Padding(16,10,16,10),RowCount=7,ColumnCount=1,MinimumSize=new Size(630,431)};
        page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        foreach(int h in new[]{40,44,0,45,95,34,48})
            page.RowStyles.Add(h==0?new RowStyle(SizeType.Percent,100):new RowStyle(SizeType.Absolute,h));
        var heading=Caption(title);heading.Font=new Font("Segoe UI",16,FontStyle.Bold);
        page.Controls.Add(heading,0,0);
        int conflicts=import?rows.Count(r=>r.Conflict):0;
        string instructions=conflicts>1?I18n.T("Choisissez une action pour tous les conflits, puis ajustez chaque ligne dans la colonne Action."):
            conflicts==1?I18n.T("Comparez les deux styles, puis choisissez une action pour le conflit."):
            I18n.T("Vérifiez les styles à importer. Les styles identiques de même nom sont ignorés.");
        if(undo){
            var range=new TableLayoutPanel{Dock=DockStyle.Fill,Margin=Padding.Empty,ColumnCount=2,RowCount=1};
            range.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            range.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
            range.RowStyles.Add(new RowStyle(SizeType.Percent,100));
            var label=Caption(I18n.T("Imports à annuler"));label.AutoSize=true;
            history=new FluentComboBox{DropDownStyle=ComboBoxStyle.DropDownList,AccessibleName=label.Text,
                Anchor=AnchorStyles.Left|AnchorStyles.Right,MaxDropDownItems=10};
            for(int i=0;i<book.UndoCount;i++)history.Items.Add(book.HistoryLabel(i));
            history.SelectedIndex=0;
            range.Controls.Add(label,0,0);range.Controls.Add(history,1,0);page.Controls.Add(range,0,1);
        }else page.Controls.Add(Caption(import?instructions:
            I18n.T("Cochez les styles enregistrés à partager. Le fichier contient leurs noms et leurs réglages en clair. Vérifiez les noms avant de le transmettre.")),0,1);
        grid.Dock=DockStyle.Fill;grid.AllowUserToAddRows=grid.AllowUserToDeleteRows=grid.AllowUserToResizeRows=false;
        grid.EnableHeadersVisualStyles=false;
        grid.AllowUserToOrderColumns=grid.RowHeadersVisible=grid.MultiSelect=false;
        grid.SelectionMode=DataGridViewSelectionMode.FullRowSelect;grid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
        grid.DefaultCellStyle.Padding=new Padding(4,0,4,0);
        grid.ColumnHeadersHeightSizeMode=DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        grid.ColumnHeadersDefaultCellStyle.Padding=new Padding(3,5,3,5);
        grid.AccessibleName=I18n.T("Styles de repères");
        grid.Columns.Add(new DataGridViewCheckBoxColumn{HeaderText=I18n.T("Choix"),FillWeight=12});
        grid.Columns.Add(new DataGridViewTextBoxColumn{HeaderText=import?I18n.T("Nom reçu"):I18n.T("Style enregistré"),ReadOnly=true,FillWeight=import?30:42});
        grid.Columns.Add(new DataGridViewTextBoxColumn{HeaderText=import?I18n.T("Nom local"):I18n.T("Cercle et badge"),ReadOnly=true,FillWeight=import?32:26});
        grid.Columns.Add(new DataGridViewTextBoxColumn{HeaderText=import?I18n.T("Action"):I18n.T("Taille"),FillWeight=import?28:20});
        if(undo){
            grid.ReadOnly=true;
            grid.Columns[0].Visible=false;
            grid.Columns[1].HeaderText=I18n.T("Style concerné");
            grid.Columns[2].HeaderText=I18n.T("Taille");
            grid.Columns[3].HeaderText=I18n.T("Action");
        }
        foreach(DataGridViewColumn column in grid.Columns)column.SortMode=DataGridViewColumnSortMode.NotSortable;
        int first=-1;
        if(!undo)foreach(var entry in rows){
            var style=entry.Style;
            bool chosen=!entry.Skipped&&(import||entry.Name==selected||rows.Length==1);
            string state=entry.Skipped?I18n.T("Déjà présent"):I18n.T("Nouveau");
            int index=grid.Rows.Add(chosen,entry.Name,import?entry.Target:OpaqueColor.Hex(style.Ring)+"  "+OpaqueColor.Hex(style.Fill),
                import?state:style.Percent+" %");
            if(chosen&&first<0)first=index;
            var row=grid.Rows[index];
            row.Cells[1].ToolTipText=entry.Name;
            if(import)row.Cells[2].ToolTipText=entry.Target;
            if(import&&entry.Conflict){
                var cell=new DataGridViewComboBoxCell{FlatStyle=FlatStyle.Flat,DisplayStyle=DataGridViewComboBoxDisplayStyle.ComboBox};
                cell.Items.AddRange(Keep,Replace,Copy);
                row.Cells[3]=cell;
                SetAction(index,entry.Action);
                if(entry.HasCopy)cell.ToolTipText=I18n.T("Une copie identique existe déjà.");
            }else{
                row.Cells[3].ReadOnly=true;
                if(entry.Skipped){row.ReadOnly=true;row.DefaultCellStyle.ForeColor=Fluent.Disabled;}
            }
        }
        page.Controls.Add(grid,0,2);
        var tools=new TableLayoutPanel{Dock=DockStyle.Fill,Margin=Padding.Empty,ColumnCount=4,RowCount=1};
        tools.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        for(int i=1;i<4;i++)tools.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tools.RowStyles.Add(new RowStyle(SizeType.Percent,100));
        tools.Controls.Add(summary,0,0);
        if(conflicts>1){
            conflictMenu=new ContextMenuStrip();
            conflictMenu.Items.Add(Keep,null,(s,e)=>ApplyToConflicts(MarkerAction.Keep));
            conflictMenu.Items.Add(Replace,null,(s,e)=>ApplyToConflicts(MarkerAction.Replace));
            conflictMenu.Items.Add(Copy,null,(s,e)=>ApplyToConflicts(MarkerAction.Copy));
            allConflicts=ActionFor(I18n.T("Tous les conflits (")+conflicts+") ▾",Fluent.Ink,
                (s,e)=>conflictMenu.Show(allConflicts,0,allConflicts.Height));
            allConflicts.AccessibleName=I18n.T("Appliquer à tous les conflits");
            allConflicts.AccessibleDescription=I18n.T("Les choix restent modifiables dans la colonne Action jusqu’à la confirmation.");
            tools.Controls.Add(allConflicts,1,0);
            Disposed+=(s,e)=>conflictMenu.Dispose();
        }
        if(undo){
            localLabel.Text=I18n.T("Actuel");incomingLabel.Text=I18n.T("Après restauration");
            localPreview.AccessibleName=I18n.T("Style actuel");
        }else{
            tools.Controls.Add(ActionFor(I18n.T("Tout cocher"),Fluent.Ink,(s,e)=>SelectStyles(true)),2,0);
            tools.Controls.Add(ActionFor(I18n.T("Tout décocher"),Fluent.Ink,(s,e)=>SelectStyles(false)),3,0);
        }
        page.Controls.Add(tools,0,3);
        preview.AccessibleName=I18n.T("Aperçu du style actif");
        comparison.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50));
        comparison.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50));
        comparison.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        comparison.RowStyles.Add(new RowStyle(SizeType.Percent,100));
        localLabel.AutoSize=incomingLabel.AutoSize=true;
        comparison.Controls.Add(localLabel,0,0);comparison.Controls.Add(incomingLabel,1,0);
        comparison.Controls.Add(localPreview,0,1);comparison.Controls.Add(preview,1,1);
        comparison.Margin=Padding.Empty;
        page.Controls.Add(comparison,0,4);page.Controls.Add(details,0,5);
        var actions=new FlowLayoutPanel{Dock=DockStyle.Fill,WrapContents=false,FlowDirection=FlowDirection.RightToLeft,Margin=Padding.Empty};
        accept=ActionFor(undo?I18n.T("Annuler cet import"):import?I18n.T("Importer"):I18n.T("Exporter…"),undo?Fluent.Danger:Fluent.Success,(s,e)=>Confirm());
        var cancel=ActionFor(undo?I18n.T("Retour"):I18n.T("Annuler"),Fluent.Ink,(s,e)=>DialogResult=DialogResult.Cancel);
        actions.Controls.AddRange(new Control[]{accept,cancel});page.Controls.Add(actions,0,6);
        Controls.Add(page);AcceptButton=undo?cancel:accept;CancelButton=cancel;
        grid.CurrentCellDirtyStateChanged+=(s,e)=>{if(grid.IsCurrentCellDirty)grid.CommitEdit(DataGridViewDataErrorContexts.Commit);};
        grid.CellValueChanged+=(s,e)=>{
            int i=e.RowIndex;
            if(undo||updating||i<0)return;
            var cells=grid.Rows[i].Cells;
            if(rows[i].Conflict){
                if(e.ColumnIndex==3){
                    string value=cells[3].Value as string;
                    SetAction(i,value==Replace?MarkerAction.Replace:value==Copy?MarkerAction.Copy:MarkerAction.Keep);
                }else if(e.ColumnIndex==0)SetAction(i,(bool)cells[0].Value?MarkerAction.Copy:MarkerAction.Keep);
            }
            RefreshCount();
        };
        grid.CurrentCellChanged+=(s,e)=>{if(!updating)ShowStyle();};
        if(undo){
            history.SelectedIndexChanged+=(s,e)=>RefreshUndo();
            RefreshUndo();
        }
        Shown+=(s,e)=>{
            foreach(DataGridViewRow row in grid.Rows)row.Height=grid.Font.Height+14;
            if(rows.Length>0)grid.CurrentCell=grid.Rows[Math.Max(0,first)].Cells[1];
            ShowStyle();RefreshCount();grid.Focus();
        };
        Disposed+=(s,e)=>{
            if(preview.Image!=null)preview.Image.Dispose();
            if(localPreview.Image!=null)localPreview.Image.Dispose();
        };
        RefreshCount();ResumeLayout(true);
    }
    void RefreshUndo(){
        int count=history.SelectedIndex+1;
        if(count==0)return;
        updating=true;
        grid.SuspendLayout();
        try{
            grid.Rows.Clear();
            rows=library.UndoPreview(count);
            foreach(var entry in rows){
                string size=entry.Style.Percent+" %";
                if(entry.Conflict)size=entry.LocalStyle.Percent+" % → "+size;
                int id=grid.Rows.Add(false,entry.Name,size,entry.Conflict?I18n.T("Restaurer"):I18n.T("Supprimer"));
                var row=grid.Rows[id];
                row.Height=grid.Font.Height+14;
                row.Cells[1].ToolTipText=entry.Name;
                var action=row.Cells[3];
                action.Style.ForeColor=action.Style.SelectionForeColor=entry.Conflict?Fluent.Accent:Fluent.Danger;
            }
            if(rows.Length>0)grid.CurrentCell=grid.Rows[0].Cells[1];
        }finally{grid.ResumeLayout();updating=false;}
        int restore=rows.Count(r=>r.Conflict),remove=rows.Length-restore;
        summary.Text=rows.Length==0?I18n.T("Aucun changement de style. Seul l’historique sera modifié."):
            restore+(restore==1?I18n.T(" style à restaurer"):I18n.T(" styles à restaurer"))+"   •   "+
            remove+(remove==1?I18n.T(" style à supprimer"):I18n.T(" styles à supprimer"));
        accept.Text=count==1?I18n.T("Annuler cet import"):String.Format(I18n.T("Annuler {0} imports"),count);
        if(rows.Length==0){
            Render(preview,null);Render(localPreview,null);
            localLabel.Visible=incomingLabel.Visible=localPreview.Visible=false;
            details.Text="";
        }else ShowStyle();
    }
    void SetAction(int index,MarkerAction action){
        bool wasUpdating=updating;
        updating=true;
        try{
            var entry=choices[index]=rows[index].Resolve(action);
            var cells=grid.Rows[index].Cells;
            cells[0].Value=!entry.Skipped;
            cells[2].ToolTipText=entry.Target;
            cells[2].Value=entry.Target;
            cells[3].Value=action==MarkerAction.Replace?Replace:action==MarkerAction.Copy?Copy:Keep;
            var color=action==MarkerAction.Replace?Fluent.Danger:action==MarkerAction.Copy?Fluent.Accent:Fluent.Ink;
            cells[3].Style.ForeColor=cells[3].Style.SelectionForeColor=color;
        }finally{updating=wasUpdating;}
    }
    static void Render(PictureBox box,MarkerStyle style){
        var old=box.Image;
        box.Image=style==null?null:MarkerWindow.Sample(style,null);
        if(old!=null)old.Dispose();
    }
    void ShowStyle(){
        if(grid.CurrentRow==null||Disposing||IsDisposed)return;
        var entry=rows[grid.CurrentRow.Index];
        var style=entry.Style;
        bool compare=entry.Conflict;
        comparison.SuspendLayout();
        localLabel.Visible=incomingLabel.Visible=localPreview.Visible=compare;
        comparison.ColumnStyles[0].Width=compare?50:0;
        comparison.ColumnStyles[1].Width=compare?50:100;
        comparison.ResumeLayout(true);
        Render(preview,style);Render(localPreview,compare?entry.LocalStyle:null);
        details.Text=(compare?(undo?I18n.T("Restauré   •   "):I18n.T("Reçu   •   ")):"")+I18n.T("Cercle ")+OpaqueColor.Hex(style.Ring)+"   •   "+style.Thickness+I18n.T(" px   •   Fond ")+OpaqueColor.Hex(style.Fill)+
            I18n.T("   •   Numéro ")+OpaqueColor.Hex(style.Ink)+(style.Automatic?" (auto)":"")+"   •   "+style.Percent+" %";
    }
    void ApplyToConflicts(MarkerAction action){
        if(!grid.EndEdit())return;
        updating=true;
        try{
            for(int i=0;i<rows.Length;i++)
                if(rows[i].Conflict)SetAction(i,action);
        }finally{updating=false;RefreshCount();}
    }
    internal void SelectStyles(bool value){
        updating=true;
        try{
            for(int i=0;i<rows.Length;i++){
                if(rows[i].Conflict){
                    if(!value)SetAction(i,MarkerAction.Keep);
                    else if(choices[i].Skipped&&!rows[i].HasCopy)SetAction(i,MarkerAction.Copy);
                }else if(!rows[i].Skipped)grid.Rows[i].Cells[0].Value=value;
            }
        }finally{updating=false;RefreshCount();}
    }
    internal MarkerTransfer[] Selection(){
        return choices.Where((entry,i)=>!entry.Skipped&&(bool)grid.Rows[i].Cells[0].Value).ToArray();
    }
    void RefreshCount(){
        if(undo)return;
        var selected=Selection();
        Count=selected.Length;
        int replaced=selected.Count(x=>x.Action==MarkerAction.Replace);
        summary.Text=import&&rows.All(r=>r.Skipped&&!r.Conflict)?I18n.T("Tous ces styles sont déjà présents."):
            Count+(Count==1?I18n.T(" style coché sur "):I18n.T(" styles cochés sur "))+rows.Length;
        if(import){
            accept.Text=replaced>0?I18n.T("Importer et remplacer (")+replaced+")":I18n.T("Importer");
            accept.BackColor=replaced>0?Fluent.Danger:Fluent.Success;
        }
        accept.Enabled=Count!=0;
    }
    void Confirm(){
        if(!grid.EndEdit())return;
        var selected=undo?rows:Selection();
        int count=undo?history.SelectedIndex+1:selected.Length;
        if(count==0)return;
        try{
            if(undo)library.UndoImport(count);
            else if(import)library.Import(selected);
            else using(var dialog=new SaveFileDialog{Title=I18n.T("Créer un fichier de styles"),Filter=MarkerLibrary.ExchangeFilter,
                DefaultExt="cbstyles",AddExtension=true,RestoreDirectory=true,FileName="Styles-ClickBadge.cbstyles",OverwritePrompt=false}){
                if(dialog.ShowDialog(this)!=DialogResult.OK)return;
                MarkerLibrary.Export(dialog.FileName,selected);
            }
            Count=count;DialogResult=DialogResult.OK;
        }catch(Exception ex){
            if(!MarkerWindow.StorageError(ex)&&!(ex is InvalidOperationException)&&!(ex is NotSupportedException))throw;
            string message=ex is InvalidOperationException?ex.Message:undo?I18n.T("Annulation impossible. La bibliothèque reste inchangée."):import?I18n.T("Import impossible. La bibliothèque reste inchangée."):
                I18n.T("Export impossible. Choisissez un nom de fichier .cbstyles disponible dans un dossier accessible en écriture.");
            MessageBox.Show(this,message,I18n.T("Styles de repères"),MessageBoxButtons.OK,MessageBoxIcon.Warning);
        }
    }
}
