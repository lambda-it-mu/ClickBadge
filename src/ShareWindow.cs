using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

sealed class ShareWindow : FluentForm {
    static Color Ink {get{return Fluent.Ink;}}
    static Color Blue {get{return Fluent.Accent;}}
    static Color Teal {get{return Fluent.Success;}}
    static Color Gray {get{return Fluent.Subtle;}}
    static Color Off {get{return Fluent.Active;}}
    const string Filter="Profil OCR protégé (*.cgocrx)|*.cgocrx";
    readonly ProfileStore store;
    readonly RadioButton send=Option("Exporter un profil"),receive=Option("Importer un profil"),merge=Option("Fusionner");
    readonly ComboBox other=new FluentComboBox{DropDownStyle=ComboBoxStyle.DropDownList,AccessibleName="Source à ajouter"};
    readonly Label fileLabel,passwordLabel;
    readonly OcrReport observed;
    bool WithLocal {get{return merge.Checked&&other.SelectedIndex>0;}}
    readonly ComboBox names=new FluentComboBox{DropDownStyle=ComboBoxStyle.DropDownList,AccessibleName="Profil enregistré"};
    readonly TextBox localName=new TextBox{MaxLength=64,AccessibleName="Nouveau nom local"};
    readonly TextBox file=new TextBox{ReadOnly=true,AccessibleName="Fichier d’échange",BackColor=Color.White};
    readonly TextBox password=Secret("Mot de passe"),confirmation=Secret("Confirmation du mot de passe");
    readonly Label profileLabel,details,confirmLabel,feedback,advice;
    readonly Button run,browse,back;
    bool working;
    string[] existing;
    OcrProfile selection;
    public string ImportedName {get;private set;}
    static RadioButton Option(string text){
        var option=new RadioButton{Text=text,AutoSize=false,Appearance=Appearance.Button,FlatStyle=FlatStyle.Flat,
            TextAlign=ContentAlignment.MiddleCenter,Cursor=Cursors.Hand,Font=new Font("Segoe UI",10,FontStyle.Bold)};
        option.FlatAppearance.BorderSize=0;option.FlatAppearance.CheckedBackColor=Blue;
        return option;
    }
    static TextBox Secret(string label){
        return new TextBox{AccessibleName=label,UseSystemPasswordChar=true,MaxLength=ProfileExchange.Maximum};
    }
    static Label Caption(string text,bool bold=false){
        return new Label{Text=text,UseMnemonic=false,TextAlign=ContentAlignment.MiddleLeft,AutoEllipsis=true,
            Dock=DockStyle.Fill,Font=new Font("Segoe UI",10,bold?FontStyle.Bold:FontStyle.Regular)};
    }
    static Button Command(string text,Color color,EventHandler click){
        var b=new FluentButton{Text=text,BackColor=color,ForeColor=Color.White,Font=new Font("Segoe UI",10,FontStyle.Bold),
            Dock=DockStyle.Fill,Cursor=Cursors.Hand};
        b.Click+=click;return b;
    }
    static TableLayoutPanel Line(int[] widths,params Control[] controls){
        var line=new TableLayoutPanel{Dock=DockStyle.Fill,RowCount=1,ColumnCount=widths.Length,Margin=Padding.Empty};
        line.RowStyles.Add(new RowStyle(SizeType.Percent,100));
        for(int i=0;i<widths.Length;i++){
            line.ColumnStyles.Add(widths[i]==0?new ColumnStyle(SizeType.Percent,100):new ColumnStyle(SizeType.Absolute,widths[i]));
            var c=controls[i];
            if(c==null)continue;
            if(c is RadioButton)c.Dock=DockStyle.Fill;
            if(c is TextBox||c is ComboBox)c.Anchor=AnchorStyles.Left|AnchorStyles.Right;
            line.Controls.Add(c,i,0);
        }
        return line;
    }
    public ShareWindow(ProfileStore profiles,string preferred=null,OcrReport session=null) : base(WindowRole.Partage){
        observed=session;
        store=profiles;existing=store.Names();
        SuspendLayout();Text="ClickBadge   •   Partage des profils OCR";
        Font=new Font("Segoe UI",10);AutoScaleDimensions=new SizeF(96,96);AutoScaleMode=AutoScaleMode.Dpi;
        ClientSize=new Size(694,506);StartPosition=FormStartPosition.CenterParent;
        ForeColor=Ink;BackColor=Fluent.Canvas;ShowInTaskbar=false;
        MinimizeBox=false;AutoScroll=true;
        var page=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=11,
            Padding=new Padding(18,8,18,14),MinimumSize=new Size(650,483)};
        page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        foreach(int h in new[]{41,41,38,0,36,41,38,38,0,0,43})
            page.RowStyles.Add(h==0?new RowStyle(SizeType.Percent,100):new RowStyle(SizeType.Absolute,h));
        var title=Caption("Partager un profil OCR");title.Font=new Font("Segoe UI",17,FontStyle.Bold);
        page.Controls.Add(title,0,0);
        page.Controls.Add(Line(new[]{0,0,0},send,receive,merge),0,1);
        profileLabel=Caption("",true);
        var input=new Panel{Dock=DockStyle.Fill,Margin=Padding.Empty};
        input.Controls.Add(Line(new[]{0},names));input.Controls.Add(Line(new[]{0},localName));
        page.Controls.Add(Line(new[]{200,0},profileLabel,input),0,2);
        details=Caption("");details.ForeColor=Gray;page.Controls.Add(details,0,3);
        fileLabel=Caption("Fichier d’échange (.cgocrx)",true);
        page.Controls.Add(Line(new[]{200,0},fileLabel,other),0,4);
        browse=Command("Parcourir…",Blue,(s,e)=>ChooseFile());
        page.Controls.Add(Line(new[]{0,135},file,browse),0,5);
        passwordLabel=Caption("Mot de passe",true);
        page.Controls.Add(Line(new[]{200,0},passwordLabel,password),0,6);
        confirmLabel=Caption("Confirmer",true);
        page.Controls.Add(Line(new[]{200,0},confirmLabel,confirmation),0,7);
        advice=Caption("");advice.ForeColor=Gray;page.Controls.Add(advice,0,8);
        feedback=Caption("",true);page.Controls.Add(feedback,0,9);
        back=Command("Annuler",Gray,(s,e)=>Close());
        run=Command("",Teal,async(s,e)=>await Transfer());
        page.Controls.Add(Line(new[]{0,128,175},null,back,run),0,10);
        Controls.Add(page);
        AcceptButton=run;CancelButton=back;
        names.Items.AddRange(existing);
        int selected=preferred==null?-1:names.Items.IndexOf(preferred);
        if(existing.Length>0)names.SelectedIndex=selected>=0?selected:0;
        other.Items.Add("Fichier protégé (.cgocrx)");other.Items.AddRange(existing);other.SelectedIndex=0;
        names.SelectedIndexChanged+=(s,e)=>{if(!receive.Checked)SelectSaved();};
        other.SelectedIndexChanged+=(s,e)=>{if(merge.Checked)ConfigureSource();};
        merge.CheckedChanged+=(s,e)=>{if(merge.Checked)Mode();};
        send.CheckedChanged+=(s,e)=>{if(send.Checked)Mode();};
        receive.CheckedChanged+=(s,e)=>{if(receive.Checked)Mode();};
        foreach(var box in new[]{file,password,confirmation,localName})box.TextChanged+=(s,e)=>ValidateInputs();
        FormClosing+=(s,e)=>{if(working)e.Cancel=true;};
        FormClosed+=(s,e)=>{password.Clear();confirmation.Clear();};
        if(existing.Length>0)send.Checked=true;else receive.Checked=true;
        ResumeLayout(true);
    }
    void Mode(){
        bool export=send.Checked;
        foreach(var option in new[]{send,receive,merge}){
            option.ForeColor=option.Checked?Fluent.OnAccent:Ink;option.BackColor=option.Checked?Blue:Off;
        }
        confirmation.Visible=confirmLabel.Visible=export;names.Visible=!receive.Checked;localName.Visible=receive.Checked;
        profileLabel.Text=merge.Checked?"Profil de départ":export?"Profil enregistré":"Nouveau nom local";
        run.Text=merge.Checked?"Comparer…":export?"Exporter":"Importer";
        fileLabel.Text=merge.Checked?"Ajouter depuis":"Fichier d’échange (.cgocrx)";
        if(receive.Checked)localName.Parent.BringToFront();else names.Parent.BringToFront();
        other.Visible=merge.Checked;other.SelectedIndex=0;
        ConfigureSource();
        file.Clear();password.Clear();confirmation.Clear();localName.Clear();
        advice.Text=export?
            "Utilisez une phrase unique de 15 caractères ou plus. Transmettez le mot de passe séparément du fichier. Aucun envoi automatique.":
            "Ouvrez uniquement un fichier reçu d’une source de confiance. La copie locale sera protégée par votre compte Windows.";
        if(merge.Checked){
            advice.Text="Choisissez un fichier reçu ou un second profil local. La fusion crée un nouveau profil après validation de vos choix.";
            SelectSaved();
        }else if(export)SelectSaved();
        else{
            details.Text="Choisissez un nom sans donnée sensible. Les profils déjà présents resteront intacts. Le nom local est visible sur ce poste.";
            ValidateInputs();
        }
    }
    void ConfigureSource(){
        file.Visible=browse.Visible=password.Visible=passwordLabel.Visible=!WithLocal;
        file.Clear();password.Clear();ValidateInputs();
    }
    void SelectSaved(){
        selection=null;
        if(names.SelectedItem!=null){
            try{selection=store.Load(names.SelectedItem.ToString());}
            catch(Exception){details.Text="Impossible de charger ce profil sous votre compte Windows.";}
        }else details.Text="Créez un profil dans Détection OCR ou importez un profil reçu.";
        if(selection!=null){
            int n=selection.Terms.Count();
            details.Text=merge.Checked?selection.Count+(selection.Count>1?" règles":" règle")+" dans le profil de départ. Les deux sources seront conservées.":
                selection.Count+(selection.Count>1?" règles enregistrées":" règle enregistrée")+
                " dont "+n+(n>1?" recherches libres.":" recherche libre.")+" Les destinataires pourront accéder aux termes recherchés. Les captures sont exclues.";
        }
        ValidateInputs();
    }
    void ChooseFile(){
        if(send.Checked){
            using(var dialog=new SaveFileDialog{Title="Créer un fichier d’échange protégé",Filter=Filter,DefaultExt="cgocrx",
                FileName="lambda-it-mu_Profil-OCR_ClickBadge_v1.0.cgocrx",OverwritePrompt=false,RestoreDirectory=true}){
                if(dialog.ShowDialog(this)!=DialogResult.OK)return;
                file.Text=dialog.FileName;
            }
        }else{
            using(var dialog=new OpenFileDialog{Title="Ouvrir un profil protégé",Filter=Filter,CheckFileExists=true,RestoreDirectory=true}){
                if(dialog.ShowDialog(this)!=DialogResult.OK)return;
                file.Text=dialog.FileName;
            }
        }
        file.SelectionStart=file.Text.Length;file.ScrollToCaret();ValidateInputs();
    }
    void ValidateInputs(){
        if(working)return;
        string name=localName.Text.Trim();
        string reason=null;
        if(!receive.Checked&&selection==null)reason="Aucun profil de départ disponible.";
        else if(send.Checked&&selection.Count==0)reason="Ce profil est vide. Ajoutez une règle avant de l’exporter.";
        else if(WithLocal){
            if(other.SelectedItem.ToString()==selection.Name)reason="Choisissez deux profils différents.";
        }
        else if(receive.Checked&&!ProfileStore.ValidName(name))reason="Saisissez un nom local avec des lettres, chiffres, espaces, tirets ou traits de soulignement.";
        else if(receive.Checked&&(existing.Contains(name,StringComparer.OrdinalIgnoreCase)||String.Equals(name,"Sans profil",StringComparison.OrdinalIgnoreCase)))
            reason="Nom déjà utilisé. Choisissez un autre nom local.";
        else if(file.Text.Length==0)reason=send.Checked?"Choisissez l’emplacement du fichier à créer.":"Choisissez le fichier reçu.";
        else if(!String.Equals(Path.GetExtension(file.Text),".cgocrx",StringComparison.OrdinalIgnoreCase))
            reason="Sélectionnez un fichier portant l’extension .cgocrx.";
        else if(send.Checked&&File.Exists(file.Text))reason="Ce fichier existe déjà. Choisissez un autre nom ou dossier.";
        else if(!ProfileExchange.PasswordAllowed(password.Text))reason=send.Checked?"Saisissez au moins 15 caractères.":"Saisissez le mot de passe reçu.";
        else if(send.Checked&&password.Text!=confirmation.Text)reason="Les deux mots de passe doivent correspondre.";
        feedback.Text=reason??(merge.Checked?"Prêt à comparer les règles.":send.Checked?"Prêt à créer le fichier protégé.":"Prêt à créer une copie locale du profil.");
        feedback.ForeColor=reason==null?Teal:Gray;
        run.Enabled=reason==null;run.BackColor=run.Enabled?Teal:Off;
    }
    internal async Task Transfer(){
        if(working||!run.Enabled)return;
        bool export=send.Checked;
        string name=localName.Text.Trim(),path=file.Text,secret=password.Text;
        var saved=selection;
        bool combining=merge.Checked,fromDisk=WithLocal;
        string second=fromDisk?other.SelectedItem.ToString():null;
        working=true;
        foreach(Control control in Controls)if(!(control is Label))control.Enabled=false;
        password.Clear();confirmation.Clear();
        feedback.Text=combining?"Comparaison des profils…":export?"Création du fichier protégé…":"Vérification et import du fichier…";
        string error=null;
        try{
            if(combining){
                var plan=await Task.Run(()=>{
                    var source=fromDisk?store.Load(second):ProfileExchange.Open(path,secret,"Import");
                    return new MergePlan(saved,source,fromDisk,observed==null?null:observed.Groups);
                });
                secret=null;
                using(var dialog=new MergeWindow(plan,store.Names())){
                    if(dialog.ShowDialog(this)!=DialogResult.OK)error="Fusion annulée. Les profils sont inchangés.";
                    else{
                        string outputName=dialog.OutputName;
                        var result=await Task.Run(()=>store.SaveMerge(outputName,plan));
                        ImportedName=result.Name;
                    }
                }
            }else if(export){
                await Task.Run(()=>ProfileExchange.Export(saved,path,secret));
            }else{
                var imported=await Task.Run(()=>store.Import(path,secret,name));
                ImportedName=imported.Name;
            }
        }catch(Exception){
            error=combining?"Fusion impossible. Vérifiez le fichier, le mot de passe, le nom et les profils sources.":
                export?"Export impossible. Choisissez un nouveau fichier dans un dossier accessible.":
                "Import impossible. Vérifiez le mot de passe, le fichier et la disponibilité du nom local.";
        }finally{
            secret=null;working=false;
        }
        if(error==null){DialogResult=DialogResult.OK;Close();return;}
        foreach(Control control in Controls)if(!(control is Label))control.Enabled=true;
        ValidateInputs();feedback.ForeColor=Fluent.Danger;feedback.Text=error;password.Focus();
    }
    public static string Open(Form owner,ProfileStore store,string preferred=null,OcrReport session=null){
        try{
            using(var dialog=new ShareWindow(store,preferred,session)){
                if(dialog.ShowDialog(owner)!=DialogResult.OK)return null;
                string imported=dialog.ImportedName;
                string result=imported==null?"Fichier protégé créé dans le dossier choisi. Aucun fichier n’a été envoyé.":
                    "Profil créé sous le nom « "+imported+" ». Sélectionnez-le dans la liste Profil OCR après l’analyse.";
                MessageBox.Show(owner,result,"Partage des profils OCR",MessageBoxButtons.OK,MessageBoxIcon.Information);
                return imported;
            }
        }catch(Exception){
            MessageBox.Show(owner,"Impossible d’ouvrir les profils locaux. Vérifiez les droits sur le dossier des profils.",
                "Partage des profils OCR",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            return null;
        }
    }
}
