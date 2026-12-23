using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

sealed class MarkerTransfer {
    internal readonly string Name,Target;
    internal readonly MarkerStyle Style;
    internal readonly bool Duplicate;
    internal MarkerTransfer(string name,MarkerStyle style,string target,bool duplicate=false){
        Name=name;Style=style;Target=target;Duplicate=duplicate;
    }
}

sealed partial class MarkerLibrary {
    internal const string ExchangeFilter="Styles de repères ClickBadge (*.cbstyles)|*.cbstyles";
    const string ExchangeHeader="ClickBadge-Styles/1";
    internal MarkerTransfer[] ExportList(){
        return items.Select(p=>new MarkerTransfer(p.Key,p.Value,p.Key)).ToArray();
    }
    static string ExchangePath(string path){
        path=Path.GetFullPath(path);
        if(!String.Equals(Path.GetExtension(path),".cbstyles",StringComparison.OrdinalIgnoreCase)||
            path.IndexOf(':',2)>=0||path.StartsWith(@"\\?\",StringComparison.Ordinal)||path.StartsWith(@"\\.\",StringComparison.Ordinal))
            throw new InvalidDataException("Choisissez un fichier .cbstyles.");
        return path;
    }
    internal static void Export(string path,MarkerTransfer[] selection){
        path=ExchangePath(path);
        if(selection.Length==0)throw new InvalidOperationException("Cochez au moins un style.");
        string data=ExchangeHeader+"\t"+selection.Length.ToString(CultureInfo.InvariantCulture)+"\n"+
            String.Concat(selection.Select(p=>p.Name+"\t"+p.Style.Encode()+"\n"));
        byte[] bytes=Utf8.GetBytes(data);
        if(bytes.Length>MaxBytes+128)throw new InvalidDataException("Sélection trop volumineuse.");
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
        var reserved=new HashSet<string>(incoming.Keys,StringComparer.OrdinalIgnoreCase);
        var result=new List<MarkerTransfer>();
        foreach(var pair in incoming){
            string target=pair.Key;
            bool duplicate=false;
            for(int index=2;;index++){
                MarkerStyle found;
                if(items.TryGetValue(target,out found)){
                    if(found.Encode()==pair.Value.Encode()){duplicate=true;break;}
                }else if(target==pair.Key||reserved.Add(target))break;
                string suffix=" ("+index.ToString(CultureInfo.InvariantCulture)+")";
                int length=Math.Min(NameLength-suffix.Length,pair.Key.Length);
                if(Char.IsHighSurrogate(pair.Key[length-1]))length--;
                target=pair.Key.Substring(0,length).TrimEnd()+suffix;
            }
            result.Add(new MarkerTransfer(pair.Key,pair.Value,target,duplicate));
        }
        return result.ToArray();
    }
    internal void Import(MarkerTransfer[] selection){
        if(selection.Length==0)throw new InvalidOperationException("Cochez au moins un style.");
        var next=new SortedDictionary<string,MarkerStyle>(items,items.Comparer);
        foreach(var entry in selection){
            string name=ValidName(entry.Target);
            if(entry.Duplicate||next.ContainsKey(name))throw new InvalidOperationException("Ce style existe déjà. Rouvrez l’import.");
            next.Add(name,entry.Style);
        }
        Commit(next);
    }
}

sealed partial class MarkerWindow {
    void ExchangeStyles(bool import){
        if(library==null||naming)return;
        MarkerTransfer[] rows;
        if(import){
            using(var file=new OpenFileDialog{Title="Ouvrir des styles de repères",Filter=MarkerLibrary.ExchangeFilter,
                RestoreDirectory=true,CheckFileExists=true,Multiselect=false}){
                if(file.ShowDialog(this)!=DialogResult.OK)return;
                try{rows=library.PreviewImport(file.FileName);}
                catch(Exception ex){
                    if(!StorageError(ex)&&!(ex is NotSupportedException))throw;
                    MessageBox.Show(this,"Fichier .cbstyles inaccessible, incomplet ou incompatible. Aucun style importé.",
                        "Import de styles",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                    return;
                }
            }
        }else rows=library.ExportList();
        using(var dialog=new MarkerExchangeWindow(library,rows,import,SelectedName)){
            if(dialog.ShowDialog(this)!=DialogResult.OK)return;
            if(import)ListStyles(SelectedName);
            hint.Text=import?dialog.Count+(dialog.Count>1?" styles importés.":" style importé.")+" Choisissez un style dans la liste.":
                dialog.Count+(dialog.Count>1?" styles exportés.":" style exporté.")+" Le fichier est prêt à partager.";
        }
    }
}

sealed class MarkerExchangeWindow : FluentForm {
    readonly MarkerLibrary library;
    readonly MarkerTransfer[] rows;
    readonly bool import;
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
    internal MarkerExchangeWindow(MarkerLibrary book,MarkerTransfer[] entries,bool importing,string selected=null)
        :base(WindowRole.PartageStyles){
        library=book;rows=entries;import=importing;
        SuspendLayout();
        string title=import?"Importer des styles":"Exporter des styles";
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
        page.Controls.Add(Caption(import?"Vérifiez les noms proposés. Les styles existants sont conservés. Les doublons identiques sont ignorés.":
            "Cochez les styles enregistrés à partager. Le fichier contient leurs noms et leurs réglages en clair. Vérifiez les noms avant de le transmettre."),0,1);
        grid.Dock=DockStyle.Fill;grid.AllowUserToAddRows=grid.AllowUserToDeleteRows=grid.AllowUserToResizeRows=false;
        grid.EnableHeadersVisualStyles=false;
        grid.AllowUserToOrderColumns=grid.RowHeadersVisible=grid.MultiSelect=false;
        grid.SelectionMode=DataGridViewSelectionMode.FullRowSelect;grid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
        grid.DefaultCellStyle.Padding=new Padding(4,0,4,0);
        grid.ColumnHeadersHeightSizeMode=DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        grid.ColumnHeadersDefaultCellStyle.Padding=new Padding(3,5,3,5);
        grid.AccessibleName="Styles de repères";
        grid.Columns.Add(new DataGridViewCheckBoxColumn{HeaderText="Choix",FillWeight=12});
        grid.Columns.Add(new DataGridViewTextBoxColumn{HeaderText=import?"Nom reçu":"Style enregistré",ReadOnly=true,FillWeight=import?30:42});
        grid.Columns.Add(new DataGridViewTextBoxColumn{HeaderText=import?"Nom local":"Cercle et badge",ReadOnly=true,FillWeight=import?32:26});
        grid.Columns.Add(new DataGridViewTextBoxColumn{HeaderText=import?"État":"Taille",ReadOnly=true,FillWeight=import?26:20});
        foreach(DataGridViewColumn column in grid.Columns)column.SortMode=DataGridViewColumnSortMode.NotSortable;
        int first=-1;
        foreach(var entry in rows){
            var style=entry.Style;
            bool chosen=!entry.Duplicate&&(import||entry.Name==selected||rows.Length==1);
            string state=entry.Duplicate?"Déjà présent":entry.Target==entry.Name?"Nouveau":"Copie renommée";
            int index=grid.Rows.Add(chosen,entry.Name,import?entry.Target:OpaqueColor.Hex(style.Ring)+"  "+OpaqueColor.Hex(style.Fill),
                import?state:style.Percent+" %");
            if(chosen&&first<0)first=index;
            var row=grid.Rows[index];
            row.Cells[1].ToolTipText=entry.Name;
            if(import)row.Cells[2].ToolTipText=entry.Target;
            if(entry.Duplicate){row.ReadOnly=true;row.DefaultCellStyle.ForeColor=Fluent.Disabled;}
            else if(import&&entry.Name!=entry.Target)row.DefaultCellStyle.ForeColor=Fluent.Success;
        }
        page.Controls.Add(grid,0,2);
        var tools=new TableLayoutPanel{Dock=DockStyle.Fill,Margin=Padding.Empty,ColumnCount=3,RowCount=1};
        tools.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        tools.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));tools.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tools.RowStyles.Add(new RowStyle(SizeType.Percent,100));
        tools.Controls.Add(summary,0,0);
        tools.Controls.Add(ActionFor("Tout cocher",Fluent.Ink,(s,e)=>SelectStyles(true)),1,0);
        tools.Controls.Add(ActionFor("Tout décocher",Fluent.Ink,(s,e)=>SelectStyles(false)),2,0);
        page.Controls.Add(tools,0,3);
        preview.AccessibleName="Aperçu du style actif";
        page.Controls.Add(preview,0,4);page.Controls.Add(details,0,5);
        var actions=new FlowLayoutPanel{Dock=DockStyle.Fill,WrapContents=false,FlowDirection=FlowDirection.RightToLeft,Margin=Padding.Empty};
        accept=ActionFor(import?"Importer":"Exporter…",Fluent.Success,(s,e)=>Confirm());
        var cancel=ActionFor("Annuler",Fluent.Ink,(s,e)=>DialogResult=DialogResult.Cancel);
        actions.Controls.AddRange(new Control[]{accept,cancel});page.Controls.Add(actions,0,6);
        Controls.Add(page);AcceptButton=accept;CancelButton=cancel;
        grid.CurrentCellDirtyStateChanged+=(s,e)=>{if(grid.IsCurrentCellDirty)grid.CommitEdit(DataGridViewDataErrorContexts.Commit);};
        grid.CellValueChanged+=(s,e)=>{if(!updating&&e.RowIndex>=0&&e.ColumnIndex==0)RefreshCount();};
        grid.CurrentCellChanged+=(s,e)=>ShowStyle();
        Shown+=(s,e)=>{
            foreach(DataGridViewRow row in grid.Rows)row.Height=grid.Font.Height+14;
            if(rows.Length>0)grid.CurrentCell=grid.Rows[Math.Max(0,first)].Cells[1];
            ShowStyle();RefreshCount();grid.Focus();
        };
        Disposed+=(s,e)=>{if(preview.Image!=null)preview.Image.Dispose();};
        RefreshCount();ResumeLayout(true);
    }
    void ShowStyle(){
        if(grid.CurrentRow==null||Disposing||IsDisposed)return;
        var style=rows[grid.CurrentRow.Index].Style;
        var old=preview.Image;preview.Image=MarkerWindow.Sample(style,null);if(old!=null)old.Dispose();
        details.Text="Cercle "+OpaqueColor.Hex(style.Ring)+"   •   "+style.Thickness+" px   •   Fond "+OpaqueColor.Hex(style.Fill)+
            "   •   Numéro "+OpaqueColor.Hex(style.Ink)+(style.Automatic?" (auto)":"")+"   •   "+style.Percent+" %";
    }
    internal void SelectStyles(bool value){
        updating=true;
        try{
            for(int i=0;i<rows.Length;i++)if(!rows[i].Duplicate)grid.Rows[i].Cells[0].Value=value;
        }finally{updating=false;RefreshCount();}
    }
    internal MarkerTransfer[] Selection(){
        return rows.Where((entry,i)=>!entry.Duplicate&&(bool)grid.Rows[i].Cells[0].Value).ToArray();
    }
    void RefreshCount(){
        Count=Selection().Length;
        summary.Text=import&&rows.All(r=>r.Duplicate)?"Tous ces styles sont déjà présents.":
            Count+(Count==1?" style coché sur ":" styles cochés sur ")+rows.Length;
        accept.Enabled=Count!=0;
    }
    void Confirm(){
        var selected=Selection();
        if(selected.Length==0)return;
        try{
            if(import)library.Import(selected);
            else using(var dialog=new SaveFileDialog{Title="Créer un fichier de styles",Filter=MarkerLibrary.ExchangeFilter,
                DefaultExt="cbstyles",AddExtension=true,RestoreDirectory=true,FileName="Styles-ClickBadge.cbstyles",OverwritePrompt=false}){
                if(dialog.ShowDialog(this)!=DialogResult.OK)return;
                MarkerLibrary.Export(dialog.FileName,selected);
            }
            Count=selected.Length;DialogResult=DialogResult.OK;
        }catch(Exception ex){
            if(!MarkerWindow.StorageError(ex)&&!(ex is InvalidOperationException)&&!(ex is NotSupportedException))throw;
            string message=ex is InvalidOperationException?ex.Message:import?"Import impossible. La bibliothèque reste inchangée.":
                "Export impossible. Choisissez un nom de fichier .cbstyles disponible dans un dossier accessible en écriture.";
            MessageBox.Show(this,message,"Styles de repères",MessageBoxButtons.OK,MessageBoxIcon.Warning);
        }
    }
}
