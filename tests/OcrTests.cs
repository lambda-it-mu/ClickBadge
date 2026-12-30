using MarkerExchangeWindow = StyleExchangeWindow<MarkerStyle>;
using MarkerTransfer = StyleTransfer<MarkerStyle>;
using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Drawing.Imaging;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Reflection;

static class OcrTests {
    public static string Sample(string app=null,string[] sites=null){
        using(var album=new Album(Path.GetFullPath("demo-ocr-"+Guid.NewGuid().ToString("N")),app==null?null:SourceLink.Token(app))){
            for(int i=0;i<3;i++){
                using(var shot=new Shot{Image=new Bitmap(920,475,PixelFormat.Format32bppRgb)}){
                    using(var g=Graphics.FromImage(shot.Image))
                    using(var title=new Font("Segoe UI",29,FontStyle.Bold,GraphicsUnit.Pixel))
                    using(var font=new Font("Segoe UI",21,FontStyle.Regular,GraphicsUnit.Pixel))
                    using(var ink=new SolidBrush(Color.FromArgb(22,45,68))){
                        g.Clear(Color.White);
                        g.DrawString((UiSample.In("Démonstration   /   Profil ","Demo   /   Profile ","Demo   /   Perfil ","Demo   /   Profil ","Demo   /   Perfil "))+(i+1),title,ink,40,25);
                        string[] labels={"Contact",(UiSample.In("Adresse IP","IP address","Dirección IP","IP-Adresse","Endereço IP")),I18n.T("Identifiant"),(UiSample.In("Récupération","Recovery","Recuperación","Wiederherstellung","Recuperação")),(UiSample.In("Nom","Name","Nombre","Name","Nome"))};
                        string[] values={"durand.dupont@example.org","192.0.2.81","12345-jdoe","AB72-CD34-EF56","Durand DUPONT"};
                        for(int j=0;j<labels.Length;j++){
                            int y=105+((i+j)%5)*64;
                            g.DrawString(labels[j],font,ink,45,y);
                            g.DrawString(values[j],font,ink,240+i*100,y);
                        }
                    }
                    if(i==1)shot.Click=new Point(230,182);
                    if(sites!=null)shot.SiteToken=sites[i]==null?null:SourceLink.Token(sites[i]);
                    album.Save(shot,i==1?"gauche":"manuel");
                }
            }
            return album.Folder;
        }
    }
    static void Check(bool success,string label){
        if(!success)throw new Exception(label);
        Console.WriteLine("OK "+label);
    }
    static ReadLine Line(params string[] words){
        return new ReadLine(words.Select((word,i)=>Tuple.Create(word,new Rectangle(40+90*i,24,80,21))));
    }
    static bool HitTest(Form form,Control target){
        var point=target.PointToScreen(new Point(8,8));
        Control item=form;
        while(item!=null&&item!=target)
            item=item.GetChildAtPoint(item.PointToClient(point),GetChildAtPointSkip.Invisible);
        return item==target;
    }
    static T Field<T>(object instance,string name){
        return (T)instance.GetType().GetField(name,BindingFlags.NonPublic|BindingFlags.Instance).GetValue(instance);
    }
    static async Task RuleAction(RuleManager manager,bool adding,string source,string value,string screenshot){
        using(var timer=new System.Windows.Forms.Timer{Interval=220}){
            Exception error=null;
            timer.Tick+=async(s,e)=>{
                var dialog=Application.OpenForms.OfType<RuleManager.RuleDialog>().FirstOrDefault();
                if(dialog==null)return;
                timer.Stop();
                try{
                    var box=Field<TextBox>(dialog,"source");
                    if(source!=null){
                        Field<CheckBox>(dialog,"show").Checked=true;box.Text=source;
                    }else Check(!box.Enabled&&box.Text=="","source automatique conservée sans divulgation");
                    var option=Field<CheckBox>(dialog,"matchCase");
                    Check(!option.Checked&&option.Enabled==adding,"option de casse par défaut et protection des sources automatiques");
                    if(screenshot!=null){
                        var literal=Field<CheckBox>(dialog,"literal");
                        option.Checked=true;
                        var whole=Field<CheckBox>(dialog,"wholeWord");
                        Check(!whole.Checked&&whole.Enabled,"mot entier facultatif");
                        whole.Checked=true;
                        Check(literal.Checked,"la casse impose une recherche littérale");
                        literal.Checked=false;
                        Check(!option.Checked&&!whole.Checked,"la désactivation du mode littéral désactive la casse");
                        option.Checked=true;whole.Checked=true;
                    }
                    Field<TextBox>(dialog,"replacement").Text=value;
                    if(screenshot!=null){
                        await Task.Delay(280);
                        using(var image=await new Source(Target.Demo(dialog.Handle),false).Take(true,null,false))
                            image.Image.Save(screenshot,ImageFormat.Png);
                    }
                    var ok=Field<Button>(dialog,"apply");Check(ok.Enabled,"règle valide");
                    ok.PerformClick();Check(dialog.Result!=null,"ajout ou modification dans le formulaire");
                }catch(Exception ex){error=ex;dialog.Close();}
            };
            timer.Start();Field<Button>(manager,adding?"add":"edit").PerformClick();
            if(error!=null)throw error;
            await Task.Delay(180);
        }
    }
    static void ProfileAction(RuleManager manager,string button,string name,bool cancel=false,string screenshot=null){
        using(var timer=new System.Windows.Forms.Timer{Interval=300}){
            Exception error=null;
            timer.Tick+=async(s,e)=>{
                var dialog=Application.OpenForms.Cast<Form>().FirstOrDefault(f=>f.Owner==manager);
                if(dialog==null)return;
                timer.Stop();
                try{
                    if(name!=null){
                        var box=dialog.Controls[0].Controls.OfType<TextBox>().Single();
                        box.Text="Documentation équipe";
                        Check(!((Button)dialog.AcceptButton).Enabled,"nom existant refusé dans le formulaire");
                        box.Text=name;
                        Check(((Button)dialog.AcceptButton).Enabled,"nom disponible dans le formulaire");
                    }else Check(dialog.AcceptButton==dialog.CancelButton,"annulation par défaut de la suppression");
                    if(screenshot!=null){
                        await Task.Delay(280);
                        using(var image=await new Source(Target.Demo(dialog.Handle),false).Take(true,null,false))
                            image.Image.Save(screenshot,ImageFormat.Png);
                    }
                    if(cancel)dialog.CancelButton.PerformClick();
                    else if(name!=null)dialog.AcceptButton.PerformClick();
                    else dialog.Controls[0].Controls.OfType<TableLayoutPanel>().Single().Controls.OfType<Button>()
                        .Single(b=>b.Text==I18n.T("Supprimer le profil")).PerformClick();
                }catch(Exception ex){error=ex;dialog.Close();}
            };
            timer.Start();Field<Button>(manager,button).PerformClick();
            if(error!=null)throw error;
            Check(!timer.Enabled,"ouverture de la commande de profil");
        }
    }
    static async Task LinkVisual(Form parent,ProfileStore store,OcrProfile source){
        var fallback=store.Duplicate(source,"Applications internes");
        var browser=store.Duplicate(source,"Navigateur");
        store.SetDefault(fallback);
        using(var dialog=new RuleManager.LinkWindow(store,source.Name)){
            dialog.Show(parent);await Task.Delay(320);
            var type=Field<ComboBox>(dialog,"type");
            var profile=Field<ComboBox>(dialog,"profile");
            var target=Field<TextBox>(dialog,"target");
            var save=Field<Button>(dialog,"save");
            var remove=Field<Button>(dialog,"remove");
            type.SelectedIndex=1;profile.SelectedItem=fallback.Name;target.Text="mstsc.exe";save.PerformClick();
            profile.SelectedItem=browser.Name;target.Text="msedge";save.PerformClick();
            type.SelectedIndex=0;profile.SelectedItem=source.Name;target.Text="https://portail.example.org/test?q=abc";save.PerformClick();
            Check(store.Links().Length==3&&store.Links().Single(x=>x.Web).Target=="portail.example.org","associations saisies dans le gestionnaire");
            target.Text="formation.example.org";
            await Task.Delay(380);
            using(var image=await new Source(Target.Demo(dialog.Handle),false).Take(true,null,false))
                image.Image.Save("associations-ocr.png",ImageFormat.Png);
            var table=Field<DataGridView>(dialog,"table");
            table.CurrentCell=table.Rows[0].Cells[0];
            Check(target.Text=="portail.example.org"&&!save.Enabled&&remove.Enabled,"sélection d’une association existante");
            profile.SelectedItem=fallback.Name;save.PerformClick();
            Check(store.Links().Single(x=>x.Web).Name==fallback.Name,"changement du profil associé");
            target.Text="portail.example.org";remove.PerformClick();
            Check(store.Links().Length==2,"retrait depuis le gestionnaire");
            profile.SelectedItem=source.Name;target.Text="portail.example.org";save.PerformClick();
            var demo=Target.Demo(dialog.Handle);
            store.UpdateLink(demo.ProcessKey,null,browser);
            using(var camera=new Source(demo,false)){
                camera.Configure(store);
                using(var shot=await camera.Take(true,null,false))
                using(var album=new Album(Path.GetFullPath("demo-app-"+Guid.NewGuid().ToString("N")),camera.ApplicationToken)){
                    album.Save(shot,"manuel");

                    Check(store.SelectPages(new CaptureSession(album.Folder).Source,1)[0].Profile.Name==browser.Name,
                        "association d’une fenêtre réelle de démonstration jusqu’à la réouverture");
                }
            }
            dialog.Close();
        }
        var site=SourceLink.Site("portail.example.org");
        var session=new CaptureSession(Sample(SourceLink.App("msedge.exe"),new[]{site,site,site}));
        using(var auto=new OcrWindow(session,new MaskPlan[3],store)){
            auto.Show(parent);
            for(int i=0;i<200&&Field<bool>(auto,"scanning");i++)await Task.Delay(100);
            var selector=Field<ComboBox>(auto,"selector");
            var grid=Field<DataGridView>(auto,"grid");
            Check(selector.Text==source.Name&&Field<Label>(auto,"profileStatus").Text.Contains(I18n.T("Site associé"))&&
                grid.Rows.Count==5&&grid.Rows.Cast<DataGridViewRow>().All(row=>row.Cells[6].Value.ToString()==I18n.T("Reprise")),
                "OCR avec site prioritaire sur le navigateur et le défaut");
            await Task.Delay(340);
            using(var image=await new Source(Target.Demo(auto.Handle),false).Take(true,null,false))
                image.Image.Save("ocr-associe.png",ImageFormat.Png);
            selector.SelectedIndex=0;

            Check(grid.Rows.Count==4&&store.SelectPages(session.Source,1)[0].Profile.Name==source.Name,"dérogation manuelle sans réattribution");
            auto.Close();
        }
    }
    static CaptureSession MixedSample(out ProfileStore store){
        store=new ProfileStore(Path.GetFullPath("demo-multisite-"+Guid.NewGuid().ToString("N")));
        var a=new RuleBook(store,"Portail",true);
        a.Set(null,"durand.dupont@example.org","portail@example.org",false);
        a.Set(null,"Durand DUPONT","Contact 02",true);
        a.Set(null,"192.0.2.81","192.0.2.20",false);
        a.Save();
        var b=new RuleBook(store,"Support",true);
        b.Set(null,"durand.dupont@example.org","aide@example.org",false);
        b.Set(null,"192.0.2.81","",false);
        b.Save();
        string portal=SourceLink.Site("portail.example.org"),help=SourceLink.Site("support.example.org");
        store.UpdateLink(portal,null,a.Draft);store.UpdateLink(help,null,b.Draft);
        return new CaptureSession(Sample(SourceLink.App("msedge.exe"),new[]{portal,help,portal}));
    }
    static async Task TestMixed(){
        ProfileStore store;
        var session=MixedSample(out store);
        var choices=store.SelectPages(session.Source,3);
        Check(choices.Select(c=>c.Name).SequenceEqual(new[]{"Portail","Support","Portail"})&&
            choices[0].Profile==choices[2].Profile,"ordre des profils A, B, A et réutilisation du profil A");
        var report=new OcrReport(3);
        await report.Scan(session,CancellationToken.None,(n,total)=>{});
        report.FindPages("",choices,true);
        var emails=report.Groups.Where(g=>g.Kind=="E-mail").ToArray();
        Check(emails.Length==2&&emails[0].Substitute=="portail@example.org"&&emails[1].Substitute=="aide@example.org"&&
            emails[0].Hits.Select(h=>h.Index).SequenceEqual(new[]{0,2})&&emails[1].Hits.Single().Index==1,
            "même adresse, deux textes fictifs et occurrences distinctes");
        Check(report.Groups.Single(g=>g.Kind==OcrReport.Custom).Hits.Select(h=>h.Index).SequenceEqual(new[]{0,2}),
            "recherche littérale limitée aux captures du profil");
        var masks=report.Build(new MaskPlan[3]);
        Check(masks[0].Count==5&&masks[1].Count==4&&masks[2].Count==5&&masks[1].TextCount==3&&
            masks[1].MapZones(new Size(920,475)).Any(z=>z.Value=="aide@example.org"),"masque noir et texte du deuxième profil");
        var output=new CaptureSession(session.Apply(new[]{false,true,true},true,true,null,null,masks));
        Check(store.SelectPages(output.Source,2).Select(c=>c.Name).SequenceEqual(new[]{"Support","Portail"}),
            "profils conservés après filtrage, remplacement et renumérotation");
        var black=masks[1].MapZones(new Size(920,475)).Single(z=>!z.HasText).Bounds;
        using(var raw=new Bitmap(output.Rows[0].Raw))
        using(var marked=new Bitmap(output.Rows[0].Marked)){
            Check(new[]{raw,marked}.All(image=>image.GetPixel(black.Left+2,black.Top+2).ToArgb()==Color.Black.ToArgb()),
                "masque du profil B dans les deux PNG");
        }
        emails[0].Enabled=false;emails[1].Substitute="modification";
        report.FindPages("Démonstration",choices);
        Check(!report.Groups.Single(g=>g.Substitute=="portail@example.org").Enabled&&
            report.Groups.Single(g=>g.Substitute=="modification").Hits.Single().Index==1,"corrections indépendantes après recherche globale");
        report.Groups.Single(g=>g.Substitute=="modification").Substitute="Durand DUPONT";
        Check(report.ReusesOriginal(),"refus d’une valeur source reconnue par un autre profil");
        var second=new RuleBook(store,"Support",false);
        second.Set(null,"12345-jdoe","Durand DUPONT",false);second.Save();
        report.FindPages("",store.SelectPages(session.Source,3),true);
        Check(report.Groups.Any(g=>g.Kind=="Identifiant"&&g.Conflict&&g.Substitute==""&&g.Hits.Single().Index==1),
            "conflit entre profils transformé en masque noir");
        var fallback=store.Duplicate(choices[0].Profile,"Défaut");store.SetDefault(fallback);
        var src=new SessionSource(SourceLink.Token("app:msedge.exe"));
        src.Add(session.Source.SiteAt(0));src.Add(null);src.Add("");
        Check(store.SelectPages(src,3).Select(c=>c.Name).SequenceEqual(new[]{"Portail","Défaut","Défaut"}),
            "défaut limité aux captures sans association");
        store.SetDefault(null);
        var pages=store.SelectPages(src,3);
        Check(pages[0].Profile!=null&&pages[1].Profile==null&&pages[1].Warning!=""&&pages[2].Profile==null,
            "absence de profil et site non identifié distingués");
        report.FindPages("",pages,true);
        Check(report.Groups.Count==9&&report.Groups.Where(g=>g.Profile==null).All(g=>g.Hits.Count==2),
            "détection standard indépendante sans profil");
        var other=store.Links().Single(x=>x.Name=="Support");
        var folder=Field<string>(store,"folder");
        var unavailable=Path.Combine(folder,"Support.cgocr");
        File.Move(unavailable,unavailable+".test");
        try{
            var degraded=store.SelectPages(session.Source,3);
            Check(degraded.Select(p=>p.Name).SequenceEqual(new[]{"Portail",I18n.T("Sans profil"),"Portail"})&&
                degraded[1].Warning.Contains((UiSample.In("indisponible","unavailable","disponible","nicht verfügbar","indisponível"))),"profil indisponible signalé sur la seule capture concernée");
        }finally{File.Move(unavailable+".test",unavailable);}
        store.UpdateLink(other.Key,other,choices[0].Profile);
        report.FindPages("",store.SelectPages(session.Source,3),true);
        Check(report.Groups.Count==5&&report.Groups.All(g=>g.Hits.Count==3),"deux sites réassociés au même profil");
    }
    static void TestRenameChoices(){
        ProfileStore store;
        var session=MixedSample(out store);
        string directory=Field<string>(store,"folder");
        var portal=store.Load("Portail");
        var copy=store.Duplicate(portal,"Équipe");
        store.SetDefault(copy);
        var ids=new[]{CaptureProfiles.Key(copy),CaptureProfiles.Key(portal),CaptureProfiles.None};
        session.SetChoices(ids);
        var output=new CaptureSession(session.Apply(new[]{true,true,true},false,true,null));
        string choiceFile=Path.Combine(output.Folder,CaptureProfiles.FileName);
        var before=File.ReadAllBytes(choiceFile);
        store.Rename(copy,"ÉQUIPE");
        store.Rename(store.Load("ÉQUIPE"),"Formation");
        store.Rename(store.Load("Formation"),"Démonstration");
        store.Rename(portal,"Portail local");
        var another=store.Duplicate(store.Load("Démonstration"),"Équipe");
        var reopened=new ProfileStore(directory);
        var again=new CaptureSession(output.Folder);
        var auto=reopened.SelectPages(again.Source,3);
        var mapped=CaptureProfiles.Resolve(reopened,auto,again.Choices);
        Check(mapped.Select(x=>x.Name).SequenceEqual(new[]{"Démonstration","Portail local",I18n.T("Sans profil")})&&
            mapped.All(x=>x.Reason==I18n.T("Manuel")&&x.Warning==""),"renommages successifs et casse, choix manuels restaurés sous les nouveaux noms");
        Check(auto[0].Name=="Portail local"&&reopened.LoadDefault().Name=="Démonstration","renommage simultané des choix manuels, automatiques et par défaut");
        Check(File.ReadAllBytes(choiceFile).SequenceEqual(before)&&!again.ChoicesChanged,"renommage sans réécriture du fichier de session");
        Check(CaptureProfiles.Key(another)!=ids[0],"une copie reprenant le nom historique ne récupère pas les affectations");
        var edit=new RuleBook(reopened,"Démonstration",false);
        edit.Set(null,"Projet test","Projet fictif",true);edit.Save();
        Check(CaptureProfiles.Key(edit.Draft)==ids[0]&&CaptureProfiles.Resolve(reopened,auto,ids)[0].Profile.Terms.Contains("Projet test"),
            "identité conservée après édition des règles du profil renommé");
        var saved=reopened.Save(edit.Draft.Name,edit.Draft,MergeSource().Groups);
        Check(CaptureProfiles.Key(saved)==ids[0],"identité conservée après mise à jour par la fenêtre OCR");
        var trimmed=new CaptureSession(again.Apply(new[]{true,false,true},false,true,null));
        Check(CaptureProfiles.Resolve(reopened,reopened.SelectPages(trimmed.Source,2),trimmed.Choices)[0].Name==saved.Name,
            "choix renommé conservé après tri et réouverture");
        var exported=saved.Serialize();
        Check(BitConverter.ToInt32(exported,0)==2&&CaptureProfiles.Key(OcrProfile.Parse(saved.Name,exported,true))!=ids[0],
            "réimport indépendant et format d’échange v2 préservé");
        reopened.Delete(saved);
        Check(CaptureProfiles.Resolve(reopened,auto,ids)[0].Warning.Contains((UiSample.In("indisponible","unavailable","disponible","nicht verfügbar","indisponível"))),
            "après suppression, aucun rattachement à une copie de mêmes règles");

        // Both profiles use the same rule secrets and have no stored identity token.
        var oldFolder=Path.Combine(directory,"ancien");
        Directory.CreateDirectory(oldFolder);
        var legacyStore=new ProfileStore(oldFolder);
        var purpose=System.Text.Encoding.UTF8.GetBytes("CaptureGuide.OCR.profile.v1");
        foreach(var name in new[]{"Source","Copie"}){
            var bytes=System.Security.Cryptography.ProtectedData.Protect(exported,purpose,System.Security.Cryptography.DataProtectionScope.CurrentUser);
            File.WriteAllBytes(Path.Combine(oldFolder,name+".cgocr"),bytes);
        }
        var original=legacyStore.Load("Source");
        var oldIds=new[]{SourceLink.Token("SOURCE")+original.PreferenceTag,SourceLink.Token("COPIE")+original.PreferenceTag,""};
        session.SetChoices(oldIds);
        var legacySession=new CaptureSession(session.Apply(new[]{true,true,true},false,true,null));
        var initial=legacyStore.SelectPages(legacySession.Source,3);
        Check(original.LegacyStorage&&CaptureProfiles.Resolve(legacyStore,initial,legacySession.Choices)[0].Name=="Source","session et profils 1.14 identifiés sans migration préalable");
        legacyStore.Rename(original,"Archives");
        var legacyBook=new RuleBook(legacyStore,"Copie",false);
        legacyBook.Set(null,"Terme ajouté","Exemple",true);legacyBook.Save();
        legacyStore.Rename(legacyBook.Draft,"Copie locale");
        var loaded=CaptureProfiles.Resolve(new ProfileStore(oldFolder),initial,legacySession.Choices);
        Check(loaded[0].Name=="Archives"&&loaded[1].Name=="Copie locale"&&!loaded[0].Profile.LegacyStorage&&loaded[2].Name==I18n.T("Sans profil"),
            "profils 1.14 distincts après premier renommage ou première édition");
        File.Copy(Path.Combine(oldFolder,"Archives.cgocr"),Path.Combine(oldFolder,"Copie externe.cgocr"));
        var ambiguous=CaptureProfiles.Resolve(legacyStore,initial,legacySession.Choices);
        Check(ambiguous[0].Warning.Contains((UiSample.In("indisponible","unavailable","disponible","nicht verfügbar","indisponível")))&&ambiguous[0].Profile==initial[0].Profile&&
            ambiguous[1].Name=="Copie locale","une copie de fichier ambiguë ne détourne aucun choix manuel");
    }
    static void TestManualProfiles(){
        ProfileStore store;
        var session=MixedSample(out store);
        var original=store.SelectPages(session.Source,3);
        var name=Field<string>(store,"folder");
        var links=File.ReadAllBytes(Path.Combine(name,"associations.dat"));
        store.SetDefault(original[0].Profile);
        var preference=File.ReadAllBytes(Path.Combine(name,"default.dat"));
        var specific=store.Duplicate(original[1].Profile,"Formation");
        string key=CaptureProfiles.Key(specific);
        Check(key!=CaptureProfiles.Key(original[1].Profile),"choix distinct pour deux profils issus d’une duplication");
        var draft=new[]{key,"",CaptureProfiles.None};
        var selected=CaptureProfiles.Resolve(store,original,draft);
        Check(selected.Select(p=>p.Name).SequenceEqual(new[]{"Formation","Support",I18n.T("Sans profil")})&&
            original[0].Name=="Portail"&&selected[1]==original[1],"choix locaux distincts des associations initiales");
        session.SetChoices(draft);
        Check(session.ChoicesChanged&&!File.Exists(Path.Combine(session.Folder,CaptureProfiles.FileName)),
            "choix en attente sans écriture dans la session initiale");
        var copy=new CaptureSession(session.Apply(new[]{true,false,true},true,true,null));
        Check(!copy.HasOtherFiles&&!copy.ChoicesChanged&&copy.Choices.SequenceEqual(new[]{key,CaptureProfiles.None}),
            "copie avec renumérotation des choix manuels");
        Check(!File.ReadAllText(Path.Combine(copy.Folder,CaptureProfiles.FileName)).Contains("Formation")&&
            !File.ReadAllText(Path.Combine(copy.Folder,"Etapes.csv")).Contains("Formation"),
            "aucun nom de profil en clair dans la sortie");
        var defaults=store.SelectPages(copy.Source,2);
        Check(defaults.All(c=>c.Name=="Portail")&&CaptureProfiles.Resolve(store,defaults,copy.Choices)[0].Name=="Formation",
            "réouverture et maintien des empreintes automatiques");
        var clean=new CaptureSession(session.Apply(new[]{false,true,false},false,true,null));
        Check(!File.Exists(Path.Combine(clean.Folder,CaptureProfiles.FileName)),"aucun fichier de choix si toutes les dérogations sont retirées");
        var book=new RuleBook(store,"Formation",false);
        book.Set(null,"Durand DUPONT","Contact 03",true);book.Save();
        Check(CaptureProfiles.Resolve(store,defaults,copy.Choices)[0].Profile.Count==3,"règles actualisées du profil manuel");
        store.Delete(book.Draft);
        var replacement=new RuleBook(store,"Formation",true);
        replacement.Set(null,"Essai","Nouveau",true);replacement.Save();
        var missing=CaptureProfiles.Resolve(store,defaults,copy.Choices);
        Check(missing[0].Warning.Contains((UiSample.In("indisponible","unavailable","disponible","nicht verfügbar","indisponível")))&&missing[0].Name=="Portail"&&missing[1].Profile==null,
            "profil supprimé et recréé sous le même nom non substitué silencieusement");
        copy.SetChoices(new[]{"",""});
        var reset=new CaptureSession(copy.Apply(new[]{true,true},true,false,null));
        Check(!reset.Choices.Any(k=>k!="")&&!File.Exists(Path.Combine(reset.Folder,CaptureProfiles.FileName))&&
            File.Exists(Path.Combine(copy.Backup,CaptureProfiles.FileName)),"retour automatique et sauvegarde des choix précédents");
        Check(links.SequenceEqual(File.ReadAllBytes(Path.Combine(name,"associations.dat")))&&
            preference.SequenceEqual(File.ReadAllBytes(Path.Combine(name,"default.dat"))),
            "associations et profil par défaut inchangés octet pour octet");
        var legacy=new CaptureSession(Sample());
        legacy.SetChoices(new[]{"",CaptureProfiles.Key(original[1].Profile),""});
        var old=new CaptureSession(legacy.Apply(new[]{true,true,true},false,true,null));
        Check(old.Source==null&&CaptureProfiles.Resolve(store,store.SelectPages(null,3),old.Choices)[1].Name=="Support",
            "choix manuel persistant dans une session sans Source.cgsrc");
        var csv=Path.Combine(old.Folder,"Etapes.csv");
        var rows=File.ReadAllLines(csv);
        rows[1]=rows[1].Replace(";manuel;",";resultat;");
        File.WriteAllLines(csv,rows);
        var changed=new CaptureSession(old.Folder);
        Check(changed.ChoicesUnreadable&&changed.HasOtherFiles&&changed.Choices.All(k=>k==""),
            "choix ignorés et original protégé si le CSV ne correspond plus");
        File.WriteAllBytes(Path.Combine(old.Folder,CaptureProfiles.FileName),new byte[]{0,1});
        Check(new CaptureSession(old.Folder).ChoicesUnreadable,"fichier de choix illisible signalé");
    }
    static void EditChoices(OcrWindow owner,Action<OcrWindow.CapturePicker> action,bool commit,bool picture=false){
        Exception error=null;
        using(var timer=new System.Windows.Forms.Timer{Interval=300}){
            timer.Tick+=async(sender,e)=>{
                var dialog=Application.OpenForms.OfType<OcrWindow.CapturePicker>().FirstOrDefault();
                timer.Stop();
                if(dialog==null)return;
                try{
                    action(dialog);
                    if(picture){
                        await Task.Delay(350);
                        using(var image=await new Source(Target.Demo(dialog.Handle),false).Take(true,null,false))
                            image.Image.Save("ocr-choix.png",ImageFormat.Png);
                    }
                    if(commit){
                        if(!dialog.save.Enabled)throw new Exception("Validation inactive");
                        dialog.save.PerformClick();
                    }else dialog.CancelButton.PerformClick();
                }catch(Exception ex){error=ex;dialog.Close();}
            };
            timer.Start();owner.ShowDetails();
            if(error!=null)throw error;
            if(timer.Enabled)throw new Exception("Sélection par capture indisponible");
        }
    }
    static void SelectRows(OcrWindow.CapturePicker picker,params int[] indices){
        picker.table.ClearSelection();
        foreach(int i in indices)picker.table.Rows[i].Selected=true;
    }
    static async Task<OcrReport> WaitRecognition(OcrWindow window){
        for(int i=0;i<600&&Field<bool>(window,"scanning");i++)await Task.Delay(100);
        var report=Field<OcrReport>(window,"report");
        Check(!Field<bool>(window,"scanning")&&report.Scanned==3&&Field<ComboBox>(window,"selector").Enabled,
            "lecture terminée et sélecteur accessible");
        return report;
    }
    public static async Task ProfileLanguageVisual(Form parent){
        ProfileStore store;
        var session=MixedSample(out store);
        string first=new LocalReader().Language;
        string second=OcrLanguage.Installed().Select(l=>l.LanguageTag).FirstOrDefault(t=>t!=first)??first;
        string original=OcrLanguage.Load(),ui=I18n.Choice;
        var profile=store.Load("Support");
        var key=CaptureProfiles.Key(profile);
        Check(profile.Recognition==""&&BitConverter.ToInt32(profile.Serialize(true),0)==3,"profil sans langue compatible");
        store.SetDefault(profile);
        using(var manager=new RuleManager(store)){
            manager.Show(parent);await Task.Delay(250);
            var choice=Field<ComboBox>(manager,"recognition");
            var book=Field<RuleBook>(manager,"book");
            Check(choice.Visible&&choice.Enabled&&choice.SelectedIndex==0&&book.Draft.Name=="Support","langue du profil initiale");
            Action<string> select=tag=>{
                choice.SelectedItem=choice.Items.Cast<RecognitionChoice>().Single(item=>item.Tag==tag);
                typeof(ComboBox).GetMethod("OnSelectionChangeCommitted",BindingFlags.Instance|BindingFlags.NonPublic)
                    .Invoke(choice,new object[]{EventArgs.Empty});
            };
            select(second);
            Check(book.Dirty&&book.Draft.Recognition==second&&store.Load("Support").Recognition=="","langue dans le brouillon uniquement");
            Field<Button>(manager,"undo").PerformClick();
            Check(!book.Dirty&&choice.SelectedIndex==0,"annulation de la langue");
            select(second);
            Field<Button>(manager,"save").PerformClick();
            profile=store.LoadDefault();
            Check(profile.Recognition==second&&CaptureProfiles.Key(profile)==key&&!book.Dirty,"langue mémorisée et identité stable");
            await Task.Delay(350);
            using(var image=await new Source(Target.Demo(manager.Handle),false).Take(true,null,false))
                image.Image.Save("langue-profil.png",ImageFormat.Png);
            manager.Close();
        }
        Check(BitConverter.ToInt32(profile.Serialize(),0)==8&&BitConverter.ToInt32(profile.Serialize(true),0)==9,
            "langue dans les formats local et partagé");
        string password=Guid.NewGuid().ToString("N");
        string export=Path.GetFullPath("test-"+Guid.NewGuid().ToString("N")+".cgocrx");
        ProfileExchange.Export(profile,export,password);
        var imported=store.Import(export,password,"Import");
        Check(imported.Recognition==second&&CaptureProfiles.Key(imported)!=key,"partage chiffré sans identité locale");
        var copy=store.Duplicate(imported,"Copie");
        store.Rename(copy,"Test");
        var book2=new RuleBook(store,"Test",false);
        Check(book2.Draft.Recognition==second,"copie et renommage");
        book2.Set(null,"Dossier Démo","Exemple",true,true,true);book2.Save();
        Check(store.Load("Test").Recognition==second&&store.Load("Test").Rules.Any(r=>r.MatchCase&&r.WholeWord),
            "la modification des règles conserve la langue");
        book2.SetRecognition("");book2.Save();
        Check(store.Load("Test").Recognition==""&&BitConverter.ToInt32(book2.Draft.Serialize(true),0)==7,"retour au réglage général");
        var plan=new MergePlan(profile,book2.Draft,true);
        Check(plan.Build("Fusion").Recognition==second,"langue du profil de départ à la fusion");
        var stale=profile.Edited(profile.Rules,null,"zz-ZZ");
        var stalePages=Enumerable.Repeat(new PageProfile(stale,""),3).ToArray();
        var missing=await new OcrReport(3).ForProfiles(session,stalePages,CancellationToken.None,(n,total)=>{});
        Check(missing.Language==first&&missing.LanguageFallback&&missing.FallbackAt(0)&&stale.Recognition=="zz-ZZ",
            "repli en cas de langue absente sans modifier le profil");
        using(var window=new OcrWindow(session,new MaskPlan[3],store)){
            window.Show(parent);
            var report=await WaitRecognition(window);
            var selector=Field<ComboBox>(window,"selector");int auto=selector.SelectedIndex;
            Check(report.LanguageAt(0)==first&&report.LanguageAt(1)==second&&report.LanguageAt(2)==first,
                "moteurs des sites A, B, A dès la première lecture");
            var data=Field<System.Collections.Generic.List<ReadLine>[]>(report,"pages");
            selector.SelectedItem="Support";
            report=await WaitRecognition(window);
            Check(report.Language==second&&Object.ReferenceEquals(data[1],Field<System.Collections.Generic.List<ReadLine>[]>(report,"pages")[1]),
                "choix global et réutilisation de la capture déjà lue dans cette langue");
            selector.SelectedIndex=0;
            report=await WaitRecognition(window);
            Check(report.Language==first,"sans profil reprend la préférence générale");
            selector.SelectedIndex=auto;
            report=await WaitRecognition(window);
            Check(report.LanguageAt(1)==second,"retour aux profils automatiques");
            EditChoices(window,d=>{
                SelectRows(d,0);d.choice.SelectedItem="Support";d.assign.PerformClick();
                Check(d.table.Rows[0].Cells[5].Value.ToString()==second,"langue indiquée dans la sélection");
            },true,true);
            report=await WaitRecognition(window);
            Check(report.LanguageAt(0)==second&&report.LanguageAt(2)==first,"changement du moteur pour une seule capture");
            window.Close();
        }
        Check(OcrLanguage.Load()==original&&I18n.Choice==ui,"réglages généraux inchangés");
    }
    public static async Task MixedVisual(Form parent){
        ProfileStore store;
        var session=MixedSample(out store);
        using(var window=new OcrWindow(session,new MaskPlan[3],store)){
            window.Show(parent);
            for(int i=0;i<200&&Field<bool>(window,"scanning");i++)await Task.Delay(100);
            var selector=Field<ComboBox>(window,"selector");
            var grid=Field<DataGridView>(window,"grid");
            int automatic=selector.SelectedIndex;
            Check(selector.Text.Contains((UiSample.In("par capture","per screenshot","por captura","pro Aufnahme","por captura")))&&grid.Columns[7].Visible&&grid.Rows.Count==9&&
                Field<LinkLabel>(window,"details").Visible&&!Field<Button>(window,"create").Enabled&&
                !Field<Button>(window,"update").Enabled,"sélection automatique et protection des profils en mode multisite");
            window.ClientSize=new Size(Math.Max(1160,window.Width*112/100),Math.Max(780,window.Height*114/100));
            var area=Screen.FromControl(window).WorkingArea;
            window.Size=new Size(Math.Min(area.Width,window.Width),Math.Min(area.Height,window.Height));
            window.Location=new Point(area.Left+(area.Width-window.Width)/2,area.Top+(area.Height-window.Height)/2);
            await Task.Delay(380);
            using(var image=await new Source(Target.Demo(window.Handle),false).Take(true,null,false))
                image.Image.Save("ocr-multisite.png",ImageFormat.Png);
            EditChoices(window,d=>{
                Check(d.table.Rows.Cast<DataGridViewRow>().Select(r=>r.Cells[1].Value.ToString())
                    .SequenceEqual(new[]{"Portail","Support","Portail"}),"détail du profil de chaque capture dans l’ordre du CSV");
                SelectRows(d,0,2);d.choice.SelectedItem="Support";d.assign.PerformClick();
                Check(d.Draft[0]!=""&&d.Draft[0]==d.Draft[2]&&d.Draft[1]=="","affectation multiple sans effet sur la ligne intermédiaire");
            },false);
            Check(window.ProfileChoices.All(k=>k=="")&&grid.Rows.Count==9,"annulation de la sélection multiple");
            selector.SelectedItem="Support";
            Check(!grid.Columns[7].Visible&&grid.Rows.Count==4&&Field<Button>(window,"update").Enabled,
                "dérogation manuelle avec profil unique");
            selector.SelectedIndex=0;
            Check(grid.Rows.Count==4&&Field<OcrProfile>(window,"active")==null,"dérogation sans profil");
            selector.SelectedIndex=automatic;
            Check(grid.Rows.Count==9&&grid.Columns[7].Visible,"retour aux associations par capture");
            var book=new RuleBook(store,"Formation",true);
            book.Set(null,"durand.dupont@example.org","formation@example.org",false);
            book.Set(null,"Durand DUPONT","Contact 04",true);book.Save();
            var support=grid.Rows.Cast<DataGridViewRow>().Single(r=>r.Cells[3].Value.ToString()=="aide@example.org");
            support.Cells[3].Value="centre@example.org";
            EditChoices(window,d=>{
                SelectRows(d,0,2);d.choice.SelectedItem="Formation";d.assign.PerformClick();
            },true,true);
            var report=Field<OcrReport>(window,"report");
            Check(selector.Text.Contains((UiSample.In("Personnalisé","Custom","Personalizado","Individuell","Personalizado")))&&report.Groups.Single(g=>g.Substitute=="formation@example.org").Hits.Count==2&&
                report.Groups.Single(g=>g.Substitute=="centre@example.org").Hits.Single().Index==1,
                "règles du nouveau profil et correction de la capture non sélectionnée conservée");
            EditChoices(window,d=>{
                SelectRows(d,0);d.choice.SelectedIndex=0;d.assign.PerformClick();
            },true);
            Check(window.ProfileChoices[0]==CaptureProfiles.None&&report.Groups.Count(g=>g.Profile==null)==4,
                "sans profil explicite sur une seule capture");
            EditChoices(window,d=>{
                SelectRows(d,0);d.restore.PerformClick();
            },true);
            Check(window.ProfileChoices[0]==""&&window.ProfileChoices[2]!=""&&
                report.Groups.Single(g=>g.Substitute=="portail@example.org").Hits.Single().Index==0,"rétablissement automatique individuel");
            EditChoices(window,d=>{
                SelectRows(d,0,1,2);d.restore.PerformClick();
            },true);
            Check(window.ProfileChoices.All(k=>k=="")&&selector.Text.Contains((UiSample.In("Automatique","Automatic","Automático","Automatisch","Automático")))&&grid.Rows.Count==9,
                "rétablissement automatique collectif");
            Field<Button>(window,"accept").PerformClick();
            Check(window.Result!=null&&window.Result[1].TextCount==3&&window.Result[2].Count==5,
                "validation des propositions multisites dans la fenêtre OCR");
            window.Close();
        }
        var legacy=new CaptureSession(Sample());
        using(var window=new OcrWindow(legacy,new MaskPlan[3],store)){
            window.Show(parent);
            for(int i=0;i<200&&Field<bool>(window,"scanning");i++)await Task.Delay(100);
            Check(Field<LinkLabel>(window,"details").Visible,"choix accessible sans association de site");
            EditChoices(window,d=>{
                SelectRows(d,1);d.choice.SelectedItem="Portail";d.assign.PerformClick();
            },true);
            Field<Button>(window,"accept").PerformClick();
            Check(window.Result[0].Count==4&&window.Result[1].Count==5&&window.Result[2].Count==4&&
                window.ProfileChoices[1]!=""&&legacy.Choices[1]=="","préparation du seul profil choisi sans écriture anticipée");
            window.Close();
        }
        // Exercise the real editor, commit only to a new copy, and reload that copy.
        var single=new CaptureSession(Sample(SourceLink.App("msedge.exe"),Enumerable.Repeat(SourceLink.Site("portail.example.org"),3).ToArray()));
        CaptureSession saved;
        using(var editor=new SortWindow(store))
        using(var timer=new System.Windows.Forms.Timer{Interval=150}){
            Check(editor.LoadSession(single.Folder,parent),"ouverture d’une session sur un seul site");
            editor.Show(parent);
            Exception failure=null;
            timer.Tick+=(sender,e)=>{
                var dialog=Application.OpenForms.OfType<OcrWindow>().FirstOrDefault();
                if(dialog==null||Field<bool>(dialog,"scanning"))return;
                timer.Stop();
                try{
                    EditChoices(dialog,d=>{
                        SelectRows(d,1);d.choice.SelectedItem="Support";d.assign.PerformClick();
                    },true);
                    Field<Button>(dialog,"accept").PerformClick();
                    if(dialog.DialogResult!=DialogResult.OK||dialog.Result==null)throw new Exception("Échec de préparation. "+Field<Label>(dialog,"note").Text);
                }catch(Exception ex){failure=ex;dialog.Close();}
            };
            timer.Start();
            await (Task)typeof(SortWindow).GetMethod("Detect",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(editor,null);
            if(failure!=null)throw failure;
            var pending=Field<CaptureSession>(editor,"session");
            var zones=Field<MaskPlan[]>(editor,"masks");
            Check(pending.ChoicesChanged&&pending.Choices[1]!=""&&zones[0].Count==5&&zones[1].TextCount==3&&
                zones[2].Count==5,"transfert des choix et des zones dans l’éditeur");
            saved=new CaptureSession(pending.Apply(new[]{false,true,true},false,true,null,null,zones));
            Check(saved.Rows.Count==2&&!saved.HasOtherFiles&&saved.Choices[0]==pending.Choices[1],"choix conservés dans la copie des images traitées");
            pending.SetChoices(single.Choices);Array.Clear(zones,0,zones.Length);editor.Close();
        }
        using(var reopened=new OcrWindow(saved,new MaskPlan[2],store)){
            reopened.Show(parent);
            for(int i=0;i<200&&Field<bool>(reopened,"scanning");i++)await Task.Delay(100);
            Check(Field<ComboBox>(reopened,"selector").Text.Contains((UiSample.In("Personnalisé","Custom","Personalizado","Individuell","Personalizado")))&&
                Field<PageProfile[]>(reopened,"byPage").Select(p=>p.Name).SequenceEqual(new[]{"Support","Portail"}),
                "profils manuel et automatique retrouvés dans la fenêtre OCR après réouverture");
            reopened.Close();
        }
        store.Rename(store.Load("Support"),"Support interne");
        using(var reopened=new OcrWindow(saved,new MaskPlan[2],store)){
            reopened.Show(parent);
            for(int i=0;i<200&&Field<bool>(reopened,"scanning");i++)await Task.Delay(100);
            Check(Field<PageProfile[]>(reopened,"byPage").Select(p=>p.Name).SequenceEqual(new[]{"Support interne","Portail"}),
                "la fenêtre OCR affiche le nouveau nom et préserve le choix automatique voisin");
            reopened.Close();
        }
    }
    static async Task ExercisePlacement(FluentForm form,bool save){
        var role=form.Role;
        var screens=Screen.AllScreens.OrderBy(x=>x.Primary).ToArray();
        int id=(int)role;
        string path="bounds-"+role+".txt";
        if(save){
            var area=screens[(id-(Fluent.Dark?1:0))%screens.Length].WorkingArea;
            form.Location=new Point(area.Left+14+id*3,area.Top+10+id*2);
            await Task.Delay(150);
            form.Size=new Size(Math.Min(area.Width-80,form.MinimumSize.Width+55+id*5),
                Math.Min(area.Height-60,form.MinimumSize.Height+43+id*3));
            await Task.Delay(160);
            Check(form.FormBorderStyle==FormBorderStyle.Sizable&&area.Contains(form.Bounds),"taille réglable et visible "+role);
            File.WriteAllText(path,form.Bounds.ToString());
            if(role==WindowRole.Fusion)form.WindowState=FormWindowState.Maximized;
            if(role==WindowRole.Tri)form.WindowState=FormWindowState.Minimized;
            await Task.Delay(100);
        }else{
            if(role==WindowRole.Fusion){
                Check(form.WindowState==FormWindowState.Maximized,"comparaison rouverte maximisée");
                form.WindowState=FormWindowState.Normal;await Task.Delay(250);
            }
            if(role==WindowRole.Tri)Check(form.WindowState==FormWindowState.Normal,"tri rouvert visible après réduction");
            Check(form.Bounds.ToString()==File.ReadAllText(path),"position indépendante "+role+" "+form.Bounds);
        }
        Check(Math.Abs(form.LayoutScale-WindowMemory.Dpi(form)/96f)<0.01,"échelle de la fenêtre "+role);
        if(!save){
            if(role==WindowRole.Tri){
                var grid=Field<DataGridView>(form,"grid");
                for(int i=0;i<80&&Field<PictureBox>(form,"picture").Image==null;i++)await Task.Delay(50);
                Check(!grid.Rows[0].Cells[0].ContentBounds.IsEmpty,"case Garder visible après restauration");
            }
            using(var image=await new Source(Target.Demo(form.Handle),false).Take(true,null,false))
                image.Image.Save("test-"+role+".png",ImageFormat.Png);
        }
    }
    static void CheckModal(Form owner,Action open,WindowRole role,bool save){
        using(var timer=new System.Windows.Forms.Timer{Interval=230}){
            Exception error=null;
            bool fired=false;
            timer.Tick+=async(s,e)=>{
                var dialog=Application.OpenForms.OfType<FluentForm>().LastOrDefault(f=>f.Owner==owner&&f.Visible);
                if(dialog==null)return;
                timer.Stop();fired=true;
                try{
                    Check(dialog.Role==role,"identité de la boîte "+role);
                    await ExercisePlacement(dialog,save);
                }catch(Exception ex){error=ex;}
                finally{if(!dialog.IsDisposed)dialog.Close();}
            };
            timer.Start();open();
            if(error!=null)throw error;
            if(!fired||WindowMemory.Load(role)==null)throw new Exception("Placement manquant "+role);
        }
    }
    public static async Task SecondaryVisual(Form parent,bool save){
        ProfileStore store;
        var session=MixedSample(out store);
        var main=LocalPreference.Read(WindowMemory.FileName,192);
        var draft=new RuleBook(store,"Portail",false);
        var source=draft.Draft;
        var expected=Directory.GetFiles(Field<string>(store,"folder"),"*.cgocr")
            .OrderBy(x=>x).SelectMany(File.ReadAllBytes).ToArray();
        using(var shot=session.Rows[0].Clean()){
            Func<FluentForm>[] factories={
                ()=>new NoteWindow(shot,new TextNote[0]),()=>new TitleWindow("",1,false),()=>new SortWindow(store),()=>new CropWindow(shot,null,"Démonstration"),
                ()=>new MaskWindow(shot,null,null,"Démonstration"),
                ()=>new OcrWindow.CapturePicker(session,store,store.SelectPages(session.Source,3),session.Choices),
                ()=>new RuleManager.LinkWindow(store,source.Name),
                ()=>new ShareWindow(store),
                ()=>new MergeWindow(new MergePlan(source,store.Load("Support"),true),store.Names()),
                ()=>new RuleManager.RuleDialog(draft,null),
                ()=>new RuleManager.RuleDialog(draft,source.Rules.First())
            };
            foreach(var factory in factories)using(var form=factory()){
                var editor=form as SortWindow;
                if(editor!=null&&!editor.LoadSession(session.Folder,parent))throw new Exception("Session de démonstration");
                CheckModal(parent,()=>form.ShowDialog(parent),form.Role,save);
            }
        }
        using(var manager=new RuleManager(store)){
            manager.Show(parent);await Task.Delay(220);
            await ExercisePlacement(manager,save);
            var position=manager.Bounds;
            var buttons=new[]{"create","rename","duplicate","deleteProfile"};
            var roles=new[]{WindowRole.CreationProfil,WindowRole.Renommage,WindowRole.Duplication,WindowRole.Suppression};
            for(int i=0;i<buttons.Length;i++)
                CheckModal(manager,()=>Field<Button>(manager,buttons[i]).PerformClick(),roles[i],save);
            Check(position==manager.Bounds,"position du gestionnaire préservée par les quatre boîtes");
            manager.Close();
        }
        using(var ocr=new OcrWindow(session,new MaskPlan[3],store)){
            ocr.Show(parent);
            for(int i=0;i<200&&Field<bool>(ocr,"scanning");i++)await Task.Delay(100);
            await ExercisePlacement(ocr,save);
            CheckModal(ocr,()=>typeof(OcrWindow).GetMethod("NewName",BindingFlags.NonPublic|BindingFlags.Instance)
                .Invoke(ocr,new object[]{2}),WindowRole.CreationDepuisOcr,save);
            ocr.Close();
        }
        using(var editor=new MarkerWindow(MarkerStyle.Standard,true)){
            editor.Show(parent);await ExercisePlacement(editor,save);editor.Close();
        }
        var styles=new MarkerLibrary();
        using(var editor=new MarkerExchangeWindow(styles,new[]{new MarkerTransfer("Guide bleu",MarkerStyle.Standard,"Guide bleu")},false)){
            editor.Show(parent);await ExercisePlacement(editor,save);editor.Close();
        }
        var keys=Enum.GetValues(typeof(WindowRole)).Cast<WindowRole>().Where(x=>x!=WindowRole.Accueil).ToArray();
        Check(keys.Length==20&&keys.Select(WindowMemory.FileFor).Distinct().Count()==keys.Length&&keys.All(k=>WindowMemory.Load(k)!=null),
            "les fenêtres secondaires ont des préférences distinctes");
        Check(main==LocalPreference.Read(WindowMemory.FileName,192),"aucune écriture de la disposition principale");
        Check(expected.SequenceEqual(Directory.GetFiles(Field<string>(store,"folder"),"*.cgocr").OrderBy(x=>x).SelectMany(File.ReadAllBytes)),
            "annulation sans modification des profils");
    }
    public static async Task ResetWindowsVisual(Form parent){
        var roles=Enum.GetValues(typeof(WindowRole)).Cast<WindowRole>().ToArray();
        var screen=Screen.AllScreens.OrderBy(x=>x.Primary).First();
        var area=screen.WorkingArea;
        var normal=new Rectangle(area.Left+32,area.Top+42,980,650);
        var saved=new WindowMemory(WindowMemory.Identity(screen),area,normal,96,true);
        Check(roles.Length==21&&roles.All(r=>saved.Save(r)),"21 dispositions de test enregistrées");
        var root=LocalPreference.Folder;
        var profiles=Path.Combine(root,"ProfilsOCR");
        Directory.CreateDirectory(profiles);
        var book=new RuleBook(new ProfileStore(profiles),"Test fenêtres",true);
        book.Set(null,"Durand DUPONT","Contact 02",true);book.Save();
        var original=File.ReadAllBytes(Path.Combine(profiles,"Test fenêtres.cgocr"));
        string neighbor="fenetre-autre.txt";
        Check(LocalPreference.Write(neighbor,"autre")&&ThemePreference.Save(AppTheme.Windows),"préférences de contrôle");
        var theme=File.ReadAllBytes(Path.Combine(root,"theme.txt"));
        Check(StyleConflictPreference.Markers.Save(MarkerAction.Keep),"préférence de conflit avant réinitialisation");
        Check(StyleConflictPreference.Text.Save(MarkerAction.Replace),"préférence des textes avant réinitialisation");
        var target=Target.Demo(parent.Handle);
        using(var ui=new Dashboard(target,true)){
            ui.Show(parent);await Task.Delay(350);
            Check(ui.WindowState==FormWindowState.Maximized&&Screen.FromControl(ui).DeviceName==screen.DeviceName,
                "départ avec un accueil maximisé sur l’écran choisi");
            var prefs=Field<Button>(ui,"preferences");
            var reset=Field<Button>(ui,"resetWindows");
            var cancel=Field<Button>(ui,"cancelReset");
            prefs.PerformClick();
            var initialButton=reset.RectangleToScreen(reset.ClientRectangle);
            reset.PerformClick();
            Check(!reset.RectangleToScreen(reset.ClientRectangle).IntersectsWith(initialButton),"un double-clic sur le bouton initial ne peut pas confirmer");
            Check(cancel.Visible&&cancel.Focused&&roles.All(r=>WindowMemory.Load(r)!=null),"confirmation sans suppression anticipée");
            cancel.PerformClick();
            Check(!cancel.Visible&&roles.All(r=>WindowMemory.Load(r)!=null)&&ui.WindowState==FormWindowState.Maximized,
                "annulation sans déplacement ni écriture");
            reset.PerformClick();
            typeof(Dashboard).GetMethod("ProcessCmdKey",BindingFlags.NonPublic|BindingFlags.Instance)
                .Invoke(ui,new object[]{new Message(),Keys.Escape});
            Check(prefs.Visible&&!cancel.Visible&&roles.All(r=>WindowMemory.Load(r)!=null)&&reset.Visible,
                "Échap abandonne la confirmation et garde les paramètres ouverts");
            reset.PerformClick();
            Field<Button>(ui,"home").PerformClick();prefs.PerformClick();
            Check(!cancel.Visible&&roles.All(r=>WindowMemory.Load(r)!=null),"changement de page annulant la confirmation");
            reset.PerformClick();reset.PerformClick();await Task.Delay(400);
            var work=Screen.PrimaryScreen.WorkingArea;
            float scale=WindowMemory.Dpi(ui)/96f;
            LogReset(ui,work);
            Check(ui.WindowState==FormWindowState.Normal&&Screen.FromControl(ui).Primary&&work.Contains(ui.Bounds)&&
                Math.Abs(ui.Left*2+ui.Width-work.Left*2-work.Width)<=1&&Math.Abs(ui.Top*2+ui.Height-work.Top*2-work.Height)<=1,
                "accueil normal centré sur le principal");
            Check(Math.Abs(ui.ClientSize.Width-820*scale)<=1&&Math.Abs(ui.ClientSize.Height-550*scale)<=1,"dimensions initiales de l’accueil");
            Check(roles.All(r=>!File.Exists(Path.Combine(root,WindowMemory.FileFor(r)))),"préférences de placement effacées");
            Check(theme.SequenceEqual(File.ReadAllBytes(Path.Combine(root,"theme.txt")))&&LocalPreference.Read(neighbor,20)=="autre"&&
                original.SequenceEqual(File.ReadAllBytes(Path.Combine(profiles,"Test fenêtres.cgocr"))),"thème, profil et fichier tiers inchangés");
            Check(Field<Label>(ui,"placementHint").ForeColor==Fluent.Success,"confirmation visuelle de la réussite");
            Check(StyleConflictPreference.Markers.Load()==MarkerAction.Keep&&Field<ComboBox>(ui,"conflictDefault").SelectedItem.ToString()==I18n.T("Conserver"),
                "préférence relue et préservée par la réinitialisation des fenêtres");
            Check(StyleConflictPreference.Text.Load()==MarkerAction.Replace&&Field<ComboBox>(ui,"textConflictDefault").SelectedItem.ToString()==I18n.T("Remplacer"),
                "choix des textes préservé par la réinitialisation des fenêtres");
            using(var image=await new Source(Target.Demo(ui.Handle),false).Take(true,null,false))
                image.Image.Save("reset-ok.png",ImageFormat.Png);
            ui.Close();
        }
        Check(WindowMemory.Load()==null,"la simple fermeture ne recrée pas l’ancien placement");
        using(var ui=new Dashboard(target,true)){
            ui.Show(parent);await Task.Delay(250);
            var prefs=Field<Button>(ui,"preferences");
            var reset=Field<Button>(ui,"resetWindows");
            var cancel=Field<Button>(ui,"cancelReset");
            prefs.PerformClick();reset.PerformClick();await Task.Delay(230);
            using(var image=await new Source(Target.Demo(ui.Handle),false).Take(true,null,false))
                image.Image.Save("reinitialisation.png",ImageFormat.Png);
            ui.Size=ui.MinimumSize;await Task.Delay(220);
            Check(HitTest(ui,reset)&&HitTest(ui,cancel)&&!ui.VerticalScroll.Visible,"boutons de confirmation à la taille minimale");
            using(var image=await new Source(Target.Demo(ui.Handle),false).Take(true,null,false))
                image.Image.Save("reset-min.png",ImageFormat.Png);
            var key=WindowMemory.FileFor(WindowRole.Profils);
            Check(saved.Save(WindowRole.Profils)&&LocalPreference.Write(WindowMemory.FileFor(WindowRole.Tri),"illisible"),
                "préparation du test de fichier verrouillé");
            using(var locked=new FileStream(Path.Combine(root,key),FileMode.Open,FileAccess.Read,FileShare.None)){
                reset.PerformClick();
                Check(Field<Label>(ui,"placementHint").ForeColor==Fluent.Danger&&File.Exists(locked.Name)&&
                    !File.Exists(Path.Combine(root,WindowMemory.FileFor(WindowRole.Tri))),"avertissement et poursuite si un fichier est verrouillé");
            }
            reset.PerformClick();reset.PerformClick();
            Check(WindowMemory.Load(WindowRole.Profils)==null&&Field<Label>(ui,"placementHint").ForeColor==Fluent.Success,"nouvel essai et préférences absentes");
            using(var child=new RuleManager(new ProfileStore(profiles))){
                child.Show(ui);await Task.Delay(230);
                Check(child.WindowState==FormWindowState.Normal&&Screen.FromControl(child).Primary,"gestionnaire replacé par défaut");
                child.Close();
            }
            Check(WindowMemory.Load(WindowRole.Profils)!=null,"mémorisation secondaire réactivée");
            ui.Left+=25;ui.Close();
        }
        Check(WindowMemory.Load()!=null,"nouveau déplacement de l’accueil mémorisé");
    }
    static void LogReset(Form ui,Rectangle work){
        Console.WriteLine("Accueil "+ui.Bounds+" client "+ui.ClientSize+" bureau "+work);
    }
    public static void CheckTheme(string expected){
        Check(Fluent.Choice.ToString()==expected,"préférence relue au lancement "+expected);
        if(expected!="Windows")Check(Fluent.Dark==(expected=="Dark"),"priorité du thème choisi sur Windows");
    }
    static void CheckShortcutTips(Dashboard ui,Keys[] expected,string step){
        var tips=Field<ToolTip>(ui,"shortcutTips");
        var keys=Field<Label[]>(ui,"shortcutLabels");
        var actions=Field<Label[]>(ui,"shortcutActions");
        string[] phrases={
            I18n.T(" pour capturer la zone (fenêtre ou onglet)."),
            I18n.T(" pour capturer la zone (fenêtre ou onglet) en marquant l’emplacement de la souris."),
            I18n.T(" pour suspendre les captures pendant une saisie confidentielle.\r\nAppuyez de nouveau pour reprendre les captures."),
            I18n.T(" pour terminer la session.")
        };
        for(int i=0;i<expected.Length;i++){
            string text=tips.GetToolTip(keys[i]);
            Check(text==Shortcuts.Label(expected[i])+phrases[i]&&(i!=2||text.Contains("\r\n"))
                &&tips.GetToolTip(actions[i])==text&&keys[i].AccessibleDescription==text&&actions[i].AccessibleDescription==text,
                "infobulle de la touche et du libellé "+(i+1)+" "+step);
        }
    }
    static async Task HoverShortcutTips(Dashboard ui){
        var tips=Field<ToolTip>(ui,"shortcutTips");
        var keys=Field<Label[]>(ui,"shortcutLabels");
        var actions=Field<Label[]>(ui,"shortcutActions");
        Control shown=null;
        PopupEventHandler popup=(s,e)=>shown=e.AssociatedControl;
        var original=Cursor.Position;
        var last=original;
        tips.Popup+=popup;
        try{
            ui.Activate();
            await Task.Delay(250);
            using(var target=new Form{Text="Cible de démonstration",StartPosition=FormStartPosition.Manual,
                Bounds=new Rectangle(ui.Right-240,ui.Top+60,220,140),ShowInTaskbar=false}){
                target.Show();target.Activate();await Task.Delay(250);
                foreach(var part in keys.Concat(actions)){
                    Check(part.Visible&&target.ContainsFocus,"volet visible et cible active");
                    shown=null;
                    last=part.PointToScreen(new Point(part.Width/2,part.Height/2));
                    Cursor.Position=last;
                    for(int i=0;i<32&&shown!=part;i++)await Task.Delay(50);
                    Check(shown==part&&target.ContainsFocus,"survol sans clic ni prise de focus de "+part.Text);
                }
            }
        }finally{
            tips.Popup-=popup;
            if(Cursor.Position==last)Cursor.Position=original;
        }
    }
    static async Task ShortcutVisual(Dashboard ui){
        var defaults=new[]{Keys.Alt|Keys.Q,Keys.Alt|Keys.Z,Keys.Alt|Keys.D,Keys.Alt|Keys.F};
        Check(Shortcuts.Load().SequenceEqual(defaults),"quatre raccourcis par défaut avec Alt et Q, Z, D, F");
        CheckShortcutTips(ui,defaults,"au démarrage");
        if(Environment.GetEnvironmentVariable("CLICKBADGE_TEST_HOVER")=="1")await HoverShortcutTips(ui);
        Check(Enumerable.Range(65,26).All(k=>new[]{Keys.Control,Keys.Alt,Keys.Control|Keys.Alt}.All(m=>Shortcuts.Allowed(m|(Keys)k))),
            "78 combinaisons admises");
        foreach(var invalid in new[]{Keys.Control|Keys.Shift|Keys.E,Keys.Alt|Keys.Shift|Keys.B,Keys.Control|Keys.D1,
            Keys.M,Keys.Control|Keys.Alt|Keys.F7,Keys.Shift|Keys.Alt|Keys.Control|Keys.S})
            Check(!Shortcuts.Allowed(invalid),"refus de "+invalid);
        Check(!Shortcuts.Save(new[]{defaults[0],defaults[0],defaults[2],defaults[3]}),"refus d’écrire un doublon");
        var open=Field<FluentButton>(ui,"openShortcuts");
        var edit=Field<FluentButton[]>(ui,"editShortcut");
        var save=Field<FluentButton>(ui,"saveShortcuts");
        var reset=Field<FluentButton>(ui,"resetShortcuts");
        var labels=Field<Label[]>(ui,"shortcutLabels");
        var page=Field<TableLayoutPanel>(ui,"shortcutPage");
        var input=typeof(Dashboard).GetMethod("ProcessCmdKey",BindingFlags.NonPublic|BindingFlags.Instance);
        Action<Keys> key=k=>input.Invoke(ui,new object[]{new Message(),k});
        Field<FluentButton>(ui,"preferences").PerformClick();open.PerformClick();
        await Task.Delay(260);
        Check(page.Visible&&!save.Enabled&&edit.All(b=>b.Visible)&&labels.Select(b=>b.Text).SequenceEqual(defaults.Select(Shortcuts.Label)),
            "éditeur de raccourcis accessible et cohérent avec l’accueil");
        using(var image=await new Source(Target.Demo(ui.Handle),false).Take(true,null,false))
            image.Image.Save("raccourcis.png",ImageFormat.Png);
        var normal=ui.Bounds;
        ui.Size=ui.MinimumSize;await Task.Delay(150);
        Check(new[]{save,reset,edit[3]}.All(b=>ui.ClientRectangle.Contains(ui.RectangleToClient(b.RectangleToScreen(b.ClientRectangle)))),
            "raccourcis accessibles à la taille minimale");
        using(var image=await new Source(Target.Demo(ui.Handle),false).Take(true,null,false))
            image.Image.Save("raccourcis-mini.png",ImageFormat.Png);
        ui.Bounds=normal;await Task.Delay(180);
        edit[0].PerformClick();key(Keys.Control|Keys.Shift|Keys.A);
        Check(!save.Enabled&&Field<Label>(ui,"shortcutMessage").Text.Contains((UiSample.In("sans Maj","without Shift","sin Mayús","ohne Umschalt","sem Shift"))),"saisie avec Maj refusée");
        key(Keys.Escape);Check(page.Visible&&edit[0].Text=="Alt + Q","Échap annule la saisie seule");
        edit[0].PerformClick();key(defaults[1]);
        Check(!save.Enabled&&edit[1].BackColor==Fluent.Danger,"doublons mis en évidence avant enregistrement");
        edit[1].PerformClick();key(defaults[0]);
        Check(save.Enabled,"permutation des raccourcis possible");
        key(Keys.Escape);open.PerformClick();
        Check(!save.Enabled&&edit[1].Text=="Alt + Z","fermeture sans enregistrement");
        var custom=new[]{Keys.Alt|Keys.J,Keys.Control|Keys.Alt|Keys.K,Keys.Control|Keys.B,Keys.Control|Keys.X};
        for(int i=0;i<custom.Length;i++){edit[i].PerformClick();key(custom[i]);}
        Check(edit[1].Text=="Alt Gr + K"&&save.Enabled,"saisie de Ctrl, Alt et Alt Gr");
        CheckShortcutTips(ui,defaults,"avant validation");
        using(var owner=new Form()){
            Check(Shortcuts.Register(owner.Handle,90,custom[0]),"réservation pour simuler un conflit Windows");
            try{
                save.PerformClick();
                Check(Shortcuts.Load().SequenceEqual(defaults)&&Field<Label>(ui,"shortcutMessage").Text.Contains((UiSample.In("indisponible","unavailable","disponible","nicht verfügbar","indisponível"))),
                    "conflit Windows signalé sans écrasement");
            }finally{Shortcuts.UnregisterHotKey(owner.Handle,90);}
        }
        save.PerformClick();
        CheckShortcutTips(ui,custom,"après personnalisation");
        Check(Shortcuts.Load().SequenceEqual(custom)&&labels.Select(b=>b.Text).SequenceEqual(custom.Select(Shortcuts.Label)),
            "persistance et actualisation des quatre commandes");
        using(var reopened=new Dashboard(Target.Demo(ui.Handle))){
            Check(Field<Keys[]>(reopened,"shortcuts").SequenceEqual(custom),"préférence relue dans une nouvelle fenêtre");
            CheckShortcutTips(reopened,custom,"après réouverture");
        }
        reset.PerformClick();
        Check(Shortcuts.Load().SequenceEqual(custom)&&save.Enabled,"restauration en attente de validation");
        save.PerformClick();
        Check(Shortcuts.Load().SequenceEqual(defaults)&&!save.Enabled,"valeurs par défaut rétablies");
        CheckShortcutTips(ui,defaults,"après restauration");
        Check(LocalPreference.Read("raccourcis.txt",64)=="AQAZADAF","valeurs par défaut écrites sur disque");
        Check(LocalPreference.Write("raccourcis.txt","CJGKAFCX")&&Shortcuts.Load().SequenceEqual(
            new[]{Keys.Control|Keys.J,Keys.Control|Keys.Alt|Keys.K,Keys.Alt|Keys.F,Keys.Control|Keys.X}),
            "raccourcis personnalisés de la version 1.20 conservés");
        Check(LocalPreference.Write("raccourcis.txt","CACQCWCX")&&Shortcuts.Load().SequenceEqual(
            new[]{Keys.Control|Keys.A,Keys.Control|Keys.Q,Keys.Control|Keys.W,Keys.Control|Keys.X}),"préférence explicite de la version 1.20 conservée");
        foreach(var value in new[]{"CA","CACAAGCD","XCABACAD","C1ABACAD",new string('Z',99)}){
            Check(LocalPreference.Write("raccourcis.txt",value)&&Shortcuts.Load().SequenceEqual(defaults),"préférence invalide ignorée");
        }
        Check(Shortcuts.Save(defaults),"réécriture des préférences de test");
        key(Keys.Escape);Field<FluentButton>(ui,"home").PerformClick();
    }
    [System.Runtime.InteropServices.DllImport("user32.dll",EntryPoint="SendMessageW")]
    static extern IntPtr GetWindowIcon(IntPtr window,uint message,IntPtr size,IntPtr dpi);
    static void CheckWindowIcons(Form window){
        const uint WM_GETICON=0x007F;
        Check(window.ShowInTaskbar&&window.ShowIcon&&window.Icon!=null,"icône de la fenêtre principale et présence dans la barre des tâches");
        foreach(int size in new[]{0,1}){
            IntPtr handle=GetWindowIcon(window.Handle,WM_GETICON,new IntPtr(size),IntPtr.Zero);
            Check(handle!=IntPtr.Zero,"icône Windows "+(size==0?"petite":"grande"));
            using(var bitmap=Icon.FromHandle(handle).ToBitmap()){
                Color ring=bitmap.GetPixel(bitmap.Width/5,bitmap.Height/2);
                Color badge=bitmap.GetPixel(bitmap.Width*2/3,bitmap.Height/4);
                Check(ring.B>ring.R&&badge.R>badge.B&&bitmap.GetPixel(0,0).A==0,"anneau bleu, pastille rouge et fond transparent");
            }
        }
    }
    public static async Task HomeVisual(Form parent){
        using(var shot=new CaptureSession(Sample()).Rows[0].Clean())
        using(var demo=new Form{Text=UiSample.In("Démonstration","Demo","Demo","Demo","Demo"),ClientSize=shot.Image.Size,ShowIcon=false,
            BackgroundImage=shot.Image,BackgroundImageLayout=ImageLayout.Zoom}){
            demo.Show(parent);
            using(var ui=new Dashboard(Target.Demo(demo.Handle))){
                Field<Label>(ui,"folder").Text=@"C:\Captures";
                ui.Show(parent);
                await Task.Delay(400);
                CheckWindowIcons(ui);
                await ui.Inspect();
                await Task.Delay(350);
                using(var image=await new Source(Target.Demo(ui.Handle),false).Take(true,null,false))
                    image.Image.Save("interface.png",ImageFormat.Png);
                float scale;
                using(var g=ui.CreateGraphics())scale=g.DpiX/96f;
                var brand=Field<Label>(ui,"brand");
                Check(brand.Visible&&brand.Width>=TextRenderer.MeasureText(brand.Text,brand.Font).Width,
                    "titre du panneau latéral visible à la résolution de l’écran");
                Check(Field<Button>(ui,"go").Enabled,"aperçu prêt à démarrer");
                Check(ui.ClientSize.Width<=821*scale&&ui.ClientSize.Height<=551*scale&&!ui.VerticalScroll.Visible&&!ui.HorizontalScroll.Visible,
                    "accueil compact sans défilement au démarrage");
                var themeSettings=Field<FluentButton>(ui,"preferences");
                var home=Field<FluentButton>(ui,"home");
                var preview=Field<PictureBox>(ui,"preview");
                var shotBefore=preview.Image;
                var normal=ui.Bounds;
                var before=preview.Size;
                var tiles=Field<ThemeTile[]>(ui,"themes");
                var initial=Fluent.Dark;
                themeSettings.PerformClick();
                await Task.Delay(350);
                Check(themeSettings.Current&&!home.Current&&tiles[0].Checked&&tiles.All(t=>t.Visible&&t.Width>0),
                    "page de paramètres accessible et choix Windows par défaut");
                using(var image=await new Source(Target.Demo(ui.Handle),false).Take(true,null,false))
                    image.Image.Save("parametres.png",ImageFormat.Png);
                var conflict=Field<ComboBox>(ui,"conflictDefault");
                Check(conflict.Visible&&conflict.SelectedItem.ToString()==I18n.T("Créer une copie")&&conflict.Items.Count==3,
                    "choix initial et trois actions proposées dans les paramètres");
                var textConflict=Field<ComboBox>(ui,"textConflictDefault");
                Check(textConflict.Visible&&textConflict.SelectedItem.ToString()==I18n.T("Créer une copie")&&textConflict.Items.Count==3,
                    "choix initial et trois actions proposées pour les textes");
                textConflict.SelectedItem=I18n.T("Remplacer");
                Check(StyleConflictPreference.Text.Load()==MarkerAction.Replace&&StyleConflictPreference.Markers.Load()==MarkerAction.Copy,
                    "remplacement des textes sans effet sur les repères");
                textConflict.SelectedItem=I18n.T("Conserver");
                conflict.SelectedItem=I18n.T("Conserver");
                Check(StyleConflictPreference.Markers.Load()==MarkerAction.Keep,"préférence Conserver enregistrée immédiatement");
                conflict.SelectedItem=I18n.T("Remplacer");
                Check(StyleConflictPreference.Markers.Load()==MarkerAction.Replace,"préférence Remplacer enregistrée immédiatement");
                Field<FluentButton>(ui,"openLicense").PerformClick();
                await Task.Delay(250);
                var license=Field<TextBox>(ui,"licenseText");
                Check(license.Visible&&license.ReadOnly&&license.Text.Contains("Version 3, 29 June 2007")&&
                    license.Text.Contains("END OF TERMS AND CONDITIONS")&&license.Text.Contains("why-not-lgpl.html")&&
                    license.TextLength>35000,"licence GNU GPL v3 complète et intégrée");
                using(var image=await new Source(Target.Demo(ui.Handle),false).Take(true,null,false))
                    image.Image.Save("licence.png",ImageFormat.Png);
                Field<FluentButton>(ui,"backFromLicense").PerformClick();
                Check(!license.Visible&&Field<FluentButton>(ui,"openLicense").Visible,"retour aux paramètres depuis la licence");
                Check(conflict.SelectedItem.ToString()==I18n.T("Remplacer"),"préférence conservée au retour sur la page");
                foreach(var choice in new[]{AppTheme.Light,AppTheme.Dark,AppTheme.Windows}){
                    var tile=tiles[(int)choice];
                    tile.PerformClick();
                    await Task.Delay(180);
                    bool dark=choice==AppTheme.Dark||choice==AppTheme.Windows&&initial;
                    Check(tile.Checked&&tiles.Count(t=>t.Checked)==1&&Fluent.Dark==dark&&ui.BackColor==Fluent.Canvas&&
                        ThemePreference.Load()==choice,"sélection immédiate et préférence sur disque pour "+choice);
                    using(var manager=new RuleManager(new ProfileStore(Path.GetFullPath("demo-theme-profils")))){
                        manager.Show(parent);
                        await Task.Delay(100);
                        Check(manager.ForeColor==Fluent.Ink&&manager.BackColor!=Fluent.Ink&&Field<ComboBox>(manager,"profiles").BackColor==Fluent.Input,
                            "gestionnaire OCR dans le thème "+choice);
                        manager.Close();
                    }
                }
                string previous=Environment.GetEnvironmentVariable("CLICKBADGE_TEST_THEME");
                try{
                    Environment.SetEnvironmentVariable("CLICKBADGE_TEST_THEME",initial?"light":"dark");
                    var sync=typeof(Dashboard).GetMethod("RefreshSystemTheme",BindingFlags.NonPublic|BindingFlags.Instance);
                    sync.Invoke(ui,null);
                    Check(Fluent.Dark!=initial&&ui.BackColor==Fluent.Canvas,"suivi d’un changement du thème Windows simulé");
                    tiles[initial?2:1].PerformClick();
                    sync.Invoke(ui,null);
                    Check(Fluent.Dark==initial,"le choix explicite prime sur la préférence système simulée");
                }finally{
                    Environment.SetEnvironmentVariable("CLICKBADGE_TEST_THEME",previous);
                    tiles[0].PerformClick();
                }
                home.PerformClick();
                Check(home.Current&&!themeSettings.Current&&Field<Button>(ui,"go").Enabled&&
                    Object.ReferenceEquals(shotBefore,Field<PictureBox>(ui,"preview").Image),
                    "aperçu conservé après le changement de thème");
                ui.ClientSize=new Size((int)(680*scale),ui.ClientSize.Height);
                await Task.Delay(200);
                Check(!brand.Visible&&Field<FluentButton>(ui,"home").Compact&&Field<Button>(ui,"links").Visible,
                    "accès aux associations conservé en mode compact");
                themeSettings.PerformClick();
                Check(themeSettings.Compact&&tiles.All(t=>t.Visible)&&!ui.HorizontalScroll.Visible,"paramètres en navigation réduite");
                Check(conflict.SelectedItem.ToString()==I18n.T("Remplacer")&&conflict.BackColor==Fluent.Input,
                    "préférence et couleurs après les changements de thème");
                Check(textConflict.SelectedItem.ToString()==I18n.T("Conserver")&&textConflict.BackColor==Fluent.Input&&
                    StyleConflictPreference.Text.Load()==MarkerAction.Keep,"préférence de texte après changement de thème et des repères");
                textConflict.SelectedItem=I18n.T("Créer une copie");
                Check(StyleConflictPreference.Text.Load()==MarkerAction.Copy&&StyleConflictPreference.Markers.Load()==MarkerAction.Replace,
                    "retour à la copie pour les seuls textes");
                conflict.SelectedItem=I18n.T("Créer une copie");
                Check(StyleConflictPreference.Markers.Load()==MarkerAction.Copy,"retour au réglage de copie");
                ui.Size=ui.MinimumSize;await Task.Delay(150);
                var licenseButton=Field<Button>(ui,"openLicense");
                Check(ui.ClientRectangle.Contains(ui.RectangleToClient(conflict.RectangleToScreen(conflict.ClientRectangle)))&&
                    ui.ClientRectangle.Contains(ui.RectangleToClient(licenseButton.RectangleToScreen(licenseButton.ClientRectangle)))&&
                    !ui.VerticalScroll.Visible&&!ui.HorizontalScroll.Visible,"import et licence accessibles à la taille minimale");
                Check(ui.ClientRectangle.Contains(ui.RectangleToClient(textConflict.RectangleToScreen(textConflict.ClientRectangle)))&&
                    textConflict.Left>=conflict.Right&&textConflict.Top==conflict.Top&&textConflict.Width>0,"deux sélecteurs accessibles à la taille minimale");
                using(var compactSettings=await new Source(Target.Demo(ui.Handle),false).Take(true,null,false))
                    compactSettings.Image.Save("options-mini.png",ImageFormat.Png);
                home.PerformClick();
                ui.Size=ui.MinimumSize;
                await Task.Delay(250);
                var page=Field<TableLayoutPanel>(ui,"capturePage");
                var recording=Field<TableLayoutPanel>(ui,"recording");
                var go=Field<Button>(ui,"go");
                Check(ui.ClientSize.Width>=609*scale&&ui.ClientSize.Height>=483*scale&&preview.Height>65*scale&&
                    !ui.VerticalScroll.Visible&&!ui.HorizontalScroll.Visible&&
                    ui.ClientRectangle.Contains(ui.RectangleToClient(go.RectangleToScreen(go.ClientRectangle))),
                    "taille minimale, aperçu et commandes intégralement accessibles");
                using(var image=await new Source(Target.Demo(ui.Handle),false).Take(true,null,false))
                    image.Image.Save("minimum.png",ImageFormat.Png);
                foreach(int w in new[]{777,778,959,960,1169,1170,1169,777}){
                    ui.ClientSize=new Size((int)Math.Ceiling(w*scale),(int)(514*scale));
                    await Task.Delay(50);
                    var current=ui.ClientSize.Width/scale;
                    Check(home.Compact==(current<778)&&page.GetColumn(recording)==(current>=1170?1:0)&&
                        !recording.Bounds.IntersectsWith(preview.Bounds)&&!go.Parent.Bounds.IntersectsWith(preview.Bounds)
                        &&!ui.HorizontalScroll.Visible&&!ui.VerticalScroll.Visible&&preview.Height>65*scale,
                        "réorganisation à la largeur "+w);
                }
                ui.WindowState=FormWindowState.Maximized;
                await Task.Delay(650);
                bool wide=ui.ClientSize.Width/scale>=1170;
                Check(page.GetColumn(recording)==(wide?1:0)&&preview.Width>before.Width&&preview.Height>before.Height&&
                    !ui.VerticalScroll.Visible&&!ui.HorizontalScroll.Visible,"maximisation et agrandissement de l’aperçu");
                using(var image=await new Source(Target.Demo(ui.Handle),false).Take(true,null,false))
                    image.Image.Save("grand.png",ImageFormat.Png);
                themeSettings.PerformClick();
                await Task.Delay(250);
                Check(tiles.All(t=>t.Visible&&t.Width>0)&&!ui.HorizontalScroll.Visible,"paramètres maximisés");
                home.PerformClick();
                ui.WindowState=FormWindowState.Normal;
                ui.Bounds=normal;
                await Task.Delay(350);
                Check(page.GetColumn(recording)==0&&before==preview.Size&&Object.ReferenceEquals(shotBefore,preview.Image)
                    &&go.Enabled&&brand.Visible,"restauration sans perte de l’aperçu ni des commandes");
                var follow=Field<CheckBox>(ui,"follow");
                follow.Checked=true;
                Field<CheckBox>(ui,"automatic").Checked=false;
                Check(!follow.Checked&&!follow.Enabled,"le suivi dépend de la capture des clics");
                await ShortcutVisual(ui);
                var modes=Field<ComboBox>(ui,"mode");
                var list=Field<ComboBox>(ui,"windows");
                modes.SelectedIndex=2;
                Check(!list.Visible&&Field<Button>(ui,"check").Enabled&&!go.Enabled&&Field<Label[]>(ui,"shortcutLabels")[0].AccessibleDescription.Contains((UiSample.In("zone de l’écran","screen area","zona de pantalla","Bildschirmbereich","área do ecrã"))),"mode zone sans fenêtre et sans démarrage avant aperçu");
                modes.SelectedIndex=1;
                var hosted=Target.Demo(demo.Handle);
                hosted.ProcessKey=SourceLink.App("ApplicationFrameHost");list.Items.Add(hosted);list.SelectedItem=hosted;
                Check(list.Visible&&modes.SelectedIndex==0,"fenêtre entière pour les Paramètres Windows");
                modes.SelectedIndex=2;
                Check(modes.SelectedIndex==2,"mode zone disponible depuis une application hébergée");
                modes.SelectedIndex=0;
                list.SelectedIndex=0;
                foreach(var name in new[]{"explorer","notepad++","WindowsTerminal"}){
                    var target=Target.Demo(demo.Handle);
                    target.ProcessKey=SourceLink.App(name);
                    modes.SelectedIndex=1;
                    list.Items.Add(target);list.SelectedItem=target;
                    string tabHint=name=="explorer"?UiSample.In("liste des fichiers","file list","lista de archivos","Dateiliste","lista de ficheiros"):UiSample.In("onglets","tab bar","barra de pestañas","Tableiste","barra de separadores");
                    Check(modes.Enabled&&modes.SelectedIndex==1&&Field<Label>(ui,"note").Text.Contains(tabHint),
                        "mode onglet pour "+name);
                    if(name=="explorer"){
                        await ui.Inspect();
                        Check(!go.Enabled&&preview.Image==null&&modes.SelectedIndex==1,
                            "aucun repli sur la fenêtre si la liste des fichiers est introuvable");
                        modes.SelectedIndex=0;
                        Check(modes.Enabled&&Field<Label>(ui,"note").Text.Contains((UiSample.In("Explorateur","File Explorer","Explorador de archivos","Datei-Explorer","Explorador de Ficheiros"))),
                            "fenêtre entière de l’Explorateur sur choix explicite");
                    }
                    list.SelectedIndex=0;
                    Check(modes.Enabled,"retour au sélecteur de mode après "+name);
                }
                ui.Close();
            }
            demo.Close();
        }
    }
    public static async Task RuleVisual(Form parent){
        var store=new ProfileStore(Path.GetFullPath("demo-editeur-"+Guid.NewGuid().ToString("N")));
        var draft=new RuleBook(store,"Documentation équipe",true);
        draft.Set(null,"durand.dupont@example.org","contact.01@example.org",false);
        draft.Set(null,"192.0.2.81","192.0.2.1",false);
        draft.Set(null,"12345-jdoe","90001-asmith",false);
        draft.Set(null,"AB72-CD34-EF56","",false);
        draft.Set(null,"Ancien exemple","Exemple 01",true);
        draft.Save();
        using(var manager=new RuleManager(store)){
            manager.Show();await Task.Delay(150);manager.Hide();manager.Show();await Task.Delay(270);
            var grid=Field<DataGridView>(manager,"grid");
            Check(grid.Rows.Count==5&&grid.Rows[4].Cells[1].Value.ToString()=="••••••","gestionnaire hors session et recherches masquées");
            var exact=Field<CheckBox>(manager,"exact");var filter=Field<TextBox>(manager,"filter");
            exact.Checked=true;filter.Text="DURAND.DUPONT@example.org";
            Check(grid.Rows.Count==1&&filter.UseSystemPasswordChar,"recherche exacte masquée");
            await RuleAction(manager,false,null,"assistance@example.org",null);
            Check(new[]{"rename","duplicate","deleteProfile"}.All(k=>!Field<Button>(manager,k).Enabled),
                "commandes de profil bloquées pendant les modifications");
            exact.Checked=false;filter.Text="Exemple 01";
            var remove=Field<Button>(manager,"remove");remove.PerformClick();
            Check(grid.Rows.Count==0&&store.Load(draft.Draft.Name).Count==5,"suppression provisoire via la grille");
            Field<Button>(manager,"undo").PerformClick();
            Check(grid.Rows.Count==5,"annulation dans le gestionnaire");
            grid.CurrentCell=grid.Rows[4].Cells[0];remove.PerformClick();
            await RuleAction(manager,true,"Durand DUPONT","Contact 01","regle-ajout.png");
            Check(grid.Rows.Cast<DataGridViewRow>().Count(r=>Convert.ToString(r.Cells[4].Value)==I18n.T("Oui"))==1,"indicateur de casse dans la grille");
            Field<CheckBox>(manager,"reveal").Checked=true;
            await Task.Delay(340);
            using(var image=await new Source(Target.Demo(manager.Handle),false).Take(true,null,false))
                image.Image.Save("regles-ocr.png",ImageFormat.Png);
            Field<Button>(manager,"save").PerformClick();
            var saved=store.Load(draft.Draft.Name);
            Check(saved.Terms.Single()=="Durand DUPONT"&&saved.Aliases.Contains("assistance@example.org")&&saved.Count==5,
                "enregistrement groupé depuis le gestionnaire sans session");
            var inspect=new RuleBook(store,saved.Name,false);
            using(var edit=new RuleManager.RuleDialog(inspect,inspect.Draft.Rules.Single(r=>r.MatchCase))){
                edit.Show(manager);await Task.Delay(180);
                var option=Field<CheckBox>(edit,"matchCase");
                Check(option.Enabled&&option.Checked&&Field<TextBox>(edit,"source").Text=="","modification de la casse sans afficher la source");
                option.Checked=false;
                Field<Button>(edit,"apply").PerformClick();
                Check(edit.Result!=null&&!edit.Result.MatchCase&&edit.Result.Term=="Durand DUPONT","désactivation de la casse en conservant la source");
                edit.Close();
            }
            ProfileAction(manager,"create","Nouvelle équipe");
            Check(grid.Rows.Count==0&&store.Names().Length==1,"profil vierge sans écriture sur disque");
            await RuleAction(manager,true,"agent@example.org","contact@example.org",null);
            Field<Button>(manager,"save").PerformClick();
            Check(store.Names().Length==2&&store.Load("Nouvelle équipe").Count==1,"création hors session par l’interface");
            Field<ComboBox>(manager,"profiles").SelectedIndex=0;
            Check(grid.Rows.Count==5&&!Field<CheckBox>(manager,"reveal").Checked,"retour au profil initial avec termes masqués");
            var selection=Field<ComboBox>(manager,"profiles");
            await Task.Delay(350);
            using(var image=await new Source(Target.Demo(manager.Handle),false).Take(true,null,false))
                image.Image.Save("gestion-profils.png",ImageFormat.Png);
            var setDefault=Field<Button>(manager,"setDefault");
            var clearDefault=Field<Button>(manager,"clearDefault");
            Check(!clearDefault.Enabled&&setDefault.Enabled,"choix initial sans profil par défaut");
            setDefault.PerformClick();
            Check(!setDefault.Enabled&&clearDefault.Enabled&&store.LoadDefault().Name==saved.Name,"choix depuis le gestionnaire");
            selection.SelectedItem="Nouvelle équipe";
            Check(setDefault.Enabled&&Field<Label>(manager,"defaultLabel").Text.Contains(saved.Name),"sélection ponctuelle distincte du choix mémorisé");
            setDefault.PerformClick();
            Check(store.LoadDefault().Name=="Nouvelle équipe","changement du profil par défaut");
            clearDefault.PerformClick();
            Check(store.LoadDefault()==null&&store.Names().Length==2,"retrait sans suppression depuis le gestionnaire");
            selection.SelectedItem=saved.Name;
            filter.Text="IPv4";
            ProfileAction(manager,"duplicate","Documentation formation",false,"duplication-profil.png");
            Check(selection.Text=="Documentation formation"&&store.Names().Length==3&&grid.Rows.Count==5,
                "sélection de la copie de toutes les règles malgré le filtre");
            ProfileAction(manager,"rename","Atelier formation",false,"renommage-profil.png");
            Check(selection.Text=="Atelier formation"&&!store.Names().Contains("Documentation formation")&&grid.Rows.Count==5,
                "sélection du profil renommé");
            ProfileAction(manager,"deleteProfile",null,true);
            Check(store.Names().Length==3&&selection.Text=="Atelier formation","annulation de la suppression");
            ProfileAction(manager,"deleteProfile",null);
            Check(selection.SelectedIndex==-1&&grid.Rows.Count==0&&store.Names().Length==2&&store.Load(saved.Name).Count==5&&
                !Field<Button>(manager,"deleteProfile").Enabled,"suppression du seul profil confirmé et remise à zéro de la sélection");
            selection.SelectedIndex=0;
            Check(grid.Rows.Count==5,"réouverture du profil initial après suppression de la copie");
            manager.Close();
            await LinkVisual(parent,store,saved);
            await MixedVisual(parent);
        }
    }
    public static async Task Visual(Form parent){
        string folder=Path.GetFullPath("demo-profils-ui-"+Guid.NewGuid().ToString("N"));
        using(var window=new SortWindow(new ProfileStore(folder)))
        using(var timer=new System.Windows.Forms.Timer{Interval=180}){
            Check(window.LoadSession(Sample(),parent),"session OCR de démonstration");
            window.Show();await Task.Delay(150);window.Hide();window.Show();await Task.Delay(250);
            Exception error=null;
            int ticks=0;
            timer.Tick+=async(s,e)=>{
                var dialog=Application.OpenForms.OfType<OcrWindow>().FirstOrDefault();
                if(dialog==null)return;
                if(Field<bool>(dialog,"scanning")&&++ticks<95)return;
                timer.Stop();
                try{
                    var grid=Field<DataGridView>(dialog,"grid");
                    Check(grid.Rows.Count==4&&grid.Rows[0].Cells[2].Value.ToString()=="••••••","données cachées par défaut");
                    var option=Field<CheckBox>(dialog,"matchCase");
                    var input=Field<TextBox>(dialog,"terms");
                    var search=Field<Button>(dialog,"search");
                    Check(!option.Checked&&option.Enabled,"recherche complémentaire sans distinction de casse par défaut");
                    input.Text="Durand Dupont";search.PerformClick();
                    Check(grid.Rows.Count==5,"casse ignorée dans la recherche complémentaire");
                    option.Checked=true;
                    Check(!Field<Button>(dialog,"accept").Enabled&&!Field<Button>(dialog,"create").Enabled,"nouvelle recherche exigée après changement de casse");
                    search.PerformClick();
                    Check(grid.Rows.Count==4,"recherche stricte sans effet sur les catégories automatiques");
                    var whole=Field<CheckBox>(dialog,"wholeWord");
                    Check(!whole.Checked,"recherche partielle par défaut");whole.Checked=true;
                    Check(!Field<Button>(dialog,"accept").Enabled,"relancer après changement du mode mot entier");
                    input.Text="Durand DUPONT";search.PerformClick();
                    Field<CheckBox>(dialog,"reveal").Checked=true;
                    Check(grid.Rows.Count==5,"ajout de la recherche libre");
                    grid.Rows[4].Cells[3].Value="Contact 01";
                    await Task.Delay(320);
                    using(var image=await new Source(Target.Demo(dialog.Handle),false).Take(true,null,false))
                        image.Image.Save("ocr.png",ImageFormat.Png);
                    option.Checked=false;whole.Checked=false;search.PerformClick();
                    grid.Rows[4].Cells[3].Value="Contact 01";
                    grid.Rows[3].Cells[3].Value="";
                    using(var enterName=new System.Windows.Forms.Timer{Interval=230}){
                        enterName.Tick+=async(a,b)=>{
                            var prompt=Application.OpenForms.Cast<Form>().FirstOrDefault(f=>f.Text.EndsWith((UiSample.In("Nouveau profil OCR","New OCR profile","Nuevo perfil OCR","Neues OCR-Profil","Novo perfil OCR"))));
                            if(prompt==null)return;
                            enterName.Stop();
                            try{
                                var box=prompt.Controls[0].Controls.OfType<TextBox>().Single();
                                box.Text="Présentation interne";
                                await Task.Delay(260);
                                using(var image=await new Source(Target.Demo(prompt.Handle),false).Take(true,null,false))
                                    image.Image.Save("profil-creation.png",ImageFormat.Png);
                                prompt.AcceptButton.PerformClick();
                            }catch(Exception ex){error=ex;prompt.Close();}
                        };
                        enterName.Start();Field<Button>(dialog,"create").PerformClick();
                        if(error!=null)throw error;
                    }
                    Check(Field<OcrProfile>(dialog,"active").Count==5,"enregistrement du profil via la fenêtre");
                    Field<Button>(dialog,"accept").PerformClick();
                }catch(Exception ex){error=ex;dialog.Close();}
            };
            timer.Start();
            await (Task)typeof(SortWindow).GetMethod("Detect",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(window,null);
            if(error!=null)throw error;
            var plans=Field<MaskPlan[]>(window,"masks");
            Check(plans.All(p=>p!=null&&p.TextCount==4&&p.Count==5&&p.MapZones(new Size(920,475)).Any(z=>z.Value=="Contact 01")),"valeur modifiée sur toute la session");
            var list=Field<DataGridView>(window,"grid");
            Field<Label>(window,"location").Text=@"C:\Captures\Session_Demonstration";
            list.CurrentCell=list.Rows[1].Cells[0];await Task.Delay(700);
            using(var image=await new Source(Target.Demo(window.Handle),false).Take(true,null,false))
                image.Image.Save("apercu-ocr.png",ImageFormat.Png);
            Array.Clear(plans,0,plans.Length);
            window.Close();
        }
        var recipient=new ProfileStore(Path.Combine(folder,"compte-test"));
        await TransferDemo(parent,new ProfileStore(folder),recipient,Path.Combine(folder,"lambda-it-mu_Profil-OCR_ClickBadge_v1.0.cgocrx"));
        using(var second=new OcrWindow(new CaptureSession(Sample()),new MaskPlan[3],recipient)){
            second.Show(parent);
            for(int i=0;i<200&&Field<bool>(second,"scanning");i++)await Task.Delay(100);
            var selector=Field<ComboBox>(second,"selector");
            var grid=Field<DataGridView>(second,"grid");
            Check(selector.SelectedIndex==0&&grid.Rows.Count==4,"aucun profil imposé à une nouvelle session");
            selector.SelectedIndex=1;
            Check(grid.Rows.Count==5&&grid.Rows.Cast<DataGridViewRow>().All(row=>row.Cells[6].Value.ToString()==I18n.T("Reprise"))&&
                grid.Rows[4].Cells[3].Value.ToString()=="Contact 01"&&grid.Rows[3].Cells[3].Value.ToString()=="",
                "reprise du nom et du masque noir dans une autre session OCR réelle");
            Check(Field<TextBox>(second,"terms").Text==""&&grid.Rows[4].Cells[2].Value.ToString()=="••••••","recherche chargée sans exposition du nom");
            await Task.Delay(450);
            using(var image=await new Source(Target.Demo(second.Handle),false).Take(true,null,false))
                image.Image.Save("profil-ocr.png",ImageFormat.Png);
            selector.SelectedIndex=0;
            Check(grid.Rows.Count==4,"désactivation du profil dans la fenêtre");
            second.Close();
        }
        using(var manager=new RuleManager(recipient)){
            manager.Show(parent);await Task.Delay(260);
            Field<Button>(manager,"setDefault").PerformClick();
            await Task.Delay(420);
            using(var image=await new Source(Target.Demo(manager.Handle),false).Take(true,null,false))
                image.Image.Save("profil-defaut.png",ImageFormat.Png);
            manager.Close();
        }
        for(int run=0;run<2;run++){
            var reopened=new ProfileStore(Path.Combine(folder,"compte-test"));
            using(var auto=new OcrWindow(new CaptureSession(Sample()),new MaskPlan[3],reopened)){
                auto.Show(parent);
                for(int i=0;i<200&&Field<bool>(auto,"scanning");i++)await Task.Delay(100);
                var selector=Field<ComboBox>(auto,"selector");
                var grid=Field<DataGridView>(auto,"grid");
                Check(selector.Text=="Présentation interne"&&Field<OcrProfile>(auto,"active").Name==selector.Text&&
                    Field<Label>(auto,"profileStatus").Text.Contains(I18n.T("Profil par défaut"))&&grid.Rows.Count==5&&
                    grid.Rows.Cast<DataGridViewRow>().All(row=>row.Cells[6].Value.ToString()==I18n.T("Reprise"))&&
                    grid.Rows[4].Cells[3].Value.ToString()=="Contact 01"&&grid.Rows[3].Cells[3].Value.ToString()=="",
                    "sélection et application automatiques sur une nouvelle session "+run);
                if(run==0){
                    await Task.Delay(400);
                    using(var image=await new Source(Target.Demo(auto.Handle),false).Take(true,null,false))
                        image.Image.Save("ocr-defaut.png",ImageFormat.Png);
                }
                selector.SelectedIndex=0;
                Check(grid.Rows.Count==4&&reopened.LoadDefault().Name=="Présentation interne","dérogation limitée à cette analyse");
                auto.Close();
            }
        }
        File.WriteAllBytes(Path.Combine(folder,"compte-test","default.dat"),new byte[]{1,2,3});
        using(var missing=new OcrWindow(new CaptureSession(Sample()),new MaskPlan[3],recipient)){
            missing.Show(parent);
            for(int i=0;i<200&&Field<bool>(missing,"scanning");i++)await Task.Delay(100);
            Check(Field<ComboBox>(missing,"selector").SelectedIndex==0&&Field<DataGridView>(missing,"grid").Rows.Count==4&&
                Field<Label>(missing,"profileStatus").Text.Contains((UiSample.In("indisponible","unavailable","disponible","nicht verfügbar","indisponível"))),"repli explicite sans profil si le choix est illisible");
            missing.Close();
        }
        recipient.SetDefault(null);
        await MergeDemo(parent,recipient,Path.Combine(folder,"lambda-it-mu_Profil-OCR_ClickBadge_v1.0.cgocrx"));
    }
    static OcrReport MergeSource(){
        var source=new OcrReport(1);
        source.SetPage(0,new Size(920,475),new System.Collections.Generic.List<ReadLine>{
            Line("durand.dupont@example.org"),Line("192.0.2.81"),Line("12345-jdoe"),Line("AB72-CD34-EF56"),Line("10.2.3.4")});
        source.Find("");
        source.Groups[0].Substitute="support@example.org";
        source.Groups[3].Substitute="DEMO-0042-TEST";
        return source;
    }
    static async Task MergeDemo(Form parent,ProfileStore store,string path){
        var start=store.Save("Documentation",null,MergeSource().Groups);
        var password="Démo interne "+Guid.NewGuid().ToString("N").Substring(0,12);
        var incoming=store.Load("Présentation interne");
        path=Path.Combine(Path.GetDirectoryName(path),"lambda-it-mu_Profil-OCR_Demonstration_v1.0.cgocrx");
        ProfileExchange.Export(incoming,path,password);
        for(int pass=0;pass<2;pass++){
            bool cancel=pass==0;
            using(var share=new ShareWindow(store,start.Name))
            using(var timer=new System.Windows.Forms.Timer{Interval=230}){
                share.Show(parent);await Task.Delay(290);
                Field<RadioButton>(share,"merge").PerformClick();
                if(cancel){
                    var list=Field<ComboBox>(share,"other");
                    list.SelectedIndex=list.Items.IndexOf(start.Name);
                    Check(!Field<Button>(share,"run").Enabled,"fusion d’un profil avec lui-même refusée");
                    list.SelectedIndex=list.Items.IndexOf(incoming.Name);
                }else{
                    var pathBox=Field<TextBox>(share,"file");pathBox.Text=path;
                    pathBox.SelectionStart=pathBox.TextLength;pathBox.ScrollToCaret();
                    Field<TextBox>(share,"password").Text=password;
                    Field<TextBox>(share,"file").Text=@"C:\Profils\Demonstration.cgocrx";
                    await Task.Delay(260);
                    using(var image=await new Source(Target.Demo(share.Handle),false).Take(true,null,false))
                        image.Image.Save("fusion-source.png",ImageFormat.Png);
                    Field<TextBox>(share,"file").Text=path;
                }
                Exception error=null;
                bool visited=false;
                timer.Tick+=async(s,e)=>{
                    var dialog=Application.OpenForms.OfType<MergeWindow>().FirstOrDefault();
                    if(dialog==null)return;
                    visited=true;timer.Stop();
                    try{
                        var plan=Field<MergePlan>(dialog,"plan");
                        var table=Field<DataGridView>(dialog,"grid");
                        var save=Field<Button>(dialog,"save");
                        Check(!save.Enabled&&plan.Conflicts==2&&plan.Duplicates==2&&plan.Added==1,"deux conflits en attente et deux doublons");
                        if(cancel){dialog.Close();return;}
                        var filter=Field<CheckBox>(dialog,"conflicts");
                        filter.Checked=true;
                        Check(table.Rows.Count==2,"filtre des conflits");
                        filter.Checked=false;
                        Field<TextBox>(dialog,"custom").Text="adresse@example.org";
                        Field<Button>(dialog,"set").PerformClick();
                        Check(((MergeItem)table.Rows[0].Tag).Choice=="adresse@example.org","texte personnalisé");
                        Field<TextBox>(dialog,"name").Text="Documentation équipe";
                        Field<Button>(dialog,"local").PerformClick();
                        table.CurrentCell=table.Rows[1].Cells[0];
                        Check(!save.Enabled&&plan.Pending==1,"aucune validation partielle");
                        await Task.Delay(300);
                        using(var image=await new Source(Target.Demo(dialog.Handle),false).Take(true,null,false))
                            image.Image.Save("fusion-ocr.png",ImageFormat.Png);
                        Field<Button>(dialog,"received").PerformClick();
                        Check(save.Enabled&&plan.Pending==0,"choix local et importé");
                        var name=Field<TextBox>(dialog,"name");
                        name.Text=start.Name;Check(!save.Enabled,"aucun écrasement du profil source");
                        name.Text="Documentation équipe";
                        save.PerformClick();
                    }catch(Exception ex){error=ex;dialog.Close();}
                };
                timer.Start();
                await share.Transfer();
                if(error!=null)throw error;
                Check(visited,"ouverture de la comparaison");
                if(cancel)Check(store.Names().Length==2&&share.Visible,"annulation sans écriture");
            }
        }
        var output=store.Load("Documentation équipe");
        Check(output.Count==6&&output.Aliases.Contains("support@example.org")&&output.Aliases.Contains("")&&output.Terms.Single()=="Durand DUPONT",
            "fusion complète depuis le fichier protégé");
        Check(store.Load(start.Name).Revision==start.Revision&&store.Load(incoming.Name).Revision==incoming.Revision,"les deux sources sont intactes");
        var oldLeft=Legacy(start);var oldRight=Legacy(incoming);
        var oldPlan=new MergePlan(oldLeft,oldRight,true);
        store.SaveMerge("Héritage",oldPlan);
        using(var dialog=new OcrWindow(new CaptureSession(Sample()),new MaskPlan[3],store)){
            dialog.Show(parent);
            for(int i=0;i<200&&Field<bool>(dialog,"scanning");i++)await Task.Delay(100);
            var selector=Field<ComboBox>(dialog,"selector");
            selector.SelectedIndex=selector.Items.IndexOf("Héritage");
            var grid=Field<DataGridView>(dialog,"grid");
            var later=grid.Rows.Cast<DataGridViewRow>().Where(r=>r.Cells[6] is DataGridViewButtonCell).ToArray();
            Check(later.Length==2&&later.All(r=>r.Cells[3].ReadOnly),"conflits différés dans le tableau OCR");
            Field<Button>(dialog,"accept").PerformClick();
            Check(dialog.Result==null,"validation OCR bloquée tant que le conflit reste ouvert");
            foreach(var row in later)dialog.SelectLater(row,((OcrGroup)row.Tag).Choices[0]);
            Field<Button>(dialog,"accept").PerformClick();
            Check(dialog.Result!=null&&dialog.Result.All(p=>p.Count==5),"choix différés pris en compte sur les captures");
            dialog.Close();
        }
    }
    static async Task TransferDemo(Form parent,ProfileStore origin,ProfileStore recipient,string path){
        string password="Exemple "+Guid.NewGuid().ToString("N").Substring(0,14);
        using(var export=new ShareWindow(origin)){
            export.Show(parent);await Task.Delay(320);
            var sender=Field<RadioButton>(export,"send");
            var receiver=Field<RadioButton>(export,"receive");
            Check(sender.Visible&&receiver.Visible&&receiver.Width>100&&sender.Height>20&&
                HitTest(export,receiver),"sélecteur de mode visible");
            receiver.PerformClick();
            Check(receiver.Checked&&Field<TextBox>(export,"localName").Visible,"bascule de l’export vers l’import");
            sender.PerformClick();
            Check(sender.Checked&&Field<TextBox>(export,"confirmation").Visible,"retour à l’export");
            Field<TextBox>(export,"file").Text=path;
            Field<TextBox>(export,"password").Text=password;
            var button=Field<Button>(export,"run");
            Check(!button.Enabled,"confirmation du mot de passe obligatoire");
            Field<TextBox>(export,"confirmation").Text=password;
            Check(button.Enabled,"export disponible");
            var pathBox=Field<TextBox>(export,"file");
            pathBox.SelectionStart=pathBox.TextLength;pathBox.ScrollToCaret();
            Field<TextBox>(export,"file").Text=@"C:\Profils\Demonstration.cgocrx";
            await Task.Delay(240);
            using(var image=await new Source(Target.Demo(export.Handle),false).Take(true,null,false))
                image.Image.Save("partage-export.png",ImageFormat.Png);
            Field<TextBox>(export,"file").Text=path;
            await export.Transfer();
            Check(File.Exists(path),"fichier de partage créé depuis la fenêtre");
        }
        using(var import=new ShareWindow(recipient)){
            import.Show(parent);await Task.Delay(320);
            Check(Field<RadioButton>(import,"receive").Checked,"mode import sans profil existant");
            Field<TextBox>(import,"localName").Text="Présentation interne";
            Field<TextBox>(import,"file").Text=path;
            Field<TextBox>(import,"password").Text=password+"erreur";
            await import.Transfer();
            Check(import.Visible&&Field<TextBox>(import,"password").Text.Length==0&&recipient.Names().Length==0,
                "mot de passe invalide sans écriture et nouvelle saisie possible");
            Field<TextBox>(import,"password").Text=password;
            Field<TextBox>(import,"file").Text=@"C:\Profils\Demonstration.cgocrx";
            await Task.Delay(260);
            using(var image=await new Source(Target.Demo(import.Handle),false).Take(true,null,false))
                image.Image.Save("partage-import.png",ImageFormat.Png);
            Field<TextBox>(import,"file").Text=path;
            await import.Transfer();
            Check(import.ImportedName=="Présentation interne"&&recipient.Names().Length==1,"import depuis la fenêtre");
        }
    }
    static void Rejected(Action operation,string label){
        bool refused=false;
        try{operation();}catch(Exception){refused=true;}
        Check(refused,label);
    }
    static void TestExchange(string root,OcrProfile source,OcrReport report){
        string password="Démonstration "+Guid.NewGuid().ToString("N")+" !";
        string path=Path.Combine(root,"partage.cgocrx"),other=Path.Combine(root,"copie.cgocrx");
        var recipient=new ProfileStore(Path.Combine(root,"destinataire"));
        Rejected(()=>ProfileExchange.Export(source,path,""),"mot de passe vide refusé");
        Rejected(()=>ProfileExchange.Export(source,path,"trop court"),"mot de passe trop court refusé");
        ProfileExchange.Export(source,path,password);
        ProfileExchange.Export(source,other,password);
        byte[] file=File.ReadAllBytes(path);
        Check(!file.SequenceEqual(File.ReadAllBytes(other)),"deux exports distincts pour le même profil");
        string raw=System.Text.Encoding.UTF8.GetString(file);
        Check(!new[]{source.Name,"Durand","Contact 01","example.org",password}.Any(v=>raw.Contains(v)),"aucun nom, terme ou mot de passe en clair");
        Rejected(()=>ProfileExchange.Export(source,path,password),"export existant conservé");
        Rejected(()=>recipient.Import(path,password+"X","Mauvais"),"mot de passe incorrect refusé");
        foreach(int position in new[]{0,12,30,40,file.Length-1}){
            var changed=(byte[])file.Clone();changed[position]^=1;File.WriteAllBytes(other,changed);
            Rejected(()=>recipient.Import(other,password,"Altéré"),"import altéré refusé "+position);
        }
        File.WriteAllBytes(other,file.Take(31).ToArray());
        Rejected(()=>recipient.Import(other,password,"Tronqué"),"fichier incomplet refusé");
        Check(recipient.Names().Length==0&&file.SequenceEqual(File.ReadAllBytes(path)),"échecs sans profil ni modification de l’export");
        var imported=recipient.Import(path,password,"Équipe");
        var local=recipient.Load("Équipe");
        Check(imported.Count==source.Count&&local.Revision==imported.Revision&&local.Revision!=source.Revision,
            "copie indépendante relue depuis le stockage local du destinataire");
        Check(local.Terms.Single()=="Durand DUPONT"&&local.Aliases.Contains("Contact 01")&&local.Aliases.Contains(""),
            "recherches libres et masques noirs conservés");
        Check(report.Groups.All(g=>{string x,y;return source.TryMatch(g,out x)==local.TryMatch(g,out y)&&x==y;}),
            "mêmes correspondances après transfert");
        Rejected(()=>recipient.Import(path,password,"Équipe"),"doublon local refusé");
        Check(recipient.Load("Équipe").Revision==local.Revision,"profil local intact");
    }
    static void TestProfiles(){
        string folder=Path.GetFullPath("demo-profils-"+Guid.NewGuid().ToString("N"));
        var store=new ProfileStore(folder);
        var first=new OcrReport(1);
        first.SetPage(0,new Size(900,300),new System.Collections.Generic.List<ReadLine>{
            Line("durand.dupont@example.org"),Line("10.2.3.4"),Line("Durand","DUPONT"),Line("AB12-CD34"),Line("autre@example.org")});
        first.Find("Durand DUPONT");
        first.Groups[1].Substitute="192.0.2.99";
        first.Groups[2].Substitute="Contact 01";
        first.Groups[3].Substitute="";
        first.Groups[4].Enabled=false;
        var saved=store.Save("Démo 01",null,first.Groups);
        Check(saved.Count==4&&store.Names().Single()=="Démo 01","sauvegarde des seules règles cochées");
        var path=Path.Combine(folder,"Démo 01.cgocr");
        var data=File.ReadAllBytes(path);
        string raw=System.Text.Encoding.UTF8.GetString(data);
        Check(!raw.Contains("Durand")&&!raw.Contains("Contact 01")&&!raw.Contains("AB12")&&!raw.Contains("example.org"),"fichier de profil protégé");
        var loaded=new ProfileStore(folder).Load("Démo 01");
        TestExchange(folder,loaded,first);
        Check(loaded.Terms.Single()=="Durand DUPONT"&&loaded.Revision==saved.Revision,"relecture du profil et de la recherche libre");
        var conflict=new OcrReport(1);
        conflict.SetPage(0,new Size(900,300),new System.Collections.Generic.List<ReadLine>{Line("10.2.3.4"),Line("192.0.2.99")});
        conflict.Find("",loaded,true);
        Check(conflict.Groups[0].Conflict&&conflict.Groups[0].Substitute==""&&!conflict.ReusesOriginal(),
            "masque noir en cas de conflit avec une nouvelle donnée sensible");
        var next=new OcrReport(1);
        next.SetPage(0,new Size(900,300),new System.Collections.Generic.List<ReadLine>{
            Line("nouveau@example.org"),Line("DURAND DUPONT"),Line("AB12","CD34"),Line("10.2.3.4")});
        next.Find("");
        next.Find("",loaded,true);
        Check(next.Groups.Count==4&&next.Groups[0].Substitute=="contact.02@example.org"&&
            next.Groups[1].Substitute=="Contact 01"&&next.Groups[2].Substitute==""&&next.Groups[3].Substitute=="192.0.2.99",
            "ordre différent, masque noir, profil et réservation des valeurs absentes");
        next.Groups[3].Substitute="192.0.2.118";
        next.Find("",loaded);
        Check(next.Groups[3].Substitute=="192.0.2.118","priorité à la correction locale");
        var updated=store.Save(loaded.Name,loaded,next.Groups);
        Check(updated.Count==5,"ajout de règles sans perdre les anciennes");
        first.Find("",store.Load(saved.Name),true);
        Check(first.Groups[0].Substitute=="contact.01@example.org"&&first.Groups[1].Substitute=="192.0.2.118"&&
            first.Groups.Last().Substitute=="contact.03@example.org","correspondances stables après mise à jour");
        bool stale=false;try{store.Save(saved.Name,saved,next.Groups);}catch(IOException){stale=true;}
        Check(stale&&store.Load(saved.Name).Revision==updated.Revision,"mise à jour concurrente refusée");
        bool duplicate=false;try{store.Save(saved.Name,null,next.Groups);}catch(IOException){duplicate=true;}
        Check(duplicate&&store.Load(saved.Name).Revision==updated.Revision,"protection contre un écrasement accidentel");
        first.Find("",null,true);
        Check(first.Groups.Count==4&&first.Groups[1].Substitute=="192.0.2.1","retour sans profil");
        bool invalid=false;try{store.Load("../hors");}catch(ArgumentException){invalid=true;}
        Check(invalid&&!ProfileStore.ValidName("NUL"),"nom du profil contrôlé");
        File.WriteAllBytes(Path.Combine(folder,"Illisible.cgocr"),new byte[]{0,1,2});
        bool corrupt=false;try{store.Load("Illisible");}catch(System.Security.Cryptography.CryptographicException){corrupt=true;}
        Check(corrupt,"profil illisible refusé");
        next.Groups[1].Enabled=false;
        var revised=store.Save(updated.Name,updated,next.Groups);
        Check(revised.Count==4&&!store.Load(updated.Name).Terms.Any(),"retrait explicite d’une recherche du profil");
        store.Delete(revised);
        Check(!File.Exists(path),"suppression du profil de démonstration");
    }
    static OcrProfile Legacy(OcrProfile profile){
        using(var stream=new MemoryStream())
        using(var writer=new BinaryWriter(stream,System.Text.Encoding.UTF8)){
            writer.Write(1);writer.Write(profile.Revision.ToByteArray());
            writer.Write(Convert.FromBase64String(profile.Rules.First().Scope));writer.Write(profile.Count);
            foreach(var r in profile.Rules){writer.Write(r.Id);writer.Write(r.Value);writer.Write(r.Term);}
            writer.Flush();return OcrProfile.Parse(profile.Name,stream.ToArray(),false);
        }
    }
    static void TestMerge(){
        string folder=Path.GetFullPath("demo-fusion-"+Guid.NewGuid().ToString("N"));
        var store=new ProfileStore(folder);
        var source=MergeSource();
        var left=store.Save("Projet",null,source.Groups);
        var rightReport=new OcrReport(1);
        rightReport.SetPage(0,new Size(920,475),new System.Collections.Generic.List<ReadLine>{
            Line("DURAND.DUPONT@example.org"),Line("192.0.2.81"),Line("12345-JDOE"),Line("AB72-CD34-EF56"),
            Line("Durand DUPONT"),Line("autre@example.org")});
        rightReport.Find("Durand DUPONT");
        rightReport.Groups[3].Substitute="";
        rightReport.Groups[5].Substitute=source.Groups[0].Substitute;
        var right=store.Save("Import",null,rightReport.Groups);
        var plan=new MergePlan(left,right,true);
        Check(plan.Pending==2&&plan.Added==2&&plan.Duplicates==2&&plan.Items.Count==7,"fusion de deux profils indépendants, ordre, casse et identifiants normalisés");
        Rejected(()=>store.SaveMerge("Incomplet",plan),"conflits non résolus bloquants");
        Check(store.Names().Length==2,"aucune sauvegarde prématurée");
        foreach(var item in plan.Items.Where(i=>i.Conflict))item.Choice=item.Incoming[0];
        var result=store.SaveMerge("Nouvelle version",plan);
        source.Find("",store.Load(result.Name),true);
        Check(source.Groups[0].Substitute=="contact.01@example.org"&&source.Groups[3].Substitute==""&&
            source.Groups[4].Substitute=="192.0.2.2","choix importés, masque noir et règle locale");
        Check(result.Terms.Single()=="Durand DUPONT"&&result.Count==7,"conservation des recherches libres et des règles distinctes");
        var identical=new MergePlan(result,result,false);
        Check(identical.Pending==0&&identical.Duplicates==7&&identical.Added==0,"réimport sans doublon");
        Rejected(()=>store.SaveMerge("Projet",identical),"nom existant refusé");
        string path=Path.Combine(folder,"fusion.cgocrx"),pwd=Guid.NewGuid().ToString("N");
        ProfileExchange.Export(result,path,pwd);
        var copy=store.Import(path,pwd,"Réimport");
        Check(new MergePlan(copy,result,true).Duplicates==7,"réexport et réimport des profils fusionnés");
        var oldLeft=Legacy(left);var oldRight=Legacy(right);
        var sameOrigin=new MergePlan(oldLeft,oldLeft,false);
        Check(sameOrigin.Duplicates==5&&sameOrigin.Pending==0,"détection des doublons de même origine en version 1.7");
        var identified=new MergePlan(oldLeft,oldRight,false,source.Groups);
        Check(identified.Pending==2&&identified.Duplicates==2,"anciens profils indépendants identifiés grâce à la session OCR");
        var legacyPlan=new MergePlan(oldLeft,oldRight,false);
        var legacy=legacyPlan.Build("Ancien");
        source.Find("",legacy,true);
        Check(legacyPlan.Legacy>0&&source.Groups.Count(g=>g.PendingChoice)==2,"conflits anciens différés jusqu’à la lecture OCR");
        Rejected(()=>source.Build(new MaskPlan[1]),"aucun conflit ancien accepté implicitement");
        foreach(var group in source.Groups.Where(g=>g.PendingChoice)){group.Substitute=group.Choices[0];group.PendingChoice=false;}
        var fixedProfile=OcrProfile.Collect("Ancien",legacy,source.Groups);
        Check(fixedProfile.Count==7&&fixedProfile.Terms.Single()=="Durand DUPONT","consolidation des anciennes règles après choix");
        var before=store.Load(left.Name);
        store.Save(left.Name,before,source.Groups);
        Rejected(()=>store.SaveMerge("Concurrence",plan),"fusion concurrente refusée");
    }
    static void TestAssociations(){
        var folder=Path.GetFullPath("demo-associations-"+Guid.NewGuid().ToString("N"));
        var store=new ProfileStore(folder);
        var start=store.Save("Général",null,MergeSource().Groups);
        var appProfile=store.Duplicate(start,"Navigateur");
        var webProfile=store.Duplicate(start,"Portail");
        store.SetDefault(start);
        string app=SourceLink.App("MSEDGE"),site=SourceLink.Site("https://Portail.Example.org:8443/path?q=demo#test");
        Check(app=="app:msedge.exe"&&SourceLink.App("MsEdge.Exe")==app&&SourceLink.App("C:\\test.exe")==null,
            "nom du processus Windows exact, sans chemin");
        Check(site=="web:portail.example.org"&&SourceLink.Site("PORTAIL.EXAMPLE.ORG.")==site&&
            SourceLink.Site("portail.example.org.evil.invalid")!=site&&SourceLink.Site("www.portail.example.org")!=site,
            "hôte exact sans chemin, port, paramètres ni confusion de sous-domaines");
        Check(SourceLink.Site("https://münich.example")=="web:xn--mnich-kva.example","noms internationaux");
        Check(SourceLink.Site("localhost:8443")=="web:localhost","intranet avec port");
        Check(SourceLink.Site("https://[::1]:80/")=="web:[::1]","IPv6");
        Check(SourceLink.Site("file:///C:/test")==null&&SourceLink.Site("https://a@b.example")==null&&
            SourceLink.Site("*.example.org")==null&&SourceLink.Site("texte libre")==null,"sources Web ambiguës rejetées");
        store.UpdateLink(app,null,appProfile);store.UpdateLink(site,null,webProfile);
        Rejected(()=>store.UpdateLink(app,null,start),"pas de réattribution silencieuse en cas de concurrence");

        var links=new ProfileStore(folder).Links();
        Check(links.Length==2&&store.SelectPages(null,1)[0].Profile.Name==start.Name,"associations persistantes et anciennes sessions inchangées");
        var only=new CaptureSession(Sample(app,new[]{site,site,site}));
        Check(!only.HasOtherFiles&&store.SelectPages(only.Source,1)[0].Profile.Name==webProfile.Name,"site prioritaire sur application et défaut");
        Check(!File.ReadAllText(Path.Combine(only.Folder,"Etapes.csv")).Contains("example.org")&&
            !File.ReadAllText(Path.Combine(only.Folder,SessionSource.FileName)).Contains("portail")&&
            !File.ReadAllText(Path.Combine(folder,"associations.dat")).Contains("portail"),"aucune source en clair dans les métadonnées");
        var many=new CaptureSession(Sample(app,new[]{site,SourceLink.Site("autre.example.org"),site}));
        Check(store.SelectPages(many.Source,3).Select(x=>x.Name).SequenceEqual(new[]{webProfile.Name,appProfile.Name,webProfile.Name}),
            "repli sur l’application limité à la capture sans site associé");
        var subset=new CaptureSession(many.Apply(new[]{true,false,true},true,true,null));
        Check(store.SelectPages(subset.Source,1)[0].Profile.Name==webProfile.Name,"sélection recalculée après tri");
        var unknown=new CaptureSession(Sample(app,new[]{site,null,site}));
        Check(store.SelectPages(unknown.Source,3).Select(x=>x.Name).SequenceEqual(new[]{webProfile.Name,appProfile.Name,webProfile.Name}),
            "site incertain ramené à l’application sans modifier les autres captures");
        store.Rename(webProfile,"Portail renommé");
        Check(store.SelectPages(only.Source,1)[0].Profile.Name=="Portail renommé","renommage du profil associé");
        var stale=store.Links().Single(x=>x.Web);
        store.UpdateLink(site,stale,start);
        Check(store.SelectPages(only.Source,1)[0].Profile.Name==start.Name,"réattribution prise en compte à la prochaine analyse");
        Rejected(()=>store.UpdateLink(site,stale,null),"dissociation concurrente refusée");
        store.UpdateLink(site,store.Links().Single(x=>x.Web),null);
        Check(store.SelectPages(only.Source,1)[0].Profile.Name==appProfile.Name,"dissociation du site sans supprimer le profil");
        store.Delete(appProfile);
        Check(store.SelectPages(only.Source,1)[0].Profile.Name==start.Name&&store.Links().Length==0,"suppression du profil associé et retour au défaut");
        File.WriteAllBytes(Path.Combine(only.Folder,SessionSource.FileName),new byte[]{0,1});
        var broken=new CaptureSession(only.Folder);
        Check(broken.SourceUnreadable&&broken.HasOtherFiles&&broken.Source==null,"source illisible signalée et protégée");
    }
    static void TestDefault(){
        var folder=Path.GetFullPath("demo-defaut-"+Guid.NewGuid().ToString("N"));
        var store=new ProfileStore(folder);
        Check(store.LoadDefault()==null&&!Directory.Exists(folder),"aucun profil imposé au premier démarrage");
        var book=new RuleBook(store,"Équipe A",true);
        book.Set(null,"Durand DUPONT","Contact 01",true);book.Save();
        var before=book.Draft;
        store.SetDefault(before);
        var reopened=new ProfileStore(folder);
        Check(reopened.LoadDefault().Revision==before.Revision,"préférence conservée après réouverture");
        var copy=store.Duplicate(before,"Équipe B");
        Check(reopened.LoadDefault().Name==before.Name,"la duplication ne change pas le choix par défaut");
        book.Set(null,"192.0.2.81","",false);book.Save();
        Check(reopened.LoadDefault().Count==2,"dernières règles reprises après modification hors session");
        Rejected(()=>store.SetDefault(before),"sélection périmée refusée");
        store.Rename(book.Draft,"Équipe principale");
        Check(reopened.LoadDefault().Name=="Équipe principale","renommage suivi automatiquement");
        store.SetDefault(copy);
        Check(reopened.LoadDefault().Name==copy.Name,"changement du profil préféré");
        store.Delete(store.Load("Équipe principale"));
        Check(reopened.LoadDefault().Name==copy.Name,"suppression d’un autre profil sans impact");
        store.SetDefault(null);
        Check(reopened.LoadDefault()==null&&store.Load(copy.Name).Count==1,"retrait du choix sans supprimer le profil");
        store.SetDefault(copy);
        var path=Path.Combine(folder,copy.Name+".cgocr");
        File.Move(path,path+".absent");
        Rejected(()=>store.LoadDefault(),"profil par défaut absent détecté");
        var replacement=new RuleBook(store,copy.Name,true);
        replacement.Set(null,"Exemple","Alias",true);replacement.Save();
        Rejected(()=>store.LoadDefault(),"un profil différent du même nom ne remplace pas le choix");
        store.SetDefault(replacement.Draft);
        store.Delete(replacement.Draft);
        Check(reopened.LoadDefault()==null,"suppression du profil par défaut efface la préférence");
    }
    static void TestProfileActions(){
        var folder=Path.GetFullPath("demo-gestion-"+Guid.NewGuid().ToString("N"));
        var store=new ProfileStore(folder);
        var draft=new RuleBook(store,"Équipe principale",true);
        draft.Set(null,"durand.dupont@example.org","contact@example.org",false);
        draft.Set(null,"Durand DUPONT","Contact 01",true);
        draft.Set(null,"192.0.2.81","",false);draft.Save();
        var source=draft.Draft;
        var path=Path.Combine(folder,source.Name+".cgocr");
        var bytes=File.ReadAllBytes(path);
        var copy=store.Duplicate(source,"Équipe copie");
        Check(store.Names().Length==2&&copy.Revision!=source.Revision&&bytes.SequenceEqual(File.ReadAllBytes(path)),
            "copie indépendante et fichier source intact");
        var second=new RuleBook(store,copy.Name,false);
        Check(second.BySource("DURAND.DUPONT@example.org").Single().Value=="contact@example.org"&&
            second.BySource("Durand DUPONT").Single().Value=="Contact 01"&&second.BySource("192.0.2.81").Single().Value=="",
            "copie des empreintes, recherches libres et masques");
        Rejected(()=>store.Rename(source,copy.Name.ToUpperInvariant()),"renommage sans écrasement");
        Rejected(()=>store.Duplicate(source,copy.Name),"duplication sans écrasement");
        Rejected(()=>store.Rename(source,"Sans profil"),"nom réservé interdit au renommage");
        Rejected(()=>store.Duplicate(source,"..\\ailleurs"),"chemin interdit à la duplication");
        Rejected(()=>store.Duplicate(source,"sans profil"),"nom réservé interdit à la duplication");
        Rejected(()=>store.Rename(source,source.Name),"nom identique refusé");
        second.Set(second.BySource("Durand DUPONT").Single(),null,"Nouvelle valeur",false);second.Save();
        Check(!store.Load(source.Name).Aliases.Contains("Nouvelle valeur")&&store.Load(copy.Name).Aliases.Contains("Nouvelle valeur"),
            "modifier une copie laisse la source intacte");
        Rejected(()=>store.Delete(copy),"suppression d’une version périmée refusée");
        Rejected(()=>store.Rename(copy,"Test"),"renommage d’une version périmée refusé");
        Rejected(()=>store.Duplicate(copy,"Test"),"copie d’une version périmée refusée");
        store.Rename(source,"ÉQUIPE PRINCIPALE");
        Check(store.Names().Contains("ÉQUIPE PRINCIPALE"),"changement de casse du nom");
        Rejected(()=>store.Delete(source),"ancienne sélection invalidée après changement de casse");
        store.Rename(store.Load("ÉQUIPE PRINCIPALE"),"Référence");
        var renamed=store.Load("Référence");
        Check(!File.Exists(path)&&renamed.Count==3&&bytes.SequenceEqual(File.ReadAllBytes(Path.Combine(folder,"Référence.cgocr"))),
            "renommage sans altérer les règles chiffrées");
        store.Delete(renamed);
        Check(store.Names().Single()==copy.Name&&store.Load(copy.Name).Count==3,"suppression ciblée et copie conservée");
        foreach(var item in second.Draft.Rules.ToArray())second.Remove(item);
        second.Save();var empty=store.Duplicate(second.Draft,"Vide");
        store.Rename(empty,"Autre vide");store.Delete(second.Draft);
        Check(store.Load("Autre vide").Count==0,"gestion des profils vides");
        store.Delete(store.Load("Autre vide"));
        Check(store.Names().Length==0,"suppression du dernier profil");
    }
    static async Task TestRules(){
        var store=new ProfileStore(Path.GetFullPath("demo-regles-"+Guid.NewGuid().ToString("N")));
        var book=new RuleBook(store,"Démonstration",true);
        Check(store.Names().Length==0,"nouveau profil sans écriture prématurée");
        var mail=book.Set(null,"durand.dupont@example.org","contact@exemple.invalid",false);
        var address=book.Set(null,"192.0.2.81","192.0.2.20",false);
        book.Set(null,"12345-jdoe","90001-asmith",false);
        book.Set(null,"AB72-CD34-EF56","",false);
        var name=book.Set(null,"Durand DUPONT","Contact 01",false);
        Check(book.Draft.Count==5&&book.Draft.Terms.Single()=="Durand DUPONT"&&mail.Term=="","classification automatique et recherche libre");
        Check(book.BySource("DURAND.DUPONT @ example.org").Single()==mail&&book.BySource("12345-JDOE").Any(),
            "recherche de source exacte avec les mêmes conventions que l’OCR");
        Rejected(()=>book.Set(null,"12345-JDOE","autre",false),"doublon normalisé refusé");
        Rejected(()=>book.Set(null,"DURAND.DUPONT@example.org","autre",true),"doublon littéral refusé");
        Rejected(()=>book.Set(mail,null,"durand.dupont@example.org",false),"source confidentielle refusée comme remplacement");
        Rejected(()=>book.Set(mail,null,"Durand DUPONT",false),"autre donnée du profil refusée comme remplacement");
        Rejected(()=>book.Set(null,"Nom;Autre nom","Contact 01",false),"valeurs multiples refusées");
        book.Save();var first=store.Load(book.Draft.Name);
        Check(!book.Dirty&&first.Count==5&&first.Terms.Single()=="Durand DUPONT","création du profil hors session");
        book.Remove(address);
        Check(book.Draft.Count==4&&book.Removed==1&&store.Load(first.Name).Count==5,"suppression en attente");
        book.Undo();
        Check(book.Draft.Count==5&&!book.Dirty,"annulation de la suppression");
        book.Set(mail,null,"aide@example.org",false);
        book.Set(name,"Durand D.","Contact 05",false);
        Check(!book.BySource("Durand DUPONT").Any()&&book.BySource("Durand D.").Single().Value=="Contact 05","modification de la source");
        book.Undo();book.Save();
        var reloaded=new RuleBook(store,first.Name,false);
        Check(reloaded.BySource("DURAND.DUPONT@example.org").Single().Value=="aide@example.org"&&reloaded.BySource("Durand DUPONT").Any(),
            "modification du remplacement à source protégée constante");
        var report=new OcrReport(3);
        await report.Scan(new CaptureSession(Sample()),CancellationToken.None,(i,total)=>{});
        report.Find("",reloaded.Draft,true);
        Check(report.Groups.Count==5&&report.Groups.All(g=>g.Hits.Count==3&&reloaded.Draft.Matches(g).Single().Value==g.Substitute),
            "les cinq règles préparées hors session sont reprises par le véritable OCR sur trois images");
        reloaded.Remove(reloaded.BySource("Durand DUPONT").Single());reloaded.Save();
        report.Find("",store.Load(first.Name),true);
        Check(report.Groups.Count==4,"suppression d’une recherche libre prise en compte à la prochaine analyse");
        book.Set(null,"Autre personne","Profil test",true);
        Rejected(()=>book.Save(),"protection contre une modification concurrente du profil");
        string path=Path.Combine(Path.GetFullPath("."),"test-regles-"+Guid.NewGuid().ToString("N")+".cgocrx");
        string password=Guid.NewGuid().ToString("N");
        ProfileExchange.Export(reloaded.Draft,path,password);
        var copy=store.Import(path,password,"Import");
        Check(new MergePlan(copy,reloaded.Draft,true).Duplicates==4,"export, import et fusion après modification hors session");
        foreach(var item in reloaded.Draft.Rules.ToArray())reloaded.Remove(item);
        reloaded.Save();
        Check(store.Load(first.Name).Count==0,"suppression de la dernière règle sans effacer le profil");
        reloaded.Set(null,"Exemple","",true);reloaded.Save();
        Check(store.Load(first.Name).Count==1&&store.Load(first.Name).Aliases.Single()=="","réutilisation du profil vidé avec masque noir");
    }
    static void WholeTests(){
        var store=new ProfileStore(Path.GetFullPath("mots-"+Guid.NewGuid().ToString("N")));
        var report=new OcrReport(1);
        report.SetPage(0,new Size(1800,475),new System.Collections.Generic.List<ReadLine>{
            Line("DUPONT","(Dupont)","DUPONTier","DUPONT2","ÉDUPONT","a_DUPONT","DUPONT-sud","l’DUPONT")});
        report.Find("DUPONT",null,false,false,true);
        Check(report.Groups.Single().Hits.Count==4,"frontières Unicode, chiffres, ponctuation, apostrophe et trait d’union");
        report.Find("DUPONT",null,false,true,true);
        Check(report.Groups.Single().Hits.Count==3,"mot entier sensible à la casse");
        report.Groups.Single().Substitute="";
        Check(OpaqueColor.SaveMask(Color.SteelBlue),"couleur des détections");
        var masked=report.Build(new MaskPlan[1]);
        Check(masked[0].MapZones(new Size(1800,475)).All(z=>z.Automatic&&z.Tint.ToArgb()==Color.SteelBlue.ToArgb()),
            "masques OCR colorés indépendamment des règles");
        Check(OpaqueColor.SaveMask(Color.Black),"couleur initiale du compte");
        var saved=store.Save("Session",null,report.Groups);
        Check(BitConverter.ToInt32(saved.Serialize(),0)==6&&BitConverter.ToInt32(saved.Serialize(true),0)==7,"formats mot entier");
        var copy=store.Duplicate(store.Load("Session"),"Copie");
        string path=Path.GetFullPath("test-"+Guid.NewGuid().ToString("N")+".cgocrx"),pwd=Guid.NewGuid().ToString("N")+"!Test";
        ProfileExchange.Export(copy,path,pwd);
        var imported=store.Import(path,pwd,"Import");
        Check(imported.Rules.Single().WholeWord&&imported.Rules.Single().MatchCase,"partage et duplication des deux critères");
        var book=new RuleBook(store,"Général",true);
        book.Set(null,"DUPONT","Général",true);
        book.Set(null,"DUPONT","Complet",true,false,true);
        Check(book.BySource("Dupont").Count()==2,"recherche de variantes");
        book.Save();
        var merged=store.SaveMerge("Ensemble",new MergePlan(store.Load("Général"),imported,true));
        report.Find("",merged,true);
        Check(report.Groups.Count==3&&report.Groups.Single(g=>g.Substitute=="").Hits.Count==3&&
            report.Groups.Single(g=>g.Substitute=="Complet").Hits.Count==1,"fusion et priorité des règles spécifiques");
    }
    static void CaseTests(){
        string folder=Path.GetFullPath("demo-casse-"+Guid.NewGuid().ToString("N"));
        var store=new ProfileStore(folder);
        var report=new OcrReport(2);
        var words=new System.Collections.Generic.List<ReadLine>{Line("DUPONT","Dupont","dupont"),Line("ÉCOLE","école")};
        for(int i=0;i<2;i++)report.SetPage(i,new Size(920,475),words);
        report.Find("DUPONT;Dupont");
        Check(report.Groups.Single().Hits.Count==6,"variantes regroupées par défaut");
        report.Find("DUPONT;Dupont;DUPONT;ÉCOLE",null,false,true);
        Check(report.Groups.Count==3&&report.Groups.All(g=>g.Hits.Count==2&&g.Kind==OcrReport.Exact),
            "variantes strictes distinctes, accents et doublons");
        report.Groups.Single(g=>g.Original=="DUPONT").Substitute="";
        report.Groups.Single(g=>g.Original=="Dupont").Substitute="Contact 01";
        var profile=store.Save("Session",null,report.Groups);
        var saved=store.Load(profile.Name);
        Check(saved.Count==3&&saved.Terms.Count()==3&&saved.Rules.All(r=>r.MatchCase),"casse mémorisée par règle après la session");
        report.Find("",saved,true);
        Check(report.Groups.Count==3&&report.Groups.Single(g=>g.Original=="DUPONT").Substitute==""&&
            report.Groups.Single(g=>g.Original=="Dupont").Substitute=="Contact 01","masque et remplacement indépendants");
        var copy=store.Duplicate(saved,"Copie");
        store.Rename(copy,"Renommé");
        Check(store.Load("Renommé").Rules.All(r=>r.MatchCase),"duplication et renommage avec casse");
        string path=Path.Combine(folder,"test.cgocrx"),pwd=Guid.NewGuid().ToString("N")+"!Test";
        ProfileExchange.Export(saved,path,pwd);
        var imported=store.Import(path,pwd,"Import");
        Check(imported.Count==3&&imported.Rules.All(r=>r.MatchCase)&&imported.LocalToken!=saved.LocalToken,"partage sans identité locale et respect de la casse");
        var book=new RuleBook(store,"Général",true);
        book.Set(null,"dupont","Général",true);
        book.Save();
        Check(BitConverter.ToInt32(book.Draft.Serialize(),0)==2&&BitConverter.ToInt32(book.Draft.Serialize(true),0)==3,
            "formats compatibles sans règle sensible à la casse");
        var old=store.Load("Général");
        report.Find("",old,true);
        Check(report.Groups.Single().Hits.Count==6&&!old.Rules.Single().MatchCase,"profil standard sans distinction de casse");
        var plan=new MergePlan(old,imported,true);
        var merged=store.SaveMerge("Ensemble",plan);
        report.Find("",merged,true);
        Check(merged.Count==4&&report.Groups.Count==4&&report.Groups.Single(g=>g.Original=="dupont").Substitute=="Général"&&
            report.Groups.Single(g=>g.Original=="DUPONT").Substitute=="","priorité à la casse exacte et repli général après fusion");
        var duplicate=new MergePlan(imported,saved,true);
        Check(duplicate.Duplicates==3&&duplicate.Items.Count==3&&duplicate.Pending==0,"doublons des mêmes graphies");
        report.FindPages("",new[]{new PageProfile(old,""),new PageProfile(imported,"")},true);
        Check(report.Groups.Count==4&&report.Groups.Single(g=>g.Profile==old).Hits.Count==3&&
            report.Groups.Where(g=>g.Profile==imported).All(g=>g.Hits.Single().Index==1),"isolation de la casse par capture");
        var edit=new RuleBook(store,"Session",false);
        Check(edit.BySource("DUPONT").Single().Value==""&&!edit.BySource("dupont").Any(),"filtrage par source et casse");
        var original=edit.BySource("Dupont").Single();
        edit.Set(original,null,"Autre",true);
        Check(edit.BySource("Dupont").Single().MatchCase,"modification du remplacement sans changer la casse");
        Rejected(()=>edit.Set(null,"Dupont","Valeur",true,true),"doublon strict refusé");
        edit.Save();
        Check(new MergePlan(edit.Draft,imported,true).Pending==1,"conflit de remplacement pour une même graphie");
        var change=new RuleBook(store,"Général",false);
        var exact=change.Set(change.Draft.Rules.Single(),"dupont","Général",true,true);
        Check(exact.MatchCase&&!change.BySource("DUPONT").Any(),"activation de la casse sur une règle existante");
        change.Undo();
        Check(!change.Dirty&&change.BySource("DUPONT").Any(),"annulation du choix de casse");
        var mixed=new OcrReport(1);
        mixed.SetPage(0,new Size(800,200),new System.Collections.Generic.List<ReadLine>{Line("Durand","DUPONT"),Line("Durand","Dupont"),Line("192.0.2.1")});
        mixed.Find("Durand  DUPONT",null,false,true);
        Check(mixed.Groups.Count==2&&mixed.Groups.Single(g=>g.Kind==OcrReport.Exact).Hits.Count==1,"espaces OCR et détection automatique inchangée");
    }
    public static async Task ReadDemo(){
        WholeTests();CaseTests();
        TestAssociations();
        TestManualProfiles();
        TestRenameChoices();
        await TestMixed();
        TestDefault();
        TestProfileActions();
        await TestRules();
        TestMerge();
        TestProfiles();
        var units=new OcrReport(2);
        units.SetPage(0,new Size(900,300),new System.Collections.Generic.List<ReadLine>{
            Line("Durand.DUPONT", "@", "example", ".", "org"),Line("12345-jdoe"),Line("10.2.3.4","10.2.3.4"),
            Line("06 12 23 45 67"),Line("999.12.0.4"),Line("Durand", "DUPONT"),Line("AB72-CD34-EF56")});
        units.SetPage(1,new Size(900,300),new System.Collections.Generic.List<ReadLine>{
            Line("durand.dupont@example.org"),Line("12345-JDOE"),Line("10.2.3.4"),Line("+33 6 12 23 45 67"),
            Line("contact.01@example.org"),Line("192.0.2.1")});
        units.Find("Durand DUPONT");
        Check(units.Groups.Count==8&&units.Groups.Count(g=>g.Hits.Count==2)==3&&units.Groups.Single(g=>g.Hits.Count==3).Original=="10.2.3.4",
            "regroupement, ponctuation, casse de l’identifiant et occurrences multiples");
        Check(units.Groups.All(g=>g.Substitute!="contact.01@example.org"&&g.Substitute!="192.0.2.1"),"pas de réutilisation des valeurs détectées");
        var account=units.Groups.Single(g=>g.Kind=="Identifiant");
        Check(account.Original=="12345-jdoe"&&account.Hits.Count==2&&account.Substitute=="90001-asmith",
            "identifiant de démonstration et remplacement cohérent");
        units.Groups[0].Substitute="modification";units.Groups[1].Enabled=false;
        units.Find("Durand DUPONT;autre nom");
        Check(units.Groups[0].Substitute=="modification"&&!units.Groups[1].Enabled,"édition préservée pendant une recherche");
        units.Groups[0].Substitute="Durand.DUPONT@example.org";
        Check(units.ReusesOriginal(),"refus d’une valeur sensible réintroduite");
        var codes=new OcrReport(1);
        codes.SetPage(0,new Size(900,300),new System.Collections.Generic.List<ReadLine>{
            Line("AB12","CD34"),Line("AB12-CD34"),Line("ABCD-EFGH")});
        codes.Find("");
        Check(codes.Groups.Count==2&&codes.Groups.Sum(g=>g.Hits.Count)==3,"codes groupés avec tirets ou espaces");
        var session=new CaptureSession(Sample());
        var report=new OcrReport(3);
        await report.Scan(session,CancellationToken.None,(n,total)=>{});
        foreach(var g in report.Groups)Console.WriteLine(g.Kind+" "+g.Original+" -> "+g.Substitute+" ("+g.Hits.Count+")");
        Check(report.Groups.Count==4&&report.Groups.All(g=>g.Hits.Count==3),"moteur OCR réel, quatre valeurs à trois emplacements");
        report.Find("Durand DUPONT");
        Check(report.Groups.Count==5&&report.Groups.All(g=>g.Hits.Select(h=>h.Bounds).Distinct().Count()==3),"nom ajouté sur les trois captures");
        var old=new MaskPlan[3];
        old[1]=new MaskPlan(new Size(920,475),new[]{new Rectangle(900,440,12,12)});
        var plans=report.Build(old);
        Check(plans[1].Count==6&&plans[0].Count==5&&old[1].Count==1,"conservation des zones manuelles");
        var fixedPlan=MaskPlan.FixedForOther(plans[0],plans[1]);
        var areas=fixedPlan.MapZones(new Size(920,475)).ToList();
        Check(areas.Count==6&&areas[0].Bounds==report.Groups[0].Hits[0].Bounds&&!areas.Last().Automatic,
            "les zones OCR ne sont pas répliquées à des coordonnées fixes");
        var output=new CaptureSession(session.Apply(new[]{true,true,true},true,true,null,null,plans));
        for(int i=0;i<3;i++){
            using(var clean=output.Rows[i].Clean())
            using(var source=session.Rows[i].Clean())
            using(var annotated=new Bitmap(output.Rows[i].Marked)){
                var boxes=plans[i].MapZones(clean.Image.Size).ToList();
                for(int j=0;j<5;j++){
                    int y=105+((i+j)%5)*64;
                    int x=240+i*100;
                    var box=boxes.Single(b=>b.Automatic&&b.Bounds.Contains(x+20,y+14));
                    for(int yy=y;yy<y+36;yy++)for(int xx=x;xx<x+310;xx++){
                        if(source.Image.GetPixel(xx,yy).ToArgb()!=Color.White.ToArgb()&&!box.Bounds.Contains(xx,yy))
                            throw new Exception("Caractère non couvert "+i+" / "+j+" / "+xx+" "+yy+" "+box.Bounds);
                        if(clean.Image.GetPixel(xx,yy)!=annotated.GetPixel(xx,yy))throw new Exception("Différence de sortie");
                    }
                }
                Check(boxes.Where(b=>b.Automatic).Select(b=>b.Value).SequenceEqual(report.Groups.Select(g=>g.Substitute)),
                    "valeurs stables, couverture des pixels et deux sorties PNG "+i);
            }
        }
        Check(File.ReadAllText(Path.Combine(output.Folder,"Etapes.csv")).IndexOf("example.org",StringComparison.Ordinal)<0,"aucune table OCR dans le CSV");
        var cancelled=false;
        try{await report.Scan(session,new CancellationToken(true),(n,t)=>{});}catch(OperationCanceledException){cancelled=true;}
        Check(cancelled,"annulation de la détection");
    }
}
