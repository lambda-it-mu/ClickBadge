using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

// A preset is a copy of the marker settings. Session files store the values independently.
sealed partial class MarkerLibrary {
    internal const string FileName="styles-reperes.txt";
    internal const int NameLength=48;
    const int MaxBytes=256*1024;
    const string Header="ClickBadge/1";
    static readonly UTF8Encoding Utf8=new UTF8Encoding(false,true);
    SortedDictionary<string,MarkerStyle> items=new SortedDictionary<string,MarkerStyle>(StringComparer.OrdinalIgnoreCase);
    string snapshot;
    internal IEnumerable<string> Names {get{return items.Keys;}}
    internal MarkerStyle Get(string name){return items[name];}
    static string ValidName(string input){
        var name=(input??"").Trim().Normalize();
        if(String.Equals(name,"Réglages à l’ouverture",StringComparison.OrdinalIgnoreCase))throw new ArgumentException(I18n.T("Choisissez un autre nom."));
        if(name.Length==0||name.Length>NameLength||name.Any(c=>Char.IsControl(c)||c=='\u2028'||c=='\u2029'||
            Char.GetUnicodeCategory(c)==System.Globalization.UnicodeCategory.Format))
            throw new ArgumentException(I18n.T("Utilisez un nom de 1 à 48 caractères sur une ligne."));
        return name;
    }
    static string Read(){
        string path=Path.Combine(LocalSession.DirectoryPath(LocalPreference.Folder),FileName);
        try{
            if((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw new IOException();
            using(var file=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read)){
                if(file.Length>MaxBytes)throw new InvalidDataException();
                using(var reader=new StreamReader(file,Utf8,false))return reader.ReadToEnd();
            }
        }catch(FileNotFoundException){return null;}
        catch(DirectoryNotFoundException){return null;}
    }
    internal MarkerLibrary(){
        snapshot=Read();
        if(snapshot==null)return;
        using(var reader=new StringReader(snapshot)){
            if(reader.ReadLine()!=Header)throw new InvalidDataException();
            ReadEntries(reader,items,false);
            undo=LoadUndo(ReadUndo());
        }
    }
    static void ReadEntries(StringReader reader,SortedDictionary<string,MarkerStyle> target,bool exchange){
        string line;
        while((line=reader.ReadLine())!=null){
            int tab=line.IndexOf('\t');
            if(tab<1||tab>NameLength||line.Length>128)throw new InvalidDataException();
            string input=line.Substring(0,tab),encoded=line.Substring(tab+1);
            var name=ValidName(input);
            var style=MarkerStyle.Decode(encoded);
            if(style==null||target.ContainsKey(name)||exchange&&(name!=input||style.Encode()!=encoded))throw new InvalidDataException();
            target.Add(name,style);
        }
    }
    internal string Create(string input,MarkerStyle style){return Save(null,input,style);}
    internal string Rename(string name,string input){return Save(name,input,Get(name));}
    internal void Update(string name,MarkerStyle style){Save(name,name,style);}
    internal void Remove(string name){Save(name,null,null);}
    string Save(string previous,string input,MarkerStyle style){
        var next=new SortedDictionary<string,MarkerStyle>(items,items.Comparer);
        if(previous!=null&&!next.Remove(previous))throw new InvalidOperationException(I18n.T("Style introuvable."));
        string name=null;
        if(style!=null){
            name=ValidName(input);
            if(next.ContainsKey(name))throw new ArgumentException(I18n.T("Ce nom de style est déjà utilisé."));
            next.Add(name,style);
        }else if(previous==null||input!=null)throw new ArgumentNullException("style");
        Commit(next,AfterEdit(previous));
        return name;
    }
    void Commit(SortedDictionary<string,MarkerStyle> next,ImportStep[] nextUndo){
        string data=Header+"\n"+String.Concat(next.Select(p=>p.Key+"\t"+p.Value.Encode()+"\n"));
        if(Utf8.GetByteCount(data)>MaxBytes)throw new InvalidOperationException(I18n.T("La bibliothèque est pleine."));
        // Check the revision under the same lock as the atomic replacement.
        using(var gate=new Mutex(false,@"Local\ClickBadge.MarkerLibrary")){
            try{
                if(!gate.WaitOne(1200))throw new IOException();
            }catch(AbandonedMutexException){}
            try{
                if(Read()!=snapshot)throw new InvalidOperationException(I18n.T("Les styles ont changé. Rouvrez l’éditeur pour les actualiser."));
                CommitWithUndo(data,nextUndo);
                snapshot=data;items=next;undo=nextUndo;
            }finally{gate.ReleaseMutex();}
        }
    }
}

sealed partial class MarkerWindow {
    readonly ComboBox presets=new FluentComboBox{DropDownStyle=ComboBoxStyle.DropDownList,AccessibleName=I18n.T("Styles de repères"),
        Anchor=AnchorStyles.Left|AnchorStyles.Right};
    readonly TextBox styleName=new TextBox{AccessibleName=I18n.T("Nom du style"),MaxLength=MarkerLibrary.NameLength,
        Anchor=AnchorStyles.Left|AnchorStyles.Right,Visible=false};
    readonly Label libraryLabel=LabelFor(I18n.T("Style"));
    readonly ContextMenuStrip styleMenu=new ContextMenuStrip();
    readonly ToolStripMenuItem updateStyle=new ToolStripMenuItem(I18n.T("Mettre à jour…"));
    readonly ToolStripMenuItem undoImport=new ToolStripMenuItem(I18n.T("Historique des imports…"));
    readonly ToolStripMenuItem exportStyles=new ToolStripMenuItem(I18n.T("Exporter des styles…"));
    ToolStripItem renameStyle,removeStyle;
    Button saveAs,manage;
    TableLayoutPanel libraryRow;
    MarkerLibrary library;
    MarkerStyle opening;
    bool listing,naming,renaming;
    string SelectedName {get{return presets.SelectedIndex>0?(string)presets.SelectedItem:null;}}
    void BuildLibrary(TableLayoutPanel page,MarkerStyle initial){
        opening=initial;
        libraryRow=new TableLayoutPanel{Dock=DockStyle.Fill,Margin=Padding.Empty,ColumnCount=5,RowCount=1};
        libraryRow.RowStyles.Add(new RowStyle(SizeType.Percent,100));
        libraryRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        libraryRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        libraryRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,0));
        libraryRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        libraryRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        saveAs=ActionFor(I18n.T("Enregistrer sous…"),Fluent.Accent,(s,e)=>{
            if(naming)SaveName();else BeginName(false);
        });
        manage=ActionFor(I18n.T("Gérer ▾"),Fluent.Ink,(s,e)=>{
            if(naming)EndName();else styleMenu.Show(manage,0,manage.Height);
        });
        updateStyle.Click+=(s,e)=>ChangeSaved(false);
        styleMenu.Items.Add(updateStyle);
        renameStyle=styleMenu.Items.Add(I18n.T("Renommer…"),null,(s,e)=>BeginName(true));
        removeStyle=styleMenu.Items.Add(I18n.T("Supprimer…"),null,(s,e)=>ChangeSaved(true));
        styleMenu.Items.Add(new ToolStripSeparator());
        exportStyles.Click+=(s,e)=>ExchangeStyles(false);
        styleMenu.Items.Add(exportStyles);
        styleMenu.Items.Add(I18n.T("Importer des styles…"),null,(s,e)=>ExchangeStyles(true));
        undoImport.Click+=(s,e)=>UndoImports();
        styleMenu.Items.Add(undoImport);
        Disposed+=(s,e)=>styleMenu.Dispose();
        libraryRow.Controls.Add(libraryLabel,0,0);libraryRow.Controls.Add(presets,1,0);
        libraryRow.Controls.Add(styleName,2,0);libraryRow.Controls.Add(saveAs,3,0);libraryRow.Controls.Add(manage,4,0);
        page.Controls.Add(libraryRow,0,1);page.SetColumnSpan(libraryRow,3);
        presets.SelectedIndexChanged+=(s,e)=>{
            if(!listing&&presets.SelectedIndex>=0)LoadStyle(SelectedName==null?opening:library.Get(SelectedName));
        };
        presets.SelectionChangeCommitted+=(s,e)=>{
            if(library==null||presets.SelectedIndex<0)return;
            var saved=SelectedName==null?opening:library.Get(SelectedName);
            if(!ValidFields||saved.Encode()!=Result.Encode())LoadStyle(saved);
        };
        styleName.TextChanged+=(s,e)=>RefreshLibrary();
        try{library=new MarkerLibrary();}
        catch(Exception ex){
            if(!StorageError(ex))throw;
            libraryRow.Enabled=false;
        }
        ListStyles(null);
    }
    internal static bool StorageError(Exception ex){
        return ex is IOException||ex is InvalidDataException||ex is UnauthorizedAccessException||
            ex is System.Security.SecurityException||ex is ArgumentException;
    }
    void ListStyles(string select){
        listing=true;
        try{
            presets.Items.Clear();
            if(library==null)presets.Items.Add(I18n.T("Styles indisponibles"));
            else{
                presets.Items.Add(I18n.T("Réglages à l’ouverture"));
                foreach(var name in library.Names)presets.Items.Add(name);
            }
            presets.SelectedIndex=select==null?0:Array.IndexOf(library.Names.ToArray(),select)+1;
        }finally{listing=false;}
        RefreshLibrary();
    }
    void RefreshLibrary(){
        if(library==null||Result==null)return;
        string name=SelectedName;
        bool changed=Result.Encode()!=(name==null?opening:library.Get(name)).Encode();
        libraryLabel.Text=naming?I18n.T("Nom du style"):changed?I18n.T("Style modifié"):I18n.T("Style");
        renameStyle.Enabled=removeStyle.Enabled=name!=null;
        exportStyles.Enabled=library.Names.Any();
        undoImport.Enabled=library.CanUndo;
        undoImport.ToolTipText=library.CanUndo?I18n.T("Choisir les imports à annuler et vérifier les styles concernés."):I18n.T("Aucun import à annuler dans cette bibliothèque.");
        saveAs.Enabled=naming?(renaming||ValidFields)&&!String.IsNullOrWhiteSpace(styleName.Text):ValidFields;
        updateStyle.Enabled=name!=null&&changed&&ValidFields;
    }
    void BeginName(bool rename){
        renaming=rename;naming=true;
        styleName.Text=rename?SelectedName:"";
        libraryRow.ColumnStyles[1].Width=0;libraryRow.ColumnStyles[2].Width=100;
        presets.Visible=false;styleName.Visible=true;
        saveAs.Text=rename?I18n.T("Renommer"):I18n.T("Créer");manage.Text=I18n.T("Annuler");
        apply.Parent.Enabled=false;AcceptButton=saveAs;
        hint.Text=rename?(library.UndoTouches(SelectedName)?I18n.T("Les imports liés à ce style ne pourront plus être annulés."):I18n.T("Le changement de nom est enregistré immédiatement.")):I18n.T("Le style sera disponible dans toutes vos sessions dès sa création.");
        RefreshLibrary();styleName.Focus();styleName.SelectAll();
    }
    void EndName(){
        naming=false;renaming=false;
        libraryRow.ColumnStyles[2].Width=0;libraryRow.ColumnStyles[1].Width=100;
        styleName.Visible=false;presets.Visible=true;
        saveAs.Text=I18n.T("Enregistrer sous…");manage.Text=I18n.T("Gérer ▾");
        apply.Parent.Enabled=true;AcceptButton=apply;
        UpdateSample();presets.Focus();
    }
    protected override bool ProcessCmdKey(ref Message msg,Keys key){
        if(naming&&key==Keys.Escape){EndName();return true;}
        return base.ProcessCmdKey(ref msg,key);
    }
    void SaveName(){
        if(!renaming&&!ValidFields)return;
        try{
            string saved=renaming?library.Rename(SelectedName,styleName.Text):library.Create(styleName.Text,Result);
            ListStyles(saved);EndName();
            hint.Text=I18n.T("Style enregistré pour ce compte Windows.");
        }catch(Exception ex){ShowStyleError(ex);}
    }
    void ChangeSaved(bool remove){
        string name=SelectedName;
        if(name==null||(!remove&&!apply.Enabled))return;
        string question=(remove?I18n.T("Supprimer le style « ")+name+" » ?":I18n.T("Remplacer le style « ")+name+I18n.T(" » par les réglages affichés ?"))+
            I18n.T("\n\nLes sessions enregistrées et les préférences resteront inchangées.");
        if(library.UndoTouches(name))question+=I18n.T("\nLes imports liés à ce style ne pourront plus être annulés.");
        if(MessageBox.Show(this,question,I18n.T("Styles de repères"),MessageBoxButtons.YesNo,MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
        try{
            if(remove){library.Remove(name);ListStyles(null);hint.Text=I18n.T("Style supprimé. Les réglages affichés sont conservés.");}
            else{library.Update(name,Result);RefreshLibrary();hint.Text=I18n.T("Style mis à jour pour ce compte Windows.");}
        }catch(Exception ex){ShowStyleError(ex);}
    }
    void ShowStyleError(Exception ex){
        if(!StorageError(ex)&&!(ex is InvalidOperationException))throw ex;
        string message=ex is ArgumentException||ex is InvalidOperationException?ex.Message:
            I18n.T("Enregistrement impossible. Vérifiez le dossier de préférences.");
        MessageBox.Show(this,message,I18n.T("Styles de repères"),MessageBoxButtons.OK,MessageBoxIcon.Warning);
        if(naming)styleName.Focus();
    }
}
