using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

sealed partial class RuleManager {
    internal sealed class LinkWindow:FluentForm {
        readonly ProfileStore store;
        readonly ComboBox type=Choice("Type de source"),profile=Choice("Profil à associer");
        readonly TextBox target=new TextBox{Anchor=AnchorStyles.Left|AnchorStyles.Right,MaxLength=2048,AccessibleName="Site ou application"};
        readonly Label example=Caption(""),hint=Caption(""),status=Caption("",true);
        readonly DataGridView table=new DataGridView();
        readonly Button save,remove;
        SourceLink[] links=new SourceLink[0];
        bool loading,ready;
        static ComboBox Choice(string title){
            return new FluentComboBox{DropDownStyle=ComboBoxStyle.DropDownList,AccessibleName=title,Anchor=AnchorStyles.Left|AnchorStyles.Right};
        }
        internal LinkWindow(ProfileStore data,string preferred) : base(WindowRole.Associations){
            store=data;
            Setup(this,"Associations OCR",new Size(914,568));
            var page=LayoutFor(812,510,48,35,38,44,36,39,49,0,49);
            var heading=Caption("Associer un profil OCR à une source",true);
            heading.Font=new Font("Segoe UI",16,FontStyle.Bold);
            var reload=ActionFor("Recharger",Gray,(s,e)=>RefreshLinks(profile.Text));
            page.Controls.Add(Line(heading,reload),0,0);
            page.Controls.Add(Caption("Pour chaque capture, priorité au site exact, puis à l’application Windows, puis au profil par défaut."),0,1);
            type.Items.AddRange(new[]{"Site Web","Application"});
            type.SelectedIndex=0;
            page.Controls.Add(Line(Caption("Type de source",true),Caption("Site ou application",true),Caption("Profil OCR",true)),0,2);
            var inputs=Line(type,target,profile);
            page.Controls.Add(inputs,0,3);
            example.ForeColor=Gray;page.Controls.Add(example,0,4);
            hint.ForeColor=Teal;page.Controls.Add(hint,0,5);
            save=ActionFor("Associer",Teal,(s,e)=>UpdateLink(false));
            var reset=ActionFor("Nouvelle saisie",Gray,(s,e)=>{target.Clear();target.Focus();});
            page.Controls.Add(Line(Caption("Associations enregistrées sur ce poste",true),reset,save),0,6);
            table.Dock=DockStyle.Fill;table.ReadOnly=true;
            table.MultiSelect=table.RowHeadersVisible=table.AllowUserToAddRows=table.AllowUserToDeleteRows=table.AllowUserToResizeRows=false;
            table.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
            table.SelectionMode=DataGridViewSelectionMode.FullRowSelect;
            table.BackgroundColor=Color.White;table.BorderStyle=BorderStyle.None;table.EnableHeadersVisualStyles=false;
            table.ColumnHeadersDefaultCellStyle.BackColor=Ink;table.ColumnHeadersDefaultCellStyle.ForeColor=Color.White;
            table.ColumnHeadersDefaultCellStyle.SelectionBackColor=Ink;
            table.ColumnHeadersDefaultCellStyle.Padding=new Padding(5,6,5,6);
            table.ColumnHeadersHeightSizeMode=DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            table.DefaultCellStyle.Padding=new Padding(5,0,5,0);
            table.DefaultCellStyle.SelectionBackColor=Fluent.Selected;
            table.DefaultCellStyle.SelectionForeColor=Ink;
            table.GridColor=Fluent.Border;
            foreach(string header in new[]{"Type","Source","Profil OCR"})table.Columns.Add(new DataGridViewTextBoxColumn{
                HeaderText=header,FillWeight=header=="Type"?21:header=="Source"?42:37,SortMode=DataGridViewColumnSortMode.NotSortable});
            page.Controls.Add(table,0,7);
            remove=ActionFor("Dissocier",Red,(s,e)=>UpdateLink(true));
            var close=ActionFor("Fermer",Gray,(s,e)=>Close());
            page.Controls.Add(Line(status,remove,close),0,8);
            Controls.Add(page);
            table.SelectionChanged+=(s,e)=>{
                if(loading||table.SelectedRows.Count==0)return;
                var link=table.SelectedRows[0].Tag as SourceLink;
                if(link==null)return;
                loading=true;type.SelectedIndex=link.Web?0:1;target.Text=link.Target;
                profile.SelectedIndex=profile.Items.IndexOf(link.Name);loading=false;ValidateSource();
            };
            type.SelectedIndexChanged+=(s,e)=>{if(!loading){target.Clear();ValidateSource();}};
            profile.SelectedIndexChanged+=(s,e)=>ValidateSource();
            target.TextChanged+=(s,e)=>ValidateSource();
            Shown+=(s,e)=>RefreshLinks(preferred);
            ResumeLayout(true);
        }
        string Key {get{return type.SelectedIndex==0?SourceLink.Site(target.Text):SourceLink.App(target.Text);}}
        void RefreshLinks(string selected){
            loading=true;ready=false;
            table.Rows.Clear();profile.Items.Clear();target.Clear();
            try{
                profile.Items.AddRange(store.Names());
                profile.SelectedIndex=profile.Items.IndexOf(selected);
                if(profile.SelectedIndex<0&&profile.Items.Count>0)profile.SelectedIndex=0;
                links=store.Links();
                foreach(var link in links.OrderByDescending(x=>x.Web).ThenBy(x=>x.Target)){
                    var row=table.Rows[table.Rows.Add(link.Web?"Site Web":"Application",link.Target,link.Name)];
                    row.Height=table.Font.Height+16;row.Tag=link;
                }
                table.CurrentCell=null;table.ClearSelection();
                ready=true;
            }catch(Exception){links=new SourceLink[0];}
            loading=false;ValidateSource();
        }
        void ValidateSource(){
            if(loading)return;
            bool web=type.SelectedIndex==0;
            example.Text=web?"Exemple   •   portail.example.org. Seul l’hôte exact est conservé, sans chemin, port ni paramètres.":
                "Exemple   •   mstsc.exe. Utilisez le nom du processus affiché avant le point dans la liste des fenêtres.";
            string key=Key;
            var old=links.FirstOrDefault(x=>x.Key==key);
            hint.Text=key==null?(target.Text.Length==0?"Saisissez une source ou sélectionnez une ligne pour modifier son profil.":web?
                "Saisissez un hôte ou une adresse HTTP ou HTTPS valide.":"Saisissez le nom du programme sans son chemin."):
                key.Substring(4)+(old==null?"   •   Aucune association":"   •   Profil actuel : "+old.Name);
            save.Text=old==null?"Associer":"Réassocier";
            Enable(save,ready&&key!=null&&profile.SelectedIndex>=0&&(old==null||old.Name!=profile.Text),Teal);
            Enable(remove,ready&&old!=null,Red);
            status.ForeColor=ready?Gray:Red;
            status.Text=!ready?"Liste illisible. Vérifiez le compte Windows et rechargez.":profile.Items.Count==0?
                "Créez d’abord un profil OCR.":"Dissocier conserve le profil et toutes ses règles.";
        }
        void UpdateLink(bool deleting){
            string key=Key,selected=profile.Text;
            var old=links.FirstOrDefault(x=>x.Key==key);
            try{
                store.UpdateLink(key,old,deleting?null:store.Load(selected));
                RefreshLinks(selected);
                if(ready){
                    status.ForeColor=Teal;
                    status.Text=deleting?"Association retirée. Le profil reste disponible.":"Association enregistrée pour les prochaines captures.";
                }
            }catch(Exception){
                status.ForeColor=Red;status.Text="Modification impossible. Rechargez la liste et vérifiez le profil.";
            }
        }
    }
}
