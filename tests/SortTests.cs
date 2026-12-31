using MarkerExchangeWindow = StyleExchangeWindow<MarkerStyle>;
using MarkerTransfer = StyleTransfer<MarkerStyle>;
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Reflection;
using System.Security.Cryptography;

class SortTests {
    static void Check(bool test,string name){if(!test)throw new Exception(name);Console.WriteLine("OK "+name);}
    static string Fingerprint(string folder){
        using(var sha=SHA256.Create()){
            return String.Join("|",Directory.GetFiles(folder,"*",SearchOption.AllDirectories).OrderBy(n=>n)
                .Select(p=>p.Substring(folder.Length)+Convert.ToBase64String(sha.ComputeHash(File.ReadAllBytes(p)))));
        }
    }
    static void ExpectFailure(Action job,string label){
        bool failed=false;
        try{job();}catch(IOException){failed=true;}catch(InvalidOperationException){failed=true;}
        Check(failed,label);
    }
    static string Sample(string root,bool activeCheck){
        using(var a=new Album(root)){
            string[] kind={"gauche","resultat","droit","manuel","repere","gauche","gauche","resultat","gauche","gauche","gauche","gauche"};
            for(int i=0;i<kind.Length;i++){
                using(var shot=new Shot{Image=new Bitmap(710,405,PixelFormat.Format32bppRgb)}){
                    using(var g=Graphics.FromImage(shot.Image))
                    using(var title=new Font("Segoe UI",32,FontStyle.Bold,GraphicsUnit.Pixel))
                    using(var body=new Font("Segoe UI",19,FontStyle.Regular,GraphicsUnit.Pixel))
                    using(var white=new SolidBrush(Color.White))
                    using(var blue=new SolidBrush(Color.FromArgb(15,100,146)))
                    using(var ink=new SolidBrush(Color.FromArgb(27,54,78))){
                        g.Clear(Color.FromArgb(233,242,245));g.FillRectangle(white,36,26,638,350);
                        g.DrawString(UiSample.In("DÉMONSTRATION","DEMO","DEMO","DEMO","DEMO"),body,blue,80,74);
                        g.DrawString(UiSample.In("Mes préférences","My preferences","Mis preferencias","Meine Einstellungen","Preferências"),title,ink,80,120);
                        g.DrawString(UiSample.In("Langue de l’interface","Display language","Idioma de la interfaz","Anzeigesprache","Idioma da interface"),body,ink,80,190);
                        g.DrawString(UiSample.In("Français","English (US)","Español","Deutsch","Português"),body,ink,460,190);
                        g.FillRectangle(blue,80,260,163,53);g.DrawString(I18n.T("Enregistrer"),body,white,101,271);
                        g.DrawLine(Pens.Silver,80,239,600,239);
                        g.FillRectangle(blue,48+i*4,344,5,5);
                    }
                    if(kind[i]!="resultat"&&kind[i]!="manuel")shot.Click=i==11?new Point(704,399):new Point(225,287);
                    a.Save(shot,kind[i]);
                }
            }
            if(activeCheck){
                var open=new CaptureSession(a.Folder);
                ExpectFailure(()=>open.Apply(open.Rows.Select(r=>true).ToArray(),true,true,null),"session active protégée");
            }
            return a.Folder;
        }
    }
    static void Crop(string file,Rectangle rect){
        using(var current=new Bitmap(file))
        using(var part=current.Clone(rect,PixelFormat.Format32bppRgb))
            part.Save(file+".crop",ImageFormat.Png);
        File.Replace(file+".crop",file,null);
    }
    static void MenuTests(string root){
        string folder;
        using(var album=new Album(root))
        using(var shot=new Shot{Area=new Rectangle(-500,150,500,350),Image=new Bitmap(500,350),Click=new Point(180,97)})
        using(var menu=new Bitmap(220,260)){
            folder=album.Folder;
            using(var g=Graphics.FromImage(shot.Image))g.Clear(Color.White);
            using(var g=Graphics.FromImage(menu))g.Clear(Color.DarkBlue);
            Check(!Target.CanInclude(shot.Area,new Rectangle(5,150,220,260)),"fenêtre extérieure exclue");
            Check(!Target.CanInclude(shot.Area,new Rectangle(-520,100,9000,9000)),"surface de menu excessive refusée");
            Target.AddMenu(shot,new Rectangle(-600,30,220,260),menu);
            Check(shot.Area==new Rectangle(-600,30,600,470)&&shot.Image.Size==shot.Area.Size,
                "extension du cadre à gauche et en haut sur écran à coordonnées négatives");
            Check(shot.Click==new Point(280,217),"repère translaté vers le nouveau cadre");
            Check(shot.Image.GetPixel(300,10).ToArgb()==Color.FromArgb(235,238,242).ToArgb()&&
                shot.Image.GetPixel(400,200).ToArgb()==Color.White.ToArgb()&&
                shot.Image.GetPixel(130,150).ToArgb()==Color.DarkBlue.ToArgb(),"fond neutre, fenêtre et menu uniquement");
            Target.AddMenu(shot,new Rectangle(-100,300,220,260),menu);
            Check(shot.Area.Size==new Size(720,530)&&shot.Click==new Point(280,217),"extension à droite et en bas sans décaler le repère");
            album.Save(shot,"droit");
        }
        var session=new CaptureSession(folder);
        using(var image=session.Rows.Single().Clean()){
            Check(image.Click==new Point(280,217)&&image.Image.Size==new Size(720,530),"relecture du clic et des dimensions par le tri");
        }
        string output=session.Apply(new[]{true},true,true,null);
        var row=new CaptureSession(output).Rows.Single();
        Check(row.Click==new Point(280,217)&&row.Width==720&&row.Height==530,"conservation après copie triée");
    }
    static async Task AreaVisual(){
        var work=Screen.PrimaryScreen.WorkingArea;
        int x=work.Left+work.Width/2-210,y=work.Top+work.Height/2-128;
        using(var back=new Form{StartPosition=FormStartPosition.Manual,FormBorderStyle=FormBorderStyle.None,TopMost=true,BackColor=Color.Teal,Bounds=new Rectangle(x-80,y-50,540,370)})
        using(var front=new Form{StartPosition=FormStartPosition.Manual,FormBorderStyle=FormBorderStyle.None,TopMost=true,BackColor=Color.Coral,Bounds=new Rectangle(x+190,y-50,360,360)}){
            back.Show();front.Show();front.Activate();await Task.Delay(650);
            var bounds=new Rectangle(x,y,420,256);
            var region=new ScreenArea(bounds);
            using(var src=new Source(region)){
                src.Start();
                Check(src.Active&&src.IsRegion&&!src.NeedsRestart,"zone active sans fenêtre cible");
                Check(!src.CanMark(new Point(x+420,y))&&src.CanMark(new Point(x+419,y+255)),"limites des clics");
                using(var shot=await src.Take(false,new Point(x+190,y+101),false)){
                    Check(shot.Image.Size==bounds.Size&&shot.Click==new Point(190,101),"dimensions et repère relatifs");
                    Check(shot.Image.GetPixel(40,130).ToArgb()==Color.Teal.ToArgb()&&shot.Image.GetPixel(370,130).ToArgb()==Color.Coral.ToArgb(),"deux fenêtres partiellement visibles");
                }
                using(var ui=new Dashboard(Target.Demo(back.Handle))){
                    Field<Label>(ui,"folder").Text=@"C:\Captures";
                    ui.Show();
                    await Task.Delay(300);
                    ui.Size=ui.MinimumSize;
                    Field<ComboBox>(ui,"mode").SelectedIndex=2;
                    typeof(Dashboard).GetField("areaChoice",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(ui,region);
                    await ui.Inspect();
                    Check(Field<PictureBox>(ui,"preview").Image!=null,"aperçu de zone");
                    await Task.Delay(400);
                    using(var image=await new Source(Target.Demo(ui.Handle),false).Take(true,null,false))
                        image.Image.Save("zone-ecran.png",ImageFormat.Png);
                }
                front.Hide();await Task.Delay(350);
                using(var shot=await src.Take(false,null,false))
                    Check(shot.Image.GetPixel(370,130).ToArgb()==Color.Teal.ToArgb(),"zone fixe après changement de fenêtre");
            }
        }
    }
    static void IndividualMarkers(string root){
        var source=new CaptureSession(Sample(root,false));
        string hash=Fingerprint(source.Folder);
        var all=source.Rows.Select(r=>true).ToArray();
        var blue=new MarkerStyle(Color.SteelBlue,Color.Navy,Color.White,true,7,140);
        var green=new MarkerStyle(Color.Green,Color.Yellow,Color.Navy,false,3,95);
        var plan=source.Markers.Copy();
        foreach(int id in new[]{1,3,6})plan.Set(id,blue);
        plan.Set(4,green);
        var output=new CaptureSession(source.ApplyMarkers(all,true,true,null,null,null,plan,true));
        Check(!output.HasOtherFiles&&output.Markers.Same(plan)&&!source.Markers.HasCustom&&hash==Fingerprint(source.Folder),
            "styles individuels relus, session initiale intacte");
        for(int i=0;i<all.Length;i++){
            var row=output.Rows[i];
            using(var shot=row.Clean()){
                Check(File.ReadAllBytes(row.Raw).SequenceEqual(File.ReadAllBytes(source.Rows[i].Raw))&&
                    File.ReadAllBytes(row.Marked).SequenceEqual(File.ReadAllBytes(source.Rows[i].Marked))==!plan.Custom(i+1),
                    "seule la sélection change, capture "+row.Number);
                if(!row.Click.HasValue)Check(shot.HasBadge==(i==3),"numérotation hors sélection préservée "+row.Number);
            }
        }
        var keep=output.Rows.Select(r=>r.Number!=1&&r.Number!=5).ToArray();
        var crops=new CropPlan[all.Length];
        crops[2]=new CropPlan(new Size(710,405),new Rectangle(10,10,660,350),false);
        var masks=new MaskPlan[all.Length];
        masks[3]=new MaskPlan(new Size(710,405),new[]{new Rectangle(50,90,120,40)});
        var sorted=new CaptureSession(output.Apply(keep,true,false,null,crops,masks));
        Check(sorted.Markers.For(2).Encode()==blue.Encode()&&sorted.Markers.For(3).Encode()==green.Encode()&&
            sorted.Markers.For(4).Encode()==blue.Encode()&&!sorted.Markers.Custom(1)&&!sorted.Markers.Custom(6),
            "renumérotation après suppression de lignes et déplacement des styles");
        Check(new CaptureSession(output.Backup).Markers.Same(plan),"sauvegarde des styles avant tri");
        using(var cropped=sorted.Rows[1].Clean())using(var masked=sorted.Rows[2].Clean())
            Check(cropped.Click==new Point(215,277)&&masked.Image.GetPixel(70,115).ToArgb()==Color.Black.ToArgb(),
                "styles individuels avec recadrage et masquage");
        var reset=sorted.Markers.Copy();
        reset.Set(2,reset.Base);
        var subset=new CaptureSession(sorted.ApplyMarkers(sorted.Rows.Select(r=>true).ToArray(),true,true,null,null,null,reset,true));
        Check(!subset.Markers.Custom(2)&&subset.Markers.Custom(3)&&subset.Markers.Custom(4),"retour au style commun pour une seule capture");
        var uniform=new CaptureSession(subset.Apply(subset.Rows.Select(r=>!subset.Markers.Custom(r.Number)).ToArray(),true,true,null));
        Check(!File.Exists(Path.Combine(uniform.Folder,MarkerStyle.FileName)),"suppression du dernier style individuel");
        var path=Path.Combine(uniform.Folder,MarkerStyle.FileName);
        foreach(string value in new[]{"0:"+blue.Encode(),"1:"+blue.Encode()+"\n1:"+green.Encode(),"99:"+blue.Encode(),
            "1:invalide","1:"+MarkerStyle.Standard.Encode(),new string('x',1600)}){
            File.WriteAllText(path,"2:"+MarkerStyle.Standard.Encode()+"\n"+value);
            ExpectFailure(()=>new CaptureSession(uniform.Folder),"liste de styles incohérente refusée");
        }
    }
    static void TransferTests(string root){
        string original=Environment.CurrentDirectory;
        string folder=Directory.CreateDirectory(Path.Combine(root,"echanges")).FullName;
        string file=Path.Combine(folder,"collection.cbstyles");
        var blue=new MarkerStyle(Color.SteelBlue,Color.Navy,Color.Gold,false,7,160);
        var green=new MarkerStyle(Color.DarkGreen,Color.Green,Color.White,true,2,110);
        string longest=new string('A',43)+"🌍ABC";
        try{
            Environment.CurrentDirectory=Directory.CreateDirectory(Path.Combine(folder,"source")).FullName;
            var sender=new MarkerLibrary();
            sender.Create("Démonstration",blue);sender.Create("Validation",green);
            sender.Create("Usage personnel",MarkerStyle.Standard);sender.Create(longest,blue);
            sender.Create("Validation (2)",blue);
            var selection=sender.ExportList().Where(e=>e.Name!="Usage personnel").ToArray();
            MarkerLibrary.Export(file,selection);
            var content=File.ReadAllText(file);
            Check(content.Contains("Démonstration")&&!content.Contains("Usage personnel")&&
                content.Split('\n').Length==6,"export limité aux quatre styles enregistrés choisis");
            ExpectFailure(()=>MarkerLibrary.Export(file,selection),"refus d’écraser un export existant");
            Check(File.ReadAllText(file)==content,"export initial inchangé");
            ExpectFailure(()=>MarkerLibrary.Export(Path.Combine(folder,"vide.cbstyles"),new MarkerTransfer[0]),"export vide refusé");
            ExpectBadFrame(()=>MarkerLibrary.Export(file+".txt",selection),"extension de styles obligatoire");
            Environment.CurrentDirectory=Directory.CreateDirectory(Path.Combine(folder,"vide")).FullName;
            var empty=new MarkerLibrary();
            var fresh=empty.PreviewImport(file);
            Check(fresh.Length==4&&fresh.All(x=>!x.Skipped&&x.Name==x.Target)&&!empty.Names.Any(),
                "aperçu sans écriture sur un compte vierge");
            empty.Import(fresh.Where(x=>x.Name=="Validation").ToArray());
            Check(new MarkerLibrary().Names.Single()=="Validation"&&empty.Get("Validation").Encode()==green.Encode(),
                "import sélectif du contraste et des dimensions");
            Environment.CurrentDirectory=Directory.CreateDirectory(Path.Combine(folder,"destination")).FullName;
            var target=new MarkerLibrary();
            target.Create("DÉMONSTRATION",blue);target.Create("validation",blue);target.Create(longest,green);
            Check(StyleConflictPreference.Markers.Load()==MarkerAction.Copy,"copie initiale sans fichier de préférence");
            foreach(string invalidChoice in new[]{"","replace","Add","2","Replace+" ,"Replace"+new string(' ',32)}){
                Check(LocalPreference.Write(StyleConflictPreference.Markers.FileName,invalidChoice)&&
                    StyleConflictPreference.Markers.Load()==MarkerAction.Copy,"préférence invalide écartée sans remplacement");
            }
            foreach(var value in new[]{MarkerAction.Keep,MarkerAction.Replace,MarkerAction.Copy}){
                Check(StyleConflictPreference.Markers.Save(value)&&StyleConflictPreference.Markers.Load()==value,
                    "relecture de la préférence "+value);
                string unchanged=Fingerprint(LocalPreference.Folder);
                var preview=target.PreviewImport(file);
                Check(preview.Count(e=>e.Conflict&&e.Action==value)==2&&preview.Count(e=>e.Action==MarkerAction.Add)==1&&
                    preview.Single(e=>e.Name=="Démonstration").Skipped,"préférence limitée aux seuls conflits pour "+value);
                Check(Fingerprint(LocalPreference.Folder)==unchanged,"aucune écriture à la préparation de "+value);
            }
            string before=Fingerprint(LocalPreference.Folder);
            var proposed=target.PreviewImport(file);
            Check(proposed.Single(p=>p.Name=="Démonstration").Skipped&&proposed.Single(p=>p.Name=="Validation").Target=="Validation (3)",
                "doublon sans distinction de casse et nom réservé par un autre style du fichier");
            Check(proposed.Single(p=>p.Name==longest).Target.Length<=48,"suffixe sans couper une paire Unicode");
            Check(Fingerprint(LocalPreference.Folder)==before,"annulation sans modification de la bibliothèque");
            ExpectFailure(()=>target.Import(proposed),"lot incluant un doublon refusé sans écriture partielle");
            Check(Fingerprint(LocalPreference.Folder)==before,"bibliothèque intacte après refus");
            target.Import(proposed.Where(p=>!p.Skipped).ToArray());
            var reopened=new MarkerLibrary();
            Check(reopened.Names.Count()==6&&reopened.Get("Validation").Encode()==blue.Encode()&&
                reopened.Get("Validation (3)").Encode()==green.Encode(),"les deux styles en conflit coexistent après réouverture");
            Check(reopened.PreviewImport(file).All(p=>p.Skipped),"second import sans nouvelle copie");
            Check(StyleConflictPreference.Markers.Save(MarkerAction.Replace)&&reopened.PreviewImport(file).Count(p=>p.Action==MarkerAction.Replace)==2,
                "remplacement du style initial même si une copie numérotée existe");
            Check(StyleConflictPreference.Markers.Save(MarkerAction.Copy)&&reopened.PreviewImport(file).All(p=>p.Skipped),
                "retour à la copie sans multiplier les copies déjà disponibles");
            string exportedPair=Path.Combine(folder,"paire.cbstyles");
            MarkerLibrary.Export(exportedPair,new[]{new MarkerTransfer("Validation",green),new MarkerTransfer("Validation (3)",green)});
            Check(reopened.PreviewImport(exportedPair).All(p=>p.Skipped),
                "copie identique reconnue même si le fichier la contient sous son nom numéroté");
            Check(MarkerStyle.Preferred.Encode()==MarkerStyle.Standard.Encode()&&OpaqueColor.DefaultMask.ToArgb()==Color.Black.ToArgb(),
                "préférences du destinataire indépendantes de l’import");
            string copy=Path.Combine(folder,"retour.cbstyles");
            MarkerLibrary.Export(copy,reopened.ExportList());
            Check(reopened.PreviewImport(copy).All(p=>p.Skipped),"réexport de la bibliothèque fusionnée");
            string invalid=Path.Combine(folder,"invalide.cbstyles");
            before=Fingerprint(LocalPreference.Folder);
            foreach(string text in new[]{"","ClickBadge-Styles/1\t0\n",content.TrimEnd(),content.Replace("/1\t4","/2\t4"),
                 content.Replace("/1\t4","/1\t3"),content.Replace("Validation (2)","VALIDATION"),content.Replace("Validation (2)","Invalide\t"),
                 content.Replace(blue.Encode(),"invalide"),content.Replace("|160","|999"),new string('x',270000)}){
                File.WriteAllText(invalid,text);
                ExpectBadFrame(()=>reopened.PreviewImport(invalid),"fichier de styles non conforme refusé");
            }
            File.WriteAllBytes(invalid,new byte[]{0xff,0xff,0xff});
            bool failed=false;
            try{reopened.PreviewImport(invalid);}catch(ArgumentException){failed=true;}
            Check(failed&&Fingerprint(LocalPreference.Folder)==before,"UTF-8 invalide écarté et bibliothèque inchangée");
            var stale=new MarkerLibrary();
            reopened.Create("Autre fenêtre",green);
            ExpectFailure(()=>stale.Import(new[]{new MarkerTransfer("Autre",green)}),"protection contre une modification concurrente");
            Environment.CurrentDirectory=Directory.CreateDirectory(Path.Combine(folder,"conflits")).FullName;
            var mixed=new MarkerLibrary();
            mixed.Create("Démonstration",green);mixed.Create("validation",blue);mixed.Create(longest,green);
            var batch=mixed.PreviewImport(file);
            var keep=batch.Single(x=>x.Name=="Démonstration").Resolve(MarkerAction.Keep);
            var replace=batch.Single(x=>x.Name=="Validation").Resolve(MarkerAction.Replace);
            var both=batch.Single(x=>x.Name==longest).Resolve(MarkerAction.Copy);
            var add=batch.Single(x=>x.Name=="Validation (2)");
            Check(keep.Skipped&&replace.Target=="validation"&&both.Target!=longest&&add.Action==MarkerAction.Add,
                "décisions indépendantes et casse du nom local préservée");
            ExpectFailure(()=>add.Resolve(MarkerAction.Replace),"remplacement impossible pour un nom libre");
            before=Fingerprint(LocalPreference.Folder);
            ExpectFailure(()=>mixed.Import(new[]{replace,both,replace}),"double remplacement refusé");
            Check(Fingerprint(LocalPreference.Folder)==before,"aucune écriture en cas de lot incohérent");
            mixed.Import(new[]{keep,replace,both,add}.Where(x=>!x.Skipped).ToArray());
            var result=new MarkerLibrary();
            Check(result.Names.Count()==5&&result.Names.Contains("validation")&&result.Get("validation").Encode()==green.Encode()&&
                result.Get("Démonstration").Encode()==green.Encode()&&result.Get("Validation (2)").Encode()==blue.Encode(),
                "conservation, remplacement et ajout dans une seule opération persistante");
            Check(result.Get(longest).Encode()==green.Encode()&&result.Get(both.Target).Encode()==blue.Encode(),
                "copie distincte et conservation de l’original");
            var again=result.PreviewImport(file);
            var copied=again.Single(x=>x.Name==longest);
            Check(copied.Conflict&&copied.Skipped&&copied.Resolve(MarkerAction.Copy).Target!=both.Target,
                "copie reconnue au réimport et nouveau nom disponible sur demande");
            ExpectFailure(()=>again.Single(x=>x.Name=="Validation").Resolve(MarkerAction.Replace),"doublon identique protégé");
            var other=new MarkerLibrary();
            other.Update(longest,MarkerStyle.Standard);
            before=Fingerprint(LocalPreference.Folder);
            ExpectFailure(()=>result.Import(new[]{copied.Resolve(MarkerAction.Replace)}),"remplacement concurrent refusé");
            Check(Fingerprint(LocalPreference.Folder)==before,"la révision concurrente est préservée");
            ExpectFailure(()=>other.Import(new[]{copied.Resolve(MarkerAction.Replace)}),"aperçu périmé écarté après relecture");
        }finally{Environment.CurrentDirectory=original;}
    }
    static void UndoTests(string root){
        string original=Environment.CurrentDirectory;
        string folder=Directory.CreateDirectory(Path.Combine(root,"annulation")).FullName;
        var blue=new MarkerStyle(Color.SteelBlue,Color.Navy,Color.Gold,false,7,160);
        var green=new MarkerStyle(Color.Teal,Color.DarkGreen,Color.White,true,3,115);
        try{
            Environment.CurrentDirectory=folder;
            var library=new MarkerLibrary();
            Check(!library.CanUndo,"pas d’annulation avant le premier import");
            ExpectFailure(()=>library.UndoImport(),"absence de lot sans effet");
            library.Create("Guide",green);library.Create("Sélection",blue);library.Create("Autre",blue);
            var file=Path.Combine(folder,"lot.cbstyles");
            MarkerLibrary.Export(file,new[]{new MarkerTransfer("GUIDE",blue),new MarkerTransfer("Sélection",green),
                new MarkerTransfer("Nouveau",blue),new MarkerTransfer("Autre",blue)});
            var selected=library.PreviewImport(file).Where(x=>!x.Skipped).Select(x=>x.Name=="GUIDE"?x.Resolve(MarkerAction.Replace):x).ToArray();
            library.Import(selected);
            Check(library.CanUndo&&library.UndoPreview().Length==3&&library.UndoPreview().Count(x=>x.Conflict)==1,
                "annulation limitée à un remplacement, une copie et un ajout");
            library.Update("Autre",green);library.Create("Indépendant",green);
            library.Rename("Indépendant","Manuel");
            var reloaded=new MarkerLibrary();
            string before=Fingerprint(LocalPreference.Folder);
            Check(reloaded.CanUndo&&reloaded.PreviewImport(file).Length==4&&Fingerprint(LocalPreference.Folder)==before,
                "aperçu sans perte du dernier import");
            ExpectFailure(()=>reloaded.Import(selected),"lot invalide refusé après un import réussi");
            Check(reloaded.CanUndo&&Fingerprint(LocalPreference.Folder)==before,"historique intact après échec de validation");
            var blocked=new[]{new MarkerTransfer("Échec",green)};
            using(var locked=new FileStream(Path.Combine(LocalPreference.Folder,MarkerLibrary.FileName),FileMode.Open,FileAccess.Read,FileShare.Read))
                ExpectFailure(()=>reloaded.Import(blocked),"échec d’écriture du nouvel import");
            Check(Fingerprint(LocalPreference.Folder)==before&&new MarkerLibrary().CanUndo,"dernier import conservé après échec d’écriture");
            reloaded.UndoImport();
            var restored=new MarkerLibrary();
            Check(!restored.CanUndo&&restored.Names.Count()==4&&restored.Names.Contains("Guide")&&
                restored.Get("Guide").Encode()==green.Encode()&&restored.Get("Sélection").Encode()==blue.Encode()&&
                !restored.Names.Contains("Sélection (2)")&&!restored.Names.Contains("Nouveau"),"restauration exacte et suppression des ajouts");
            Check(restored.Get("Autre").Encode()==green.Encode()&&restored.Get("Manuel").Encode()==green.Encode(),
                "modifications indépendantes conservées");
            ExpectFailure(()=>reloaded.UndoImport(),"annulation unique");
            ExpectFailure(()=>library.UndoImport(),"fenêtre obsolète sans écrasement");
            restored.Import(new[]{new MarkerTransfer("Lot 1",blue)});
            restored.Import(new[]{new MarkerTransfer("Lot 2",green)});
            restored.UndoImport();
            Check(new MarkerLibrary().Names.Contains("Lot 1")&&!restored.Names.Contains("Lot 2")&&new MarkerLibrary().UndoCount==1,
                "lot précédent disponible après une annulation");
            restored=new MarkerLibrary();restored.UndoImport();
            Check(!restored.Names.Contains("Lot 1")&&!restored.CanUndo,"seconde annulation après réouverture");
            foreach(string operation in new[]{"renommer","modifier","supprimer"}){
                string name="Exemple "+operation;
                restored.Import(new[]{new MarkerTransfer(name,green)});
                if(operation=="renommer")restored.Rename(name,"Autre nom");
                else if(operation=="modifier")restored.Update(name,blue);
                else restored.Remove(name);
                Check(!restored.CanUndo&&!new MarkerLibrary().CanUndo,"protection des retouches après import pour "+operation);
            }
            restored.Import(new[]{new MarkerTransfer("Essai",blue)});
            string journal=Path.Combine(LocalPreference.Folder,MarkerLibrary.UndoFile);
            File.AppendAllText(journal,"invalide");
            Check(!new MarkerLibrary().CanUndo&&new MarkerLibrary().Names.Contains("Essai"),"historique illisible isolé de la bibliothèque");
            ExpectFailure(()=>restored.UndoImport(),"historique modifié après ouverture protégé");
            Environment.CurrentDirectory=Directory.CreateDirectory(Path.Combine(folder,"vierge")).FullName;
            var empty=new MarkerLibrary();
            empty.Import(new[]{new MarkerTransfer("Premier",blue)});
            string pending=File.ReadAllText(Path.Combine(LocalPreference.Folder,MarkerLibrary.UndoFile));
            empty.UndoImport();
            Check(!new MarkerLibrary().Names.Any()&&!new MarkerLibrary().CanUndo,"retour à une bibliothèque vide");
            File.WriteAllText(Path.Combine(LocalPreference.Folder,MarkerLibrary.UndoFile),pending);
            new MarkerLibrary().Create("Premier",blue);
            Check(!new MarkerLibrary().CanUndo,"un enregistrement interrompu ne peut pas cibler une création manuelle");
            Environment.CurrentDirectory=Directory.CreateDirectory(Path.Combine(folder,"bloque")).FullName;
            Directory.CreateDirectory(Path.Combine(LocalPreference.Folder,MarkerLibrary.UndoFile));
            var missing=new MarkerLibrary();
            ExpectFailure(()=>missing.Import(blocked),"écriture de l’historique impossible avant import");
            Check(!new MarkerLibrary().Names.Any(),"bibliothèque intacte sans historique inscriptible");
        }finally{Environment.CurrentDirectory=original;}
    }
    static void ImportReplacement(MarkerLibrary library,string name,MarkerStyle style){
        library.Import(new[]{new MarkerTransfer(name,style,name,library.Get(name),null,MarkerAction.Replace)});
    }
    static void HistoryTests(string root){
        string original=Environment.CurrentDirectory;
        string folder=Directory.CreateDirectory(Path.Combine(root,"historique")).FullName;
        var blue=new MarkerStyle(Color.SteelBlue,Color.Navy,Color.Gold,false,7,160);
        var green=new MarkerStyle(Color.Teal,Color.DarkGreen,Color.White,true,3,115);
        try{
            Environment.CurrentDirectory=folder;
            var book=new MarkerLibrary();
            book.Create("Guide",MarkerStyle.Standard);
            ImportReplacement(book,"Guide",blue);
            ImportReplacement(book,"Guide",green);
            var reloaded=new MarkerLibrary();
            Check(reloaded.UndoCount==2&&reloaded.UndoPreview()[0].Style.Encode()==blue.Encode()&&
                reloaded.UndoPreview(2).Single().Style.Encode()==MarkerStyle.Standard.Encode(),
                "deux remplacements du même style regroupés dans l’aperçu");
            reloaded.UndoImport();
            Check(new MarkerLibrary().Get("Guide").Encode()==blue.Encode()&&reloaded.UndoCount==1,"retour à la version intermédiaire");
            reloaded.UndoImport();
            Check(new MarkerLibrary().Get("Guide").Encode()==MarkerStyle.Standard.Encode()&&!reloaded.CanUndo,
                "retour au style initial après deux annulations");
            book=new MarkerLibrary();
            book.Import(new[]{new MarkerTransfer("@Repère",blue)});
            ImportReplacement(book,"@Repère",green);
            book.Import(new[]{new MarkerTransfer("Autre",blue)});
            string before=Fingerprint(LocalPreference.Folder);
            ExpectFailure(()=>book.UndoImport(0),"lot vide refusé");
            ExpectFailure(()=>book.UndoImport(4),"profondeur indisponible refusée");
            Check(new MarkerLibrary().UndoPreview(3).Length==2&&book.UndoPreview(3).All(e=>!e.Conflict)&&
                Fingerprint(LocalPreference.Folder)==before,"ajout puis remplacement comptés comme un seul retrait");
            using(var locked=new FileStream(Path.Combine(LocalPreference.Folder,MarkerLibrary.FileName),FileMode.Open,FileAccess.Read,FileShare.Read))
                ExpectFailure(()=>book.UndoImport(2),"échec d’écriture pendant une annulation groupée");
            Check(Fingerprint(LocalPreference.Folder)==before&&new MarkerLibrary().UndoCount==3,"historique préservé en cas de refus d’écriture");
            book.UndoImport(2);
            Check(book.UndoCount==1&&book.Get("@Repère").Encode()==blue.Encode()&&!book.Names.Contains("Autre"),
                "annulation groupée limitée aux deux imports récents");
            book.Import(new[]{new MarkerTransfer("Manuel",blue)});
            book.UndoImport(2);
            Check(!book.CanUndo&&book.Names.Single()=="Guide","nouvel import après annulation sans rétablissement des lots annulés");
            ImportReplacement(book,"Guide",blue);ImportReplacement(book,"Guide",MarkerStyle.Standard);
            Check(book.UndoPreview(2).Length==0&&book.UndoCount==2,"aucune fausse suppression après deux changements inverses");
            book.UndoImport(2);
            Check(!new MarkerLibrary().CanUndo&&book.Get("Guide").Encode()==MarkerStyle.Standard.Encode(),
                "annulation sans différence finale persistante");
            book.Import(new[]{new MarkerTransfer("Indépendant",green)});
            book.Import(new[]{new MarkerTransfer("Copie",blue)});
            book.Import(new[]{new MarkerTransfer("Copie",green,"Copie",blue,null,MarkerAction.Replace),
                new MarkerTransfer("Lié",blue)});
            book.Import(new[]{new MarkerTransfer("Plus récent",green)});
            book.Rename("Lié","Renommé");
            book=new MarkerLibrary();
            Check(book.UndoCount==2&&book.UndoPreview(2).Select(e=>e.Name).SequenceEqual(new[]{"Indépendant","Plus récent"}),
                "protection du lot retouché et des lots dépendants, conservation des imports indépendants");
            book.UndoImport(2);
            Check(book.Get("Renommé").Encode()==blue.Encode()&&book.Get("Copie").Encode()==green.Encode(),
                "aucun écrasement des choix manuels");
            for(int i=0;i<MarkerLibrary.HistoryLimit+1;i++)book.Import(new[]{new MarkerTransfer("Lot "+i,blue)});
            book=new MarkerLibrary();
            Check(book.UndoCount==MarkerLibrary.HistoryLimit,"limite de conservation après réouverture");
            book.UndoImport(book.UndoCount);
            Check(book.Names.Contains("Lot 0")&&!book.Names.Contains("Lot 1")&&!new MarkerLibrary().CanUndo,
                "le lot sorti de l’historique reste dans la bibliothèque");
            Environment.CurrentDirectory=Directory.CreateDirectory(Path.Combine(folder,"compat")).FullName;
            book=new MarkerLibrary();book.Create("Exemple",blue);
            string revision=File.ReadAllText(Path.Combine(LocalPreference.Folder,MarkerLibrary.FileName));
            string body="Exemple\t-";
            LocalPreference.Write(MarkerLibrary.UndoFile,"ClickBadge-Undo/1\t"+SourceLink.Token(revision+"\0"+body)+"\n"+body);
            book=new MarkerLibrary();
            Check(book.UndoCount==1&&book.HistoryLabel(0).Contains(I18n.T("Date inconnue")),"reprise de l’annulation sans horodatage");
            ImportReplacement(book,"Exemple",green);
            book=new MarkerLibrary();book.UndoImport(2);
            Check(!book.Names.Any()&&!book.CanUndo,"annulation groupée avec le lot repris");
        }finally{Environment.CurrentDirectory=original;}
    }
    static void LibraryTests(string root){
        string original=Environment.CurrentDirectory;
        string folder=Directory.CreateDirectory(Path.Combine(root,"styles")).FullName;
        try{
            Environment.CurrentDirectory=folder;
            var library=new MarkerLibrary();
            Check(!library.Names.Any(),"bibliothèque initialement vide");
            var auto=new MarkerStyle(Color.SteelBlue,Color.Gold,Color.HotPink,true,8,145);
            var custom=new MarkerStyle(Color.Green,Color.White,Color.DarkRed,false,3,115);
            string key=library.Create("  Démonstration  ",auto);
            library.Create("Validation",custom);
            var reopened=new MarkerLibrary();
            Check(key=="Démonstration"&&reopened.Get(key).Encode()==auto.Encode()&&reopened.Get("validation").Encode()==custom.Encode(),
                "styles nommés, accents, contraste automatique et couleur manuelle");
            foreach(string invalid in new[]{"   ","DÉMONSTRATION","De\u0301monstration","a\nb","a\tb",new string('x',49)}){
                bool refused=false;
                try{library.Create(invalid,custom);}catch(ArgumentException){refused=true;}
                Check(refused,"rejet des noms invalides ou en double");
            }
            bool collision=false;
            try{library.Rename(key,"VALIDATION");}catch(ArgumentException){collision=true;}
            Check(collision&&library.Get(key).Encode()==auto.Encode(),"renommage sans écrasement");
            var first=new CaptureSession(Sample(root,false));
            var keep=first.Rows.Select(r=>true).ToArray();
            var firstSaved=new CaptureSession(first.Apply(keep,true,true,null,null,null,reopened.Get(key)));
            string initial=Fingerprint(firstSaved.Folder);
            var second=new CaptureSession(Sample(root,false));
            var plan=second.Markers.Copy();
            foreach(int id in new[]{1,4,8})plan.Set(id,new MarkerLibrary().Get(key));
            var secondSaved=new CaptureSession(second.ApplyMarkers(keep,true,true,null,null,null,plan,true));
            Check(secondSaved.Markers.For(1).Encode()==firstSaved.Style.Encode()&&!secondSaved.Markers.Custom(2),
                "réutilisation sur une sélection d’une autre session");
            Check(!File.ReadAllText(Path.Combine(secondSaved.Folder,MarkerStyle.FileName)).Contains(key),
                "aucun nom de style dans les sessions");
            key=library.Rename(key,"Exemple");
            ExpectFailure(()=>reopened.Update("Validation",auto),"écriture concurrente détectée");
            library.Update(key,custom);
            Check(new MarkerLibrary().Get(key).Encode()==custom.Encode(),"mise à jour explicite du style");
            library.Remove(key);
            Check(new MarkerLibrary().Names.Single()=="Validation"&&Fingerprint(firstSaved.Folder)==initial&&
                new CaptureSession(secondSaved.Folder).Markers.Same(plan),"sessions inchangées après modification et suppression");
            foreach(var session in new[]{firstSaved,secondSaved})using(var check=session.Rows[0].Clean())
                Check(check.Click.HasValue,"repère autonome après suppression");
            Check(MarkerStyle.Preferred.Encode()==MarkerStyle.Standard.Encode()&&OpaqueColor.DefaultMask.ToArgb()==Color.Black.ToArgb(),
                "préférences de capture et masque indépendants de la bibliothèque");
            string path=Path.Combine(LocalPreference.Folder,MarkerLibrary.FileName);
            File.WriteAllText(path,"ClickBadge/1\nExemple\tinvalide\n");
            ExpectBadFrame(()=>new MarkerLibrary(),"style illisible refusé");
            ExpectFailure(()=>library.Remove("Validation"),"bibliothèque modifiée préservée");
            Check(File.ReadAllText(path).EndsWith("invalide\n"),"aucun écrasement d’une bibliothèque corrompue");
            File.WriteAllText(path,new string('X',256*1024+1));
            ExpectBadFrame(()=>new MarkerLibrary(),"taille de la bibliothèque bornée");
        }finally{Environment.CurrentDirectory=original;}
    }
    static void MarkerTests(string root){
        IndividualMarkers(root);
        var legacy=new CaptureSession(Sample(root,false));
        var style=new MarkerStyle(Color.SteelBlue,Color.Gold,Color.DarkBlue,true,7,150);
        Check(style.Ink==Color.Black&&MarkerStyle.Standard.Ink==Color.White,"contraste des numéros sur fond clair et sombre");
        Check(MarkerStyle.Decode("1|#000000|#000000|#FFFFFF|1|0|100")==null&&
            MarkerStyle.Decode(style.Encode()).Encode()==style.Encode(),"validation du style de session");
        Check(style.Save()&&MarkerStyle.Preferred.Encode()==style.Encode(),"préférences de repère");
        using(var old=legacy.Rows[0].Clean())Check(old.Click.HasValue,"lecture standard indépendante des préférences");
        var custom=new CaptureSession(Sample(root,false));
        Check(!custom.HasOtherFiles&&custom.Style.Encode()==style.Encode(),"style enregistré à la capture");
        Check(MarkerStyle.Standard.Save(),"restauration du style par défaut");
        using(var shot=custom.Rows[0].Clean())Check(shot.Image.Width==710,"réouverture du style personnalisé");
        var keep=custom.Rows.Select(r=>r.Number>1).ToArray();
        var copy=new CaptureSession(custom.Apply(keep,true,true,null));
        Check(copy.Rows[0].Number==1&&copy.Style.Encode()==style.Encode(),"renumérotation en conservant le style");
        foreach(var row in copy.Rows)using(var shot=row.Clean())Check(shot.Click==row.Click,"relecture des repères "+row.Number);
        var manual=new MarkerStyle(Color.Orange,Color.White,Color.DarkBlue,false,2,90);
        var changed=new CaptureSession(copy.Apply(copy.Rows.Select(r=>true).ToArray(),true,false,null,null,null,manual));
        Check(changed.Style.Ink.ToArgb()==Color.DarkBlue.ToArgb()&&new CaptureSession(copy.Backup).Style.Encode()==style.Encode(),
            "numéro manuel et sauvegarde des couleurs précédentes");
        using(var shot=changed.Rows[0].Clean())Check(!shot.Click.HasValue,"badge sans clic personnalisé");
        var restored=new CaptureSession(changed.Apply(changed.Rows.Select(r=>true).ToArray(),true,true,null,null,null,MarkerStyle.Standard));
        Check(!File.Exists(Path.Combine(restored.Folder,MarkerStyle.FileName)),"copie sans métadonnées avec les réglages standards");
        File.WriteAllText(Path.Combine(restored.Folder,MarkerStyle.FileName),"invalide");
        ExpectFailure(()=>new CaptureSession(restored.Folder),"fichier de style invalide refusé");
    }
    static void TestCommands(){
        var output=new StringWriter();
        string version=typeof(Program).Assembly.GetName().Version.ToString(3);
        Check(CommandLine.Execute(new[]{"-version"},output)==0&&output.ToString().Trim()=="ClickBadge "+version,"version de l’assemblage");
        output=new StringWriter();
        Check(CommandLine.Execute(new[]{"-HELP"},output)==0&&new[]{"-check","-version","-help","/b /wait"}.All(output.ToString().Contains),"aide en ligne de commande");
        output=new StringWriter();
        Check(CommandLine.Execute(new[]{"-inconnu"},output)==3&&!output.ToString().Contains("-inconnu"),"argument inconnu sans divulgation");
        Check(CommandLine.Execute(new[]{"-check","-help"},output)==3,"commutateurs incompatibles");
        var report=new CommandLine.Report(output);
        report.Probe("Disponible",true,()=>true,"aucune action");
        Check(report.Finish()==0&&!output.ToString().Contains("aucune action"),"diagnostic sans anomalie");
        report.Probe("Facultatif",false,()=>false,"action facultative");
        Check(report.Finish()==1&&output.ToString().Contains("action facultative"),"diagnostic avec avertissement");
        report.Probe("Obligatoire",true,()=>false,"action requise");
        report.Probe("Accès",false,()=>{throw new UnauthorizedAccessException("donnée privée");},"autre dossier");
        Check(report.Finish()==2&&output.ToString().Contains("action requise"),"priorité du prérequis obligatoire");
        report.Probe("Inattendu",false,()=>{throw new Exception("donnée privée");},"assistance");
        report.Probe("Suite",true,()=>true,"");
        Check(report.Finish()==3&&output.ToString().Contains("[OK] Suite")&&!output.ToString().Contains("donnée privée"),"poursuite après erreur sans détail privé");
        string root=Directory.CreateDirectory("demo-commandes").FullName;
        string folder=Path.Combine(root,"Captures");
        Check(CommandLine.CanStore(folder,true)&&!Directory.Exists(folder),"contrôle du dossier sans création");
        Check(CommandLine.CanStore(root,false)&&!CommandLine.ReadableGuide(root),"préférences accessibles et guide absent");
        string guide=Path.Combine(root,I18n.T("Guide.html"));
        File.WriteAllText(guide,"");
        Check(!CommandLine.ReadableGuide(root),"guide vide");
        File.WriteAllText(guide,"<html></html>");
        Check(CommandLine.ReadableGuide(root),"guide local accessible");
        try{CommandLine.CanStore(guide,false);Check(false,"fichier à la place du dossier");}
        catch(IOException){Check(true,"dossier invalide détecté");}
    }
    static void TextUndoTests(){
        string original=Environment.CurrentDirectory;
        string folder=Directory.CreateDirectory(Path.GetFullPath("demo-undo-text-"+Guid.NewGuid().ToString("N"))).FullName;
        try{
            Environment.CurrentDirectory=folder;
            var old=new NoteStyle(new TextNote{Text="Légende privée",Face=2,Size=23,Arrow=true,Ink=Color.Teal,Transparent=true,Border=false});
            var fresh=new NoteStyle(new TextNote{Face=4,Size=18,Ink=Color.White,Paper=Color.Navy});
            var book=new NoteLibrary();
            Check(!book.CanUndo,"pas d’annulation avant l’import de textes");
            ExpectFailure(()=>book.UndoImport(),"annulation de texte indisponible");
            book.Create("Conseil",old);book.Create("Copie",old);book.Create("Intact",old);
            var markers=new MarkerLibrary();
            markers.Import(new[]{new MarkerTransfer("Conseil",MarkerStyle.Standard)});
            string markerUndo=File.ReadAllText(Path.Combine(LocalPreference.Folder,MarkerLibrary.UndoFile));
            string file=Path.Combine(folder,"série.cbtextstyles");
            NoteLibrary.Export(file,new[]{new StyleTransfer<NoteStyle>("CONSEIL",fresh),new StyleTransfer<NoteStyle>("Copie",fresh),
                new StyleTransfer<NoteStyle>("Intact",old),new StyleTransfer<NoteStyle>("Nouveau",fresh),new StyleTransfer<NoteStyle>("Ignoré",old)});
            var changes=book.PreviewImport(file).Where(x=>!x.Skipped&&x.Name!="Ignoré")
                .Select(x=>x.Name=="CONSEIL"?x.Resolve(MarkerAction.Replace):x).ToArray();
            book.Import(changes);
            var preview=book.UndoPreview();
            Check(preview.Length==3&&preview.Single(e=>e.Conflict).Name=="Conseil"&&preview.Any(e=>e.Name=="Copie (2)")&&
                preview.Any(e=>e.Name=="Nouveau"),"aperçu limité aux changements validés");
            string backup=Path.Combine(LocalPreference.Folder,NoteLibrary.UndoFile);
            Check(!File.ReadAllText(backup).Contains("Légende privée"),"aucune légende dans les données d’annulation");
            book.Create("Autre",fresh);book.Rename("Autre","Manuel");book.Update("Intact",fresh);
            var current=new NoteLibrary();
            string before=Fingerprint(LocalPreference.Folder);
            ExpectFailure(()=>current.Import(changes),"lot incorrect sans perte de l’annulation des textes");
            using(var locked=new FileStream(Path.Combine(LocalPreference.Folder,NoteLibrary.FileName),FileMode.Open,FileAccess.Read,FileShare.Read)){
                ExpectFailure(()=>current.UndoImport(),"bibliothèque de textes verrouillée");
                ExpectFailure(()=>current.Import(new[]{new StyleTransfer<NoteStyle>("Échec",old)}),"échec du lot suivant");
            }
            Check(before==Fingerprint(LocalPreference.Folder)&&new NoteLibrary().CanUndo,"échec sans altération de la bibliothèque ni de l’annulation");
            current.UndoImport();
            var restored=new NoteLibrary();
            Check(!restored.CanUndo&&restored.Names.Count()==4&&restored.Get("Conseil").Encode()==old.Encode()&&
                restored.Get("Copie").Encode()==old.Encode()&&restored.Get("Manuel").Encode()==fresh.Encode()&&
                restored.Get("Intact").Encode()==fresh.Encode(),"rétablissement exact des textes et conservation des retouches indépendantes");
            Check(File.ReadAllText(backup)==""&&File.ReadAllText(Path.Combine(LocalPreference.Folder,MarkerLibrary.UndoFile))==markerUndo&&
                new MarkerLibrary().CanUndo,"historique des repères indépendant");
            ExpectFailure(()=>book.UndoImport(),"annulation de texte depuis une fenêtre obsolète refusée");
            ExpectFailure(()=>current.UndoImport(),"annulation de texte non répétable");
            restored.Import(new[]{new StyleTransfer<NoteStyle>("Premier",old)});
            restored.Import(new[]{new StyleTransfer<NoteStyle>("Second",old)});
            Check(new NoteLibrary().UndoCount==2&&restored.UndoPreview().Single().Name=="Second","dernier import de textes sélectionné par défaut");
            restored.UndoImport();
            restored=new NoteLibrary();
            Check(restored.UndoCount==1&&restored.Names.Contains("Premier")&&!restored.Names.Contains("Second"),"premier lot conservé et annulable");
            restored.UndoImport();
            Check(!new NoteLibrary().CanUndo&&!restored.Names.Contains("Premier"),"annulations successives après réouverture");
            restored.Import(new[]{new StyleTransfer<NoteStyle>("Premier",old)});
            restored.Import(new[]{new StyleTransfer<NoteStyle>("Premier",fresh,"Premier",old,null,MarkerAction.Replace)});
            restored.Import(new[]{new StyleTransfer<NoteStyle>("Conseil",fresh,"Conseil",old,null,MarkerAction.Replace)});
            restored=new NoteLibrary();
            Check(restored.UndoPreview(2).All(r=>r.Conflict&&r.Style.Encode()==old.Encode())&&restored.UndoPreview(2).Length==2,
                "deux remplacements rétablis dans la sélection partielle");
            var all=restored.UndoPreview(3);
            Check(all.Length==2&&!all.Single(r=>r.Name=="Premier").Conflict&&all.Single(r=>r.Name=="Conseil").Conflict,
                "suppression unique d’un ajout remplacé dans un lot suivant");
            ExpectFailure(()=>restored.UndoImport(4),"plage au-delà de l’historique refusée");
            ExpectFailure(()=>restored.UndoPreview(0),"plage de textes vide refusée");
            string keep=Fingerprint(LocalPreference.Folder);
            using(var locked=new FileStream(backup,FileMode.Open,FileAccess.Read,FileShare.Read))
                ExpectFailure(()=>restored.UndoImport(2),"refus d’écriture de l’historique des textes");
            Check(Fingerprint(LocalPreference.Folder)==keep&&new NoteLibrary().UndoCount==3,"aucune annulation partielle");
            restored.UndoImport(2);
            Check(new NoteLibrary().UndoCount==1&&restored.Get("Premier").Encode()==old.Encode()&&restored.Get("Conseil").Encode()==old.Encode(),
                "annulation groupée des deux remplacements");
            restored.UndoImport();
            restored.Import(new[]{new StyleTransfer<NoteStyle>("Conseil",fresh,"Conseil",old,null,MarkerAction.Replace)});
            restored.Import(new[]{new StyleTransfer<NoteStyle>("Conseil",old,"Conseil",fresh,null,MarkerAction.Replace)});
            Check(restored.UndoPreview(2).Length==0,"deux remplacements inverses sans changement visible");
            restored.UndoImport(2);
            Check(!new NoteLibrary().CanUndo&&restored.Get("Conseil").Encode()==old.Encode(),"seul l’historique change");
            restored.Import(new[]{new StyleTransfer<NoteStyle>("Autonome",old)});
            restored.Import(new[]{new StyleTransfer<NoteStyle>("Titre",old)});
            restored.Import(new[]{new StyleTransfer<NoteStyle>("Titre",fresh,"Titre",old,null,MarkerAction.Replace),
                new StyleTransfer<NoteStyle>("Corps",old)});
            restored.Import(new[]{new StyleTransfer<NoteStyle>("Récent",fresh)});
            restored.Update("Corps",fresh);
            restored=new NoteLibrary();
            Check(restored.UndoCount==2&&restored.UndoPreview(2).Select(r=>r.Name).SequenceEqual(new[]{"Autonome","Récent"}),
                "protection des lots liés et conservation des imports indépendants");
            restored.UndoImport(2);
            Check(restored.Get("Titre").Encode()==fresh.Encode()&&restored.Get("Corps").Encode()==fresh.Encode(),
                "retouche et lot lié préservés");
            for(int i=1;i<=21;i++)restored.Import(new[]{new StyleTransfer<NoteStyle>("Lot "+i,old)});
            restored=new NoteLibrary();
            Check(restored.UndoCount==20&&restored.HistoryLabel(0).Contains("Lot 21")&&restored.HistoryLabel(19).EndsWith("Lot 2"),
                "vingt imports horodatés du plus récent au plus ancien");
            ExpectFailure(()=>restored.UndoImport(21),"vingt-et-unième import hors historique");
            restored.UndoImport(20);
            Check(new NoteLibrary().Names.Where(k=>k.StartsWith("Lot ")).SequenceEqual(new[]{"Lot 1"})&&!new NoteLibrary().CanUndo,
                "annulation de vingt imports, premier ajout conservé");
            Check(File.ReadAllText(Path.Combine(LocalPreference.Folder,MarkerLibrary.UndoFile))==markerUndo,"historique des repères intact");
            foreach(string operation in new[]{"update","rename","delete"}){
                string name="Essai "+operation;
                restored.Import(new[]{new StyleTransfer<NoteStyle>(name,old)});
                if(operation=="update")restored.Update(name,fresh);
                if(operation=="rename")restored.Rename(name,"Nouveau nom");
                if(operation=="delete")restored.Remove(name);
                Check(!restored.CanUndo&&!new NoteLibrary().CanUndo,"retouche de texte protégée après "+operation);
            }
            restored.Import(new[]{new StyleTransfer<NoteStyle>("Exemple",old)});
            File.WriteAllText(backup,"invalide");
            ExpectFailure(()=>restored.UndoImport(),"données d’annulation modifiées après ouverture");
            Check(!new NoteLibrary().CanUndo&&new NoteLibrary().Get("Exemple").Encode()==old.Encode(),"annulation illisible isolée des styles");
            Environment.CurrentDirectory=Directory.CreateDirectory(Path.Combine(folder,"vide")).FullName;
            var empty=new NoteLibrary();
            empty.Import(new[]{new StyleTransfer<NoteStyle>("Ajout",fresh)});
            new NoteLibrary().UndoImport();
            Check(!new NoteLibrary().Names.Any()&&!new NoteLibrary().CanUndo,"retour à une bibliothèque de textes vide");
            Environment.CurrentDirectory=Directory.CreateDirectory(Path.Combine(folder,"bloqué")).FullName;
            Directory.CreateDirectory(Path.Combine(LocalPreference.Folder,NoteLibrary.UndoFile));
            ExpectFailure(()=>new NoteLibrary().Import(new[]{new StyleTransfer<NoteStyle>("Ajout",fresh)}),"import refusé sans enregistrement de l’annulation");
            Check(!new NoteLibrary().Names.Any(),"aucun ajout partiel en cas de refus d’écriture");
        }finally{Environment.CurrentDirectory=original;}
    }
    static void TextExchangeTests(){
        string original=Environment.CurrentDirectory;
        string folder=Directory.CreateDirectory(Path.GetFullPath("demo-partage-texte-"+Guid.NewGuid().ToString("N"))).FullName;
        try{
            Environment.CurrentDirectory=folder;
            var sender=new NoteLibrary();
            var n=new TextNote{Text="Légende privée",Face=2,Size=28,Ink=Color.SteelBlue,Paper=Color.Ivory,
                Transparent=true,Arrow=true,Border=false,Position=new Point(123,456),Tip=new Point(255,773)};
            var style=new NoteStyle(n);
            var plain=new NoteStyle(new TextNote());
            sender.Create("Légende",style);sender.Create("Guide",plain);sender.Create("Privé",plain);
            var chosen=sender.ExportList().Where(e=>e.Name!="Privé").ToArray();
            string file=Path.Combine(folder,"test.cbtextstyles");
            NoteLibrary.Export(file,chosen);
            string data=File.ReadAllText(file);
            Check(data=="ClickBadge-TextStyles/1\t2\nGuide\t"+plain.Encode()+"\nLégende\t"+style.Encode()+"\n",
                "uniquement noms et mise en forme des styles cochés");
            ExpectFailure(()=>NoteLibrary.Export(file,chosen),"fichier existant protégé");
            ExpectFailure(()=>NoteLibrary.Export(file,new StyleTransfer<NoteStyle>[0]),"export de texte vide refusé");
            ExpectBadFrame(()=>NoteLibrary.Export(file+".cbstyles",chosen),"extension réservée aux repères");
            Check(File.ReadAllText(file)==data&&!Directory.GetFiles(folder,"*.tmp").Any(),"export existant intact et propre");
            Environment.CurrentDirectory=Directory.CreateDirectory(Path.Combine(folder,"cible")).FullName;
            var recipient=new NoteLibrary();
            var incoming=recipient.PreviewImport(file);
            Check(incoming.Length==2&&incoming.All(x=>x.Action==MarkerAction.Add)&&!recipient.Names.Any(),"aperçu sans écriture");
            recipient.Import(incoming.Where(x=>x.Name=="Guide").ToArray());
            recipient.Create("LÉGENDE",plain);
            var textPreference=StyleConflictPreference.Text;
            Check(textPreference.Load()==MarkerAction.Copy,"copie initiale des textes en l’absence de préférence");
            foreach(string invalid in new[]{"","replace","Add","2","Replace+",new string('x',32)})
                Check(LocalPreference.Write(textPreference.FileName,invalid)&&textPreference.Load()==MarkerAction.Copy,
                    "préférence des textes invalide écartée");
            Check(StyleConflictPreference.Markers.Save(MarkerAction.Keep),"préférence indépendante des repères");
            foreach(var value in new[]{MarkerAction.Keep,MarkerAction.Replace,MarkerAction.Copy}){
                Check(textPreference.Save(value)&&textPreference.Load()==value&&StyleConflictPreference.Markers.Load()==MarkerAction.Keep,
                    "actions des deux bibliothèques indépendantes");
                var beforePreview=Fingerprint(LocalPreference.Folder);
                var preview=recipient.PreviewImport(file);
                Check(preview[0].Skipped&&!preview[0].Conflict&&preview[1].Conflict&&preview[1].Action==value&&
                    Fingerprint(LocalPreference.Folder)==beforePreview,"préférence limitée aux conflits de textes sans écriture");
            }
            var draft=recipient.PreviewImport(file);
            Check(draft[0].Skipped&&!draft[0].Conflict&&draft[1].Conflict&&draft[1].Target=="Légende (2)","doublon ignoré et conflit insensible à la casse");
            var stale=new NoteLibrary();
            recipient.Import(new[]{draft[1]});
            Check(recipient.Get("Légende").Encode()==plain.Encode()&&new NoteLibrary().Get("Légende (2)").Encode()==style.Encode(),
                "copie persistante et original inchangé");
            Check(recipient.PreviewImport(file).All(x=>x.Skipped),"second import sans doublon");
            ExpectFailure(()=>stale.Import(new[]{draft[1]}),"concurrence détectée");
            recipient.Import(new[]{draft[1].Resolve(MarkerAction.Replace)});
            Check(new NoteLibrary().Get("Légende").Encode()==style.Encode(),"remplacement explicite");
            ExpectFailure(()=>recipient.Import(new[]{draft[1].Resolve(MarkerAction.Replace)}),"remplacement périmé refusé");
            var before=StyleFiles.Read(NoteLibrary.FileName);
            string broken="test.cbtextstyles";
            foreach(string invalid in new[]{data.TrimEnd(),data.Replace("/1\t","/2\t"),data.Replace("\t2\n","\t1\n"),
                data.Replace("Légende","GUIDE"),data.Replace("Calibri","Unknown"),data.Replace("|28|","|73|"),data.Replace("|0|1|1","|0|1|X"),
                data.Replace("#","!"),data.Replace("Légende"," Légende"),data+"extra\n",new string('x',StyleFiles.MaxBytes+129)}){
                File.WriteAllText(broken,invalid);
                ExpectBadFrame(()=>recipient.PreviewImport(broken),"fichier incomplet ou non conforme refusé");
            }
            File.WriteAllBytes(broken,new byte[]{255,255,10});
            bool rejected=false;
            try{recipient.PreviewImport(broken);}catch(System.Text.DecoderFallbackException){rejected=true;}
            Check(rejected,"UTF-8 strict");
            MarkerLibrary.Export("repere.cbstyles",new[]{new MarkerTransfer("Guide",MarkerStyle.Standard)});
            File.Copy("repere.cbstyles",broken,true);
            ExpectBadFrame(()=>recipient.PreviewImport(broken),"fichier de repères renommé refusé");
            Check(before==StyleFiles.Read(NoteLibrary.FileName)&&!new MarkerLibrary().Names.Any(),"bibliothèques intactes après erreurs");
        }finally{Environment.CurrentDirectory=original;}
    }
    static void ConfirmTextUndo(NoteWindow editor,bool confirm){
        using(var timer=new System.Windows.Forms.Timer{Interval=300}){
            Exception error=null;
            bool fired=false;
            timer.Tick+=async(sender,e)=>{
                var dialog=Application.OpenForms.OfType<StyleExchangeWindow<NoteStyle>>().FirstOrDefault();
                if(dialog==null)return;
                timer.Stop();fired=true;
                try{
                    var grid=Field<DataGridView>(dialog,"grid");
                    var history=Field<ComboBox>(dialog,"history");
                    var action=Field<Button>(dialog,"accept");
                    Check(history.Items.Count==3&&history.SelectedIndex==0&&grid.Rows.Count==1&&action.Text==I18n.T("Annuler cet import"),
                        "un seul import proposé par défaut parmi trois");
                    history.SelectedIndex=1;
                    Check(grid.Rows.Count==2&&action.Text==String.Format(I18n.T("Annuler {0} imports"),2),"aperçu de deux imports de textes");
                    history.SelectedIndex=2;
                    await Task.Delay(150);
                    Check(action.Text==String.Format(I18n.T("Annuler {0} imports"),3),"confirmation de trois imports de textes");
                    Check(grid.ReadOnly&&grid.Rows.Count==3&&grid.Rows.Cast<DataGridViewRow>().Count(r=>r.Cells[3].Value.ToString()==I18n.T("Restaurer"))==1,
                        "liste des remplacements et suppressions de textes en lecture seule");
                    Check(dialog.AcceptButton==dialog.CancelButton&&Field<PictureBox>(dialog,"localPreview").Visible&&
                        Field<PictureBox>(dialog,"preview").Visible,"retour proposé par défaut et comparaison des textes");
                    if(confirm){
                        using(var image=await new Source(Target.Demo(dialog.Handle),false).Take(true,null,false))
                            image.Image.Save("texte-annulation.png",ImageFormat.Png);
                        Field<Button>(dialog,"accept").PerformClick();
                    }else ((Button)dialog.CancelButton).PerformClick();
                }catch(Exception ex){error=ex;dialog.Close();}
            };
            timer.Start();Field<ToolStripMenuItem>(editor,"undoImport").PerformClick();timer.Stop();
            if(error!=null)throw error;
            Check(fired,"aperçu d’annulation depuis le menu des styles de texte");
        }
    }
    static async Task TextUndoVisual(Form parent){
        string tip=UiSample.In("Conseil","Tip","Consejo","Tipp","Sugestão");
        string title=UiSample.In("Titre","Title","Título","Titel","Título");
        string step=UiSample.In("Étape","Step","Paso","Schritt","Passo");
        var old=new NoteStyle(new TextNote{Ink=Color.FromArgb(0,82,83),Paper=Color.FromArgb(213,250,242),Arrow=true,Size=22});
        var fresh=new NoteStyle(new TextNote{Face=4,Size=26,Ink=Color.White,Paper=Color.FromArgb(21,69,127),Border=false});
        var book=new NoteLibrary();
        book.Create(tip,old);book.Create(title,old);
        var demo=new CaptureSession(Sample(Path.GetFullPath("demo-texte-"+Guid.NewGuid().ToString("N")),false));
        var n=new TextNote{Text="Guide",Position=new Point(16,25),Tip=new Point(235,132)};
        using(var shot=demo.Rows[0].Clean())
        using(var empty=new NoteWindow(shot,new[]{n})){
            empty.Show(parent);await Task.Delay(150);
            Check(!Field<ToolStripMenuItem>(empty,"undoImport").Enabled,"commande indisponible avant un import");
            empty.Close();
        }
        NoteLibrary.Export("exemple.cbtextstyles",new[]{new StyleTransfer<NoteStyle>(tip,fresh),new StyleTransfer<NoteStyle>(title,fresh),
            new StyleTransfer<NoteStyle>(step,new NoteStyle(new TextNote()))});
        foreach(string name in new[]{step,title,tip}){
            var entry=book.PreviewImport("exemple.cbtextstyles").Single(x=>x.Name==name);
            book.Import(new[]{name==tip?entry.Resolve(MarkerAction.Replace):entry});
        }
        using(var shot=demo.Rows[0].Clean())
        using(var editor=new NoteWindow(shot,new[]{n,n.Move(10,70)})){
            editor.Show(parent);await Task.Delay(230);
            var menu=Field<ToolStripMenuItem>(editor,"undoImport");
            Check(menu.Enabled&&menu.Owner==Field<ContextMenuStrip>(editor,"menu"),"annulation proposée dans Gérer après réouverture");
            var list=Field<ComboBox>(editor,"presets");
            var selection=Field<ComboBox>(editor,"selection");
            list.SelectedItem=tip;selection.SelectedIndex=1;list.SelectedItem=title+" (2)";
            string before=StyleFiles.Read(NoteLibrary.FileName);
            string beforeUndo=File.ReadAllText(Path.Combine(LocalPreference.Folder,NoteLibrary.UndoFile));
            var draft=editor.Result.Select(x=>x.Encode()).ToArray();
            ConfirmTextUndo(editor,false);
            Check(menu.Enabled&&before==StyleFiles.Read(NoteLibrary.FileName)&&
                beforeUndo==File.ReadAllText(Path.Combine(LocalPreference.Folder,NoteLibrary.UndoFile)),
                "retour sans modification de la bibliothèque de textes");
            ConfirmTextUndo(editor,true);
            Check(!menu.Enabled&&list.Items.Count==3&&list.SelectedIndex==0,"liste rafraîchie et sélection supprimée détachée");
            Check(draft.SequenceEqual(editor.Result.Select(x=>x.Encode())),"légendes en cours préservées");
            selection.SelectedIndex=0;
            Check(list.SelectedItem.ToString()==tip&&Field<ToolStripMenuItem>(editor,"updateStyle").Enabled,
                "réglages préservés sur la légende utilisant un style restauré");
            Check(new NoteLibrary().Get(tip).Encode()==old.Encode()&&!new NoteLibrary().CanUndo,"style restauré sur disque");
            editor.Close();
        }
    }
    static async Task TextExchangeVisual(Form parent){
        string original=Environment.CurrentDirectory;
        string root=Directory.CreateDirectory(Path.GetFullPath("demo-partage-"+Guid.NewGuid().ToString("N"))).FullName;
        string file=Path.Combine(root,"styles.cbtextstyles");
        string tip=UiSample.In("Conseil","Tip","Consejo","Tipp","Sugestão");
        string title=UiSample.In("Titre","Title","Título","Titel","Título");
        string step=UiSample.In("Étape","Step","Paso","Schritt","Passo");
        string other=UiSample.In("Brouillon","Draft","Borrador","Entwurf","Rascunho");
        var teal=new NoteStyle(new TextNote{Face=0,Size=22,Ink=Color.FromArgb(0,82,83),Paper=Color.FromArgb(213,250,242),Arrow=true});
        var blue=new NoteStyle(new TextNote{Face=4,Size=26,Ink=Color.White,Paper=Color.FromArgb(21,69,127),Border=false});
        var plain=new NoteStyle(new TextNote());
        try{
            Environment.CurrentDirectory=Directory.CreateDirectory(Path.Combine(root,"source")).FullName;
            var sender=new NoteLibrary();
            sender.Create(tip,teal);sender.Create(title,blue);sender.Create(step,plain);sender.Create(other,plain);
            using(var export=new StyleExchangeWindow<NoteStyle>(sender,sender.ExportList(),false,tip)){
                export.Show(parent);await Task.Delay(280);
                Check(export.Selection().Single().Name==tip,"présélection du style courant");
                export.SelectStyles(false);
                Check(!Field<Button>(export,"accept").Enabled,"aucun export sans sélection");
                export.SelectStyles(true);
                var grid=Field<DataGridView>(export,"grid");
                grid.Rows[Array.IndexOf(sender.Names.ToArray(),other)].Cells[0].Value=false;
                Check(export.Count==3,"export sélectif");
                await Task.Delay(220);
                using(var image=await new Source(Target.Demo(export.Handle),false).Take(true,null,false))
                    image.Image.Save(Path.Combine(original,"texte-export.png"),ImageFormat.Png);
                NoteLibrary.Export(file,export.Selection());export.Close();
            }
            Environment.CurrentDirectory=Directory.CreateDirectory(Path.Combine(root,"cible")).FullName;
            using(var shot=new CaptureSession(Sample(Path.Combine(root,Guid.NewGuid().ToString("N")),false)).Rows[0].Clean())
            using(var editor=new NoteWindow(shot,new TextNote[0])){
                editor.Show(parent);await Task.Delay(200);
                var menu=Field<ContextMenuStrip>(editor,"menu");
                Check(Field<Button>(editor,"manage").Enabled&&menu.Items[5].Enabled&&!menu.Items[4].Enabled&&!menu.Items[2].Enabled,
                    "import accessible avec bibliothèque vide");
                Field<Button>(editor,"remove").PerformClick();
                Check(Field<Button>(editor,"manage").Enabled&&menu.Items[5].Enabled&&!menu.Items[0].Enabled,"import sans annotation");
                editor.Close();
            }
            var book=new NoteLibrary();
            Check(StyleConflictPreference.Text.Save(MarkerAction.Keep),"préférence de conservation du texte");
            book.Create(tip,plain);book.Create(step,plain);
            using(var keep=new StyleExchangeWindow<NoteStyle>(book,book.PreviewImport(file),true)){
                keep.Show(parent);await Task.Delay(180);
                Check(keep.Selection().Single().Name==title,"conserver laisse le nouveau style coché et ignore le doublon");
                keep.Close();
            }
            StyleConflictPreference.Text.Save(MarkerAction.Copy);
            var rows=book.PreviewImport(file);
            int i=Array.FindIndex(rows,r=>r.Name==tip);
            using(var dialog=new StyleExchangeWindow<NoteStyle>(book,rows,true)){
                dialog.Show(parent);await Task.Delay(320);
                var grid=Field<DataGridView>(dialog,"grid");
                grid.CurrentCell=grid.Rows[i].Cells[1];
                Check(dialog.Count==2&&Field<PictureBox>(dialog,"localPreview").Visible&&Field<PictureBox>(dialog,"preview").Visible,"comparaison des textes");
                ChooseImport(grid,i,I18n.T("Conserver"));
                Check(dialog.Selection().Single().Name==title,"conservation locale");
                ChooseImport(grid,i,I18n.T("Remplacer"));
                Check(Field<Button>(dialog,"accept").Text.Contains("(1)"),"remplacement signalé");
                ChooseImport(grid,i,I18n.T("Créer une copie"));
                grid.CurrentCell=grid.Rows[i].Cells[1];await Task.Delay(250);
                using(var image=await new Source(Target.Demo(dialog.Handle),false).Take(true,null,false))
                    image.Image.Save(Path.Combine(original,"texte-import.png"),ImageFormat.Png);
                Field<Button>(dialog,"accept").PerformClick();
                Check(dialog.DialogResult==DialogResult.OK&&new NoteLibrary().Get(tip+" (2)").Encode()==teal.Encode(),"copie enregistrée");
            }
            var note=new TextNote{Text="Guide",Position=new Point(16,25),Tip=new Point(235,132)};
            using(var shot=new CaptureSession(Sample(Path.Combine(root,Guid.NewGuid().ToString("N")),false)).Rows[0].Clean())
            using(var editor=new NoteWindow(shot,new[]{note})){
                editor.Show(parent);await Task.Delay(160);
                var presets=Field<ComboBox>(editor,"presets");
                Check(editor.Result[0].Encode()==note.Encode()&&presets.Items.Count==5,"styles disponibles sans modifier la légende");
                presets.SelectedIndex=presets.Items.IndexOf(tip+" (2)");
                Check(new NoteStyle(editor.Result[0]).Encode()==teal.Encode()&&editor.Result[0].Text==note.Text,"style importé applicable");
                bool shown=false;
                using(var timer=new System.Windows.Forms.Timer{Interval=150}){
                    timer.Tick+=(s,e)=>{
                        var window=Application.OpenForms.OfType<StyleExchangeWindow<NoteStyle>>().FirstOrDefault();
                        if(window==null)return;
                        timer.Stop();
                        shown=window.Selection().Single().Name==tip+" (2)";
                        ((Button)window.CancelButton).PerformClick();
                    };
                    timer.Start();
                    Field<ContextMenuStrip>(editor,"menu").Items[4].PerformClick();
                }
                Check(shown&&new NoteStyle(editor.Result[0]).Encode()==teal.Encode(),"annulation depuis le menu sans effet");
                editor.Close();
            }
            book.Update(title,plain);
            StyleConflictPreference.Markers.Save(MarkerAction.Replace);
            using(var dialog=new StyleExchangeWindow<NoteStyle>(book,book.PreviewImport(file),true)){
                dialog.Show(parent);await Task.Delay(180);
                Check(dialog.Selection().Single().Action==MarkerAction.Copy,"préférence des repères sans effet sur les textes");
                var menu=Field<ContextMenuStrip>(dialog,"conflictMenu");
                menu.Items[1].PerformClick();
                Check(dialog.Selection().Count(x=>x.Action==MarkerAction.Replace)==2,"remplacement collectif");
                ChooseImport(Field<DataGridView>(dialog,"grid"),i,I18n.T("Conserver"));
                Check(dialog.Selection().Single().Name==title,"exception individuelle au choix collectif");
                ((Button)dialog.CancelButton).PerformClick();
                Check(new NoteLibrary().Get(title).Encode()==plain.Encode(),"import annulé sans écriture");
            }
            StyleConflictPreference.Text.Save(MarkerAction.Replace);
            using(var dialog=new StyleExchangeWindow<NoteStyle>(book,book.PreviewImport(file),true)){
                dialog.Show(parent);await Task.Delay(180);
                Check(dialog.Count==2&&Field<Button>(dialog,"accept").Text.Contains("(2)")&&
                    new NoteLibrary().Get(title).Encode()==plain.Encode(),"remplacements de texte annoncés avant confirmation");
                Field<ContextMenuStrip>(dialog,"conflictMenu").Items[0].PerformClick();
                Check(!Field<Button>(dialog,"accept").Enabled,"conservation collective temporaire");
                ChooseImport(Field<DataGridView>(dialog,"grid"),i,I18n.T("Créer une copie"));
                Check(dialog.Selection().Single().Action==MarkerAction.Copy,"exception de copie temporaire");
                ((Button)dialog.CancelButton).PerformClick();
                Check(book.PreviewImport(file).Count(e=>e.Action==MarkerAction.Replace)==2&&
                    new NoteLibrary().Get(title).Encode()==plain.Encode(),"préférence retrouvée après annulation des choix ponctuels");
            }
        }finally{Environment.CurrentDirectory=original;}
    }
    static void NoteStyleTests(){
        string home=Environment.CurrentDirectory;
        string folder=Path.GetFullPath("demo-style-texte-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        try{
            Environment.CurrentDirectory=folder;
            var library=new NoteLibrary();
            Check(!library.Names.Any(),"bibliothèque de textes facultative");
            var n=new TextNote{Text="Légende privée",Face=2,Size=28,Ink=Color.SteelBlue,Paper=Color.Ivory,
                Transparent=true,Arrow=true,Border=false,Position=new Point(123,456),Tip=new Point(255,773)};
            var style=new NoteStyle(n);
            string key=library.Create("  Légende  ",style);
            var path=Path.Combine(LocalPreference.Folder,NoteLibrary.FileName);
            string data=File.ReadAllText(path);
            Check(key=="Légende"&&!data.Contains(n.Text)&&!data.Contains("773")&&!data.Contains("456"),"aucun texte ni coordonnée dans le style");
            var markers=new MarkerLibrary();
            markers.Create(key,MarkerStyle.Standard);
            Check(new MarkerLibrary().Names.Single()==key,"même nom possible dans les deux bibliothèques");
            foreach(string invalid in new[]{"","légende","Le\u0301gende","abc\nx","abc\tx",new string('x',49)}){
                bool refused=false;
                try{library.Create(invalid,style);}catch(ArgumentException){refused=true;}
                Check(refused&&File.ReadAllText(path)==data,"nom invalide ou en double refusé");
            }
            var stale=new NoteLibrary();
            var reopened=new NoteLibrary();
            var target=new TextNote{Text="Cible",Position=new Point(16,25),Tip=new Point(235,132)};
            reopened.Get("LÉGENDE").Apply(target);
            Check(target.Text=="Cible"&&target.Position==new Point(16,25)&&target.Tip==new Point(235,132),"texte et points de la cible inchangés");
            Check(new NoteStyle(target).Encode()==style.Encode(),"police, taille, couleurs, transparence, bordure et flèche restaurées");
            var different=new NoteStyle(new TextNote());
            reopened.Update(key,different);
            ExpectFailure(()=>stale.Remove(key),"mise à jour concurrente protégée");
            Check(new NoteLibrary().Get(key).Encode()==different.Encode()&&target.Size==28,"mise à jour sans effet rétroactif");
            var renamed=reopened.Rename(key,"Titre");
            Check(new NoteLibrary().Names.Single()=="Titre","renommage persistant");
            reopened.Remove(renamed);
            Check(!new NoteLibrary().Names.Any()&&new MarkerLibrary().Names.Single()==key,"suppression indépendante");
            var session=new CaptureSession(Sample(Path.Combine(folder,"session"),false));
            session.Rows[0].Notes.Add(target);
            var saved=new CaptureSession(session.Apply(session.Rows.Select(r=>true).ToArray(),true,true,null));
            Check(saved.Rows[0].Notes.Single().Encode()==target.Encode()&&!File.Exists(Path.Combine(saved.Folder,NoteLibrary.FileName)),
                "session autonome après suppression du style");
            var note=saved.Rows[0].Notes[0];
            var hidden=new NoteStyle(new TextNote{Size=16,Arrow=false});
            hidden.Apply(note);
            var keep=saved.Rows.Select(r=>r.Number==1).ToArray();
            var again=new CaptureSession(saved.Apply(keep,true,true,null));
            var restored=again.Rows[0].Notes.Single();
            Check(!restored.Arrow&&restored.Tip==target.Tip,"cible de flèche masquée conservée à la réouverture");
            style.Apply(restored);
            Check(restored.Arrow&&restored.Tip==target.Tip,"réactivation sans déplacement de la cible");
            note.Tip=new Point(690,394);
            var frames=new CropPlan[keep.Length];
            frames[0]=new CropPlan(new Size(710,405),new Rectangle(10,10,660,350),false);
            var cropped=new CaptureSession(saved.Apply(keep,true,true,null,frames));
            Check(cropped.Rows[0].Notes.Single().Tip==Point.Empty,"cible masquée hors cadre écartée");
            foreach(var bad in new[]{data.Replace("Calibri","Unknown"),data.Replace("|28|","|73|"),data.Replace("#","!"),data.Replace("|0|1|1","|0|1|8"),"invalide"}){
                File.WriteAllText(path,bad);
                ExpectBadFrame(()=>new NoteLibrary(),"format de bibliothèque incorrect refusé");
                Check(File.ReadAllText(path)==bad,"bibliothèque invalide intacte");
            }
        }finally{Environment.CurrentDirectory=home;}
    }
    static async Task StyleNoteVisual(Form parent){
        string name=UiSample.In("Conseil","Tip","Consejo","Tipp","Sugestão");
        var s=new CaptureSession(Sample(Path.GetFullPath("demo-styles-ui-"+Guid.NewGuid().ToString("N")),false));
        var n=new TextNote{Position=new Point(340,76),Tip=new Point(473,186),Text="Guide",Face=1,Size=20,
            Ink=Color.FromArgb(0,82,83),Paper=Color.FromArgb(213,250,242),Arrow=true};
        using(var shot=s.Rows[0].Clean())
        using(var dialog=new NoteWindow(shot,new[]{n})){
            dialog.Show(parent);await Task.Delay(260);
            var save=Field<Button>(dialog,"saveAs");
            var value=Field<TextBox>(dialog,"styleName");
            save.PerformClick();
            Check(value.Visible&&!save.Enabled&&!Field<Button>(dialog,"ok").Enabled,"nom vide et validation de la session bloqués");
            value.Text=name;save.PerformClick();
            Check(new NoteLibrary().Get(name).Encode()==new NoteStyle(n).Encode(),"enregistrement par l’éditeur");
            var menu=Field<ContextMenuStrip>(dialog,"menu");
            menu.Items[1].PerformClick();
            value.Text=name+" 2";save.PerformClick();
            Check(new NoteLibrary().Names.Single()==name+" 2","renommage par le menu");
            menu.Items[1].PerformClick();value.Text=name;save.PerformClick();
            save.PerformClick();value.Text="Essai";Field<Button>(dialog,"manage").PerformClick();
            Check(new NoteLibrary().Names.Single()==name,"annulation de la saisie sans écriture");
            dialog.Close();
        }
        var other=new CaptureSession(Sample(Path.GetFullPath("demo-autre-session-"+Guid.NewGuid().ToString("N")),false));
        var label=new TextNote{Position=new Point(326,82),Tip=new Point(486,186),
            Text=UiSample.In("Choisir la langue","Choose a language","Elegir el idioma","Sprache wählen","Escolher o idioma")};
        var second=new TextNote{Text=I18n.T("Enregistrer"),Position=new Point(352,272),Tip=new Point(262,303),Arrow=true};
        using(var shot=other.Rows[0].Clean())
        using(var dialog=new NoteWindow(shot,new[]{label,second})){
            CaptureRow.Draw(shot.Image,shot.Click,1,true);
            dialog.Show(parent);await Task.Delay(300);
            var list=Field<ComboBox>(dialog,"presets");
            var selector=Field<ComboBox>(dialog,"selection");
            list.SelectedIndex=1;
            var current=dialog.Result[0];
            Check(new NoteStyle(current).Encode()==new NoteStyle(n).Encode()&&current.Text==label.Text&&
                current.Tip==label.Tip&&current.Position==label.Position,"réutilisation sur une autre session");
            Check(dialog.Result[1].Encode()==second.Encode()&&label.Face==0,"autres légendes et données d’origine préservées");
            selector.SelectedIndex=1;
            Check(list.SelectedIndex==0,"sélection de style propre à la légende");
            selector.SelectedIndex=0;
            Check(list.SelectedIndex==1&&current.Face==1,"choix retrouvé après changement de légende");
            await Task.Delay(250);
            using(var image=await new Source(Target.Demo(dialog.Handle),false).Take(true,null,false))image.Image.Save("style-texte.png",ImageFormat.Png);
            Field<NumericUpDown>(dialog,"size").Value=32;
            Check(Field<ToolStripMenuItem>(dialog,"updateStyle").Enabled&&new NoteLibrary().Get(name).Encode()==new NoteStyle(n).Encode(),
                "aucune mise à jour implicite");
            list.SelectedIndex=0;
            Check(current.Encode()==label.Encode(),"retour aux réglages de la légende à l’ouverture");
            dialog.ClientSize=dialog.MinimumSize;await Task.Delay(180);
            Check(list.Width>100&&Field<Button>(dialog,"manage").Right<=list.Parent.ClientSize.Width,"sélecteur de styles accessible à la taille minimale");
            dialog.Close();
        }
        File.WriteAllText(Path.Combine(LocalPreference.Folder,NoteLibrary.FileName),"invalide");
        using(var shot=s.Rows[0].Clean())
        using(var dialog=new NoteWindow(shot,new[]{n})){
            dialog.Show(parent);await Task.Delay(150);
            Check(!Field<Button>(dialog,"saveAs").Enabled&&Field<Button>(dialog,"ok").Enabled,"édition disponible malgré une bibliothèque illisible");
            dialog.Close();
        }
    }
    static void NoteTests(){
        string folder=Sample(Path.GetFullPath("demo-notes-"+Guid.NewGuid().ToString("N")),false);
        var s=new CaptureSession(folder);
        var before=Fingerprint(folder);
        var keep=s.Rows.Select((r,i)=>i>0&&i<5).ToArray();
        Check(s.Rows.All(r=>r.Notes.Count==0&&!r.NotesChanged),"session sans annotations compatible");
        var first=new TextNote{Text="Étape | 1",Position=new Point(300,72),Arrow=true,Tip=new Point(162,262)};
        var second=new TextNote{Text="東京",Tip=new Point(312,192),Position=new Point(392,250),Border=false,Transparent=true,Face=3,Size=24,Ink=Color.Navy};
        s.Rows[0].Notes.Add(first);
        s.Rows[2].Notes.Add(first);s.Rows[2].Notes.Add(second);
        s.Rows[2].Title="Choisir la langue";
        s.Rows[3].Notes.Add(second);
        var crops=new CropPlan[keep.Length];
        crops[2]=new CropPlan(new Size(710,405),new Rectangle(10,10,660,350),false);
        var masks=new MaskPlan[keep.Length];
        masks[2]=new MaskPlan(new Size(710,405),new[]{new Rectangle(50,90,120,40)});
        var saved=new CaptureSession(s.Apply(keep,false,true,null,crops,masks));
        Check(!saved.HasOtherFiles&&saved.Rows.Sum(row=>row.Notes.Count)==3,"annotations des seules captures retenues");
        var r2=saved.Rows[1];var manual=saved.Rows[2];
        Check(r2.Title==s.Rows[2].Title&&r2.Notes[0].Encode()==first.Move(-10,-10).Encode()&&
              r2.Notes[1].Encode()==second.Move(-10,-10).Encode(),"texte et flèche déplacés après recadrage avec titre et masque");
        Check(File.ReadAllBytes(manual.Raw).SequenceEqual(File.ReadAllBytes(s.Rows[3].Raw))&&
            !File.ReadAllBytes(manual.Raw).SequenceEqual(File.ReadAllBytes(manual.Marked)),"original intact et annotation visible sans clic");
        using(var raw=r2.Clean())Check(raw.Image.GetPixel(70,100).ToArgb()==Color.Black.ToArgb(),"masque conservé sous les annotations");
        using(var raw=manual.Clean())Check(!raw.HasBadge,"annotation indépendante du badge");
        var all=saved.Rows.Select(r=>true).ToArray();
        r2.Notes[0].Text="Autre";r2.Notes.RemoveAt(1);
        manual.Notes.Clear();
        var changed=new CaptureSession(saved.Apply(all,true,true,null));
        Check(changed.Rows[1].Notes.Single().Text=="Autre"&&changed.Rows[2].Notes.Count==0,"édition et suppression indépendantes après réouverture");
        using(var raw=changed.Rows[1].Clean())Check(raw.HasBadge,"relecture après modification");
        changed.Rows[1].Notes.Clear();
        var clean=new CaptureSession(changed.Apply(all,false,true,null));
        Check(!File.Exists(Path.Combine(clean.Folder,TextNote.FileName)),"suppression de la dernière annotation");
        crops[2]=new CropPlan(new Size(710,405),new Rectangle(180,100,390,250),false);
        ExpectFailure(()=>s.Apply(keep,false,true,null,crops),"annotation exclue du recadrage signalée");
        Check(before==Fingerprint(folder),"session de départ inchangée");
        using(var image=new Bitmap(660,350))image.Save(r2.Marked,ImageFormat.Png);
        ExpectFailure(()=>saved.Apply(all,true,true,null),"retouche externe protégée malgré les annotations");
        File.AppendAllText(Path.Combine(saved.Folder,TextNote.FileName),"1|invalide\n");
        ExpectFailure(()=>new CaptureSession(saved.Folder),"fichier d’annotations invalide refusé");
    }
    static async Task NoteVisual(Form parent){
        var s=new CaptureSession(Sample(Path.GetFullPath("demo-notes-ui-"+Guid.NewGuid().ToString("N")),false));
        using(var shot=s.Rows[0].Clean()){
            CaptureRow.Draw(shot.Image,shot.Click,1,true);
            using(var dialog=new NoteWindow(shot,new TextNote[0])){
                dialog.Show(parent);await Task.Delay(350);
                var input=Field<TextBox>(dialog,"text");
                var canvas=Field<NoteCanvas>(dialog,"canvas");
                var v=canvas.View;
                Func<int,int,Point> at=(x,y)=>Point.Round(new PointF(v.Left+x*v.Width/710,v.Top+y*v.Height/405));
                Action<Point,Point> drag=(a,b)=>{Mouse(canvas,"OnMouseDown",a);Mouse(canvas,"OnMouseMove",b);Mouse(canvas,"OnMouseUp",b);};
                Check(!Field<Button>(dialog,"ok").Enabled,"annotation vide bloquée");
                input.Text=UiSample.In("Choisir la langue","Choose a language","Elegir el idioma","Sprache wählen","Escolher o idioma");
                drag(at(24,25),at(420,80));
                Check(Math.Abs(canvas.Current.Position.X-412)<3,"déplacement de la légende");
                Field<CheckBox>(dialog,"arrow").Checked=true;
                drag(at(476,187),at(476,187));
                Check(Math.Abs(canvas.Current.Tip.X-476)<3,"visée à la souris");
                Field<Button>(dialog,"add").PerformClick();
                input.Text=I18n.T("Enregistrer");
                Field<ColorField>(dialog,"paper").Value=Color.LightCyan;
                Field<NumericUpDown>(dialog,"size").Value=22;
                drag(at(40,64),at(380,288));
                Field<CheckBox>(dialog,"arrow").Checked=true;
                drag(at(258,311),at(258,311));
                Check(dialog.Result.Count==2&&Field<Button>(dialog,"ok").Enabled,"deux légendes valides");
                canvas.Focus();await Task.Delay(320);
                using(var image=await new Source(Target.Demo(dialog.Handle),false).Take(true,null,false))image.Image.Save("texte.png",ImageFormat.Png);
                Field<Button>(dialog,"remove").PerformClick();
                Check(dialog.Result.Count==1,"suppression dans l’éditeur");
                dialog.Close();
            }
        }
    }
    static void TitleTests(){
        string folder=Sample(Path.GetFullPath("demo-title-"+Guid.NewGuid().ToString("N")),false);
        var s=new CaptureSession(folder);
        var before=Fingerprint(folder);
        Check(!s.TitlesChanged&&s.Rows.All(r=>r.Title==""),"titres vides dans les sessions à sept colonnes");
        string title="Étape « 東京 » ; \"✓\"";
        foreach(string value in new[]{title,"=A1","'test","-1","@1","+1","",new string('x',200)})
            Check(CaptureTitle.Parse(CaptureTitle.Csv(value))==value,"titre Unicode et champ CSV réversible");
        Check(CaptureTitle.Csv("=A1")=="\"'=A1\"","formule neutralisée");
        try{CaptureTitle.Csv("A\nB");throw new Exception();}catch(InvalidDataException){Check(true,"titre multiligne refusé");}
        var keep=s.Rows.Select((r,i)=>i>0).ToArray();
        s.Rows[2].Title=s.Rows[4].Title=title;
        var crops=new CropPlan[keep.Length];
        crops[2]=new CropPlan(new Size(710,405),new Rectangle(10,10,660,350),false);
        var copy=new CaptureSession(s.Apply(keep,false,true,null,crops));
        Check(!copy.HasOtherFiles&&copy.Rows[1].Title==title&&copy.Rows[3].Title==title&&copy.Rows.Count(r=>r.Title!="")==2,"titres conservés après tri et recadrage");
        var row=copy.Rows[1];
        foreach(string path in new[]{row.Raw,row.Marked})
            Check(System.Text.Encoding.UTF8.GetString(File.ReadAllBytes(path)).Contains("iTXtTitle\0\0\0\0\0"+title),"titre iTXt");
        using(var clean=row.Clean())Check(clean.Image.Width==660&&clean.Click.Value.X==215,"repère préservé");
        copy.StripMetadata=true;
        var clear=new CaptureSession(copy.Apply(copy.Rows.Select(r=>true).ToArray(),false,true,null));
        Check(clear.Rows.All(r=>r.Title=="")&&File.ReadLines(Path.Combine(clear.Folder,"Etapes.csv")).First().Split(';').Length==7,"retour aux sept colonnes");
        Check(clear.Rows.All(r=>new[]{r.Raw,r.Marked}.All(path=>!System.Text.Encoding.UTF8.GetString(File.ReadAllBytes(path)).Contains("iTXtTitle"))),"titres PNG supprimés");
        Check(before==Fingerprint(folder),"session source intacte");
    }
    static async Task TitleVisual(Form parent){
        var folder=Sample(Path.GetFullPath("demo-title-ui-"+Guid.NewGuid().ToString("N")),false);
        using(var window=new SortWindow()){
            if(!window.LoadSession(folder,parent))throw new Exception();
            window.Show(parent);await Task.Delay(350);
            var session=Field<CaptureSession>(window,"session");
            var grid=Field<DataGridView>(window,"grid");
            grid.ClearSelection();grid.Rows[1].Selected=true;grid.Rows[3].Selected=true;
            using(var timer=new System.Windows.Forms.Timer{Interval=140}){
                timer.Tick+=(sender,e)=>{
                    var edit=Application.OpenForms.OfType<TitleWindow>().FirstOrDefault();
                    if(edit==null)return;
                    timer.Stop();Field<TextBox>(edit,"value").Text="Guide";edit.DialogResult=DialogResult.OK;
                };
                timer.Start();Field<Button>(window,"titles").PerformClick();
            }
            Check(session.Rows.Count(r=>r.Title=="Guide")==2&&session.Rows[1].Title=="Guide"&&session.Rows[3].Title=="Guide","titre limité à la sélection disjointe");
            grid.CurrentCell=grid.Rows[2].Cells[1];await Task.Delay(250);
            using(var timer=new System.Windows.Forms.Timer{Interval=140}){
                timer.Tick+=(sender,e)=>{
                    var edit=Application.OpenForms.OfType<NoteWindow>().FirstOrDefault();
                    if(edit==null)return;
                    timer.Stop();Field<TextBox>(edit,"text").Text="Guide";edit.DialogResult=DialogResult.OK;
                };
                timer.Start();Field<Button>(window,"notes").PerformClick();
                for(int pass=0;pass<150&&(timer.Enabled||Field<bool>(window,"working"));pass++)await Task.Delay(60);
            }
            Check(session.Rows[2].Notes.Count==1&&session.Rows.Sum(r=>r.Notes.Count)==1,"texte limité à la capture active");
            var crop=new CropPlan(new Size(710,405),new Rectangle(100,50,550,300),false);
            await window.SetCrop(2,crop,false);
            Check(Field<string[]>(window,"problems")[2]!=null,"cadre excluant le texte signalé dans la grille");
            session.Rows[2].Notes.Clear();session.Rows[1].Title=session.Rows[3].Title="";window.Close();
        }
        using(var dialog=new TitleWindow("",2,false)){
            dialog.Show(parent);
            Field<TextBox>(dialog,"value").Text=UiSample.In("Enregistrer les préférences","Save preferences","Guardar preferencias","Einstellungen speichern","Guardar preferências");
            await Task.Delay(350);
            Check(dialog.Result.Length>0&&!dialog.Strip,"titre facultatif modifiable");
            using(var image=await new Source(Target.Demo(dialog.Handle),false).Take(true,null,false))image.Image.Save("titre.png",ImageFormat.Png);
            Field<CheckBox>(dialog,"strip").Checked=true;
            Check(dialog.Strip&&!Field<TextBox>(dialog,"value").Enabled,"suppression globale des métadonnées");
            dialog.Close();
        }
    }
    static void Run(){
        TextUndoTests();TextExchangeTests();NoteStyleTests();NoteTests();TitleTests();
        TestCommands();
        string account=Path.GetFullPath("demo-account-"+Guid.NewGuid().ToString("N"));
        string current=Path.Combine(account,"ClickBadge"),compatible=Path.Combine(account,"CaptureGuide");
        Check(LocalPreference.ResolveFolder(account)==current,"dossier ClickBadge par défaut");
        Directory.CreateDirectory(Path.Combine(compatible,"ProfilsOCR"));
        File.WriteAllText(Path.Combine(compatible,"theme.txt"),"Light");
        var before=Fingerprint(compatible);
        Check(LocalPreference.ResolveFolder(account)==compatible,"préférences et profils existants");
        Directory.CreateDirectory(current);
        Check(LocalPreference.ResolveFolder(account)==current&&Fingerprint(compatible)==before,"priorité ClickBadge sans écrasement");
        Check(AreaPicker.Between(new Point(-32,-61),new Point(-52,-42))==new Rectangle(-52,-61,21,20),"zone tracée en sens inverse sur un écran décalé");
        Check(AreaPicker.Between(new Point(42,91),new Point(42,91)).Size==new Size(1,1),"sélection ponctuelle");
        string root=Path.GetFullPath("demo-"+Guid.NewGuid().ToString("N"));
        MarkerTests(root);
        LibraryTests(root);
        TransferTests(root);
        UndoTests(root);
        HistoryTests(root);
        MenuTests(root);
        var dir=Sample(root,true);
        var all=new CaptureSession(dir);
        File.Move(all.Rows[1].Marked,Path.Combine(root,"retire.png"));
        Crop(all.Rows[4].Marked,new Rectangle(31,13,640,345));
        var s=new CaptureSession(Path.Combine(dir,"Annotes"));
        Check(!s.Rows[1].Present&&s.Rows.Count==12,"annotation manquante exclue");
        var keep=s.Rows.Select(r=>r.Present&&r.Number!=1&&r.Number!=7).ToArray();
        string hash=Fingerprint(dir);
        ExpectFailure(()=>s.Apply(new bool[12],true,false,null),"sélection vide refusée");
        ExpectFailure(()=>s.Apply(keep,true,false,(i,n)=>{if(i==2)throw new IOException();}),"interruption simulée");
        Check(Fingerprint(dir)==hash&&Directory.GetDirectories(root,".tri_*").Length==0,"aucune écriture partielle");
        string result=s.Apply(keep,true,true,null);
        var c=new CaptureSession(result);
        Check(c.Rows.Count==9&&c.Rows.Select((r,i)=>r.Number==i+1&&r.Present).All(b=>b),"paires 1 à 9");
        Check(Fingerprint(dir)==hash,"copie sans modification de source");
        Check(c.Rows.Select(r=>r.Time).SequenceEqual(s.Rows.Where((r,i)=>keep[i]).Select(r=>r.Time)),"horodatages préservés");
        Check(c.Rows[2].Width==640&&c.Rows[2].Height==345&&c.Rows[2].Click.Value==new Point(194,274),"recadrage et coordonnées");
        foreach(var row in c.Rows)using(var image=row.Clean())Check(image.Image.Width==row.Width,"repère exact "+row.Number);
        Check(!File.ReadAllBytes(c.Rows[1].Marked).SequenceEqual(File.ReadAllBytes(c.Rows[1].Raw)),"badge sans clic");
        TestFrames(s,keep,hash);
        TestMasks(s,keep,hash);
        TestReplacements(s,keep,hash);
        string output=s.Apply(keep,true,false,null);
        Check(output==dir&&Fingerprint(dir)==Fingerprint(result)&&Fingerprint(s.Backup)==hash,"remplacement et sauvegarde intégrale");
        var second=new CaptureSession(output);
        second.Apply(second.Rows.Select(r=>true).ToArray(),false,false,null);
        var third=new CaptureSession(output);
        Check(File.ReadAllBytes(third.Rows[1].Marked).SequenceEqual(File.ReadAllBytes(third.Rows[1].Raw)),"badge facultatif et second passage");
        using(var im=new Bitmap(third.Rows[0].Marked)){
            im.SetPixel(50,50,Color.Magenta);im.Save(third.Rows[0].Marked+".tmp",ImageFormat.Png);
        }
        File.Replace(third.Rows[0].Marked+".tmp",third.Rows[0].Marked,null);
        var yes=third.Rows.Select(r=>true).ToArray();
        ExpectFailure(()=>third.Apply(yes,true,false,null),"source modifiée pendant le tri");
        var mod=new CaptureSession(output);
        hash=Fingerprint(output);
        ExpectFailure(()=>mod.Apply(yes,true,false,null),"retouche arbitraire préservée");
        Check(hash==Fingerprint(output),"pas de réintroduction d’une zone masquée");
        File.WriteAllText(Path.Combine(output,"notes.txt"),"Test");
        var extra=new CaptureSession(output);
        ExpectFailure(()=>extra.Apply(yes,true,false,null),"fichier annexe protégé");
        ExpectFailure(()=>LocalSession.DirectoryPath(@"\\example.invalid\capturedemo"),"dossier de session réseau écarté avant accès");
        var raw=third.Rows[0].Raw;
        byte[] original=File.ReadAllBytes(raw);
        File.WriteAllBytes(raw,original.Take(16).ToArray());
        ExpectFailure(()=>third.Rows[0].ReadImage(true),"PNG incomplet refusé avant décodage");
        original[19]^=1;File.WriteAllBytes(raw,original);
        ExpectFailure(()=>third.Rows[0].ReadImage(true),"taille PNG différente du CSV refusée");
        var csv=Path.Combine(output,"Etapes.csv");
        using(var file=File.OpenWrite(csv))file.SetLength(16L*1024*1024+1);
        ExpectFailure(()=>new CaptureSession(output),"taille maximale du CSV contrôlée");
        Console.WriteLine("Tests terminés.");
    }
    static void TestFrames(CaptureSession session,bool[] keep,string hash){
        var plan=new CropPlan(new Size(710,405),new Rectangle(40,25,630,340),false);
        var adapted=new CropPlan(plan.Reference,plan.Frame,true);
        Check(plan.Region(new Size(640,345))==new Rectangle(40,25,560,280),"marges identiques sur dimensions différentes");
        Check(adapted.Region(new Size(1420,810))==new Rectangle(80,50,1260,680),"adaptation proportionnelle");
        var plans=Enumerable.Repeat(plan,keep.Length).ToArray();
        ExpectBadFrame(()=>plan.Validate(new Rectangle(0,0,710,405),new Point(670,287)),"bord droit exclu");
        ExpectBadFrame(()=>plan.Validate(new Rectangle(0,0,710,405),new Point(225,365)),"bord bas exclu");
        ExpectBadFrame(()=>plan.Region(new Size(132,80)),"petite image avec marges excessives");
        plan.Validate(new Rectangle(0,0,710,405),new Point(40,25));
        ExpectFailure(()=>session.Apply(keep,true,false,null,plans),"recadrage excluant un clic");
        Check(Fingerprint(session.Folder)==hash,"session intacte après cadre impossible");
        plans[11]=new CropPlan(plan.Reference,new Rectangle(40,25,670,380),false);
        var result=new CaptureSession(session.Apply(keep,true,true,null,plans));
        Check(result.Rows.Count==9&&result.Rows[0].Click.Value==new Point(185,262),"position du repère après décalage");
        Check(result.Rows[2].Click.Value==new Point(154,249)&&result.Rows[2].Width==560&&result.Rows[2].Height==280,"recadrage cumulé avec un recadrage antérieur");
        Check(result.Rows[1].Click==null&&result.Rows[1].Width==630&&result.Rows[1].Height==340,"capture manuelle sans faux clic");
        Check(result.Rows[8].Click.Value==new Point(664,374),"cadre individuel en remplacement du cadre commun");
        foreach(var row in result.Rows)using(var sample=row.Clean())Check(sample.Image.Size==new Size(row.Width,row.Height),"PNG et CSV recadrés "+row.Number);
        using(var orig=new Bitmap(session.Rows[2].Raw))
        using(var part=new Bitmap(result.Rows[0].Raw)){
            bool identical=true;
            for(int y=0;y<part.Height;y++)for(int x=0;x<part.Width;x++)
                if(part.GetPixel(x,y)!=orig.GetPixel(x+40,y+25))identical=false;
            Check(identical,"pixels préservés sans étirement");
        }
        var alone=new CropPlan[keep.Length];alone[2]=plan;
        var single=new CaptureSession(session.Apply(keep,false,true,null,alone));
        Check(single.Rows[0].Width==630&&single.Rows[1].Width==710,"recadrage individuel uniquement");
        Check(Fingerprint(session.Folder)==hash,"copie recadrée sans modification de source");
    }
    static void TestMasks(CaptureSession session,bool[] keep,string hash){
        var size=new Size(710,405);
        var zones=new[]{new Rectangle(71,110,300,63),new Rectangle(455,188,100,35),
            new Rectangle(200,265,50,45),new Rectangle(0,0,50,50),new Rectangle(708,403,2,2)};
        Color tint;
        Check(!OpaqueColor.Parse("#00FFCC44",out tint)&&!OpaqueColor.Parse("#XYZXYZ",out tint)&&
            OpaqueColor.Parse("#135AAB",out tint)&&tint.A==255,"couleur RVB opaque, rejet des valeurs alpha et invalides");
        Check(OpaqueColor.SaveMask(tint)&&OpaqueColor.DefaultMask.ToArgb()==tint.ToArgb(),"couleur par défaut du compte");
        Check(OpaqueColor.SaveMask(Color.Black),"retour au noir");
        var mixed=new MaskPlan(size,new[]{new MaskZone(zones[0],"",ZoneStyle.White,true),new MaskZone(zones[1],"Contact 01")});
        var changed=mixed.Recolor(Color.FromArgb(0,tint));
        var projected=changed.MapZones(size).ToArray();
        Check(projected[0].Automatic&&projected[0].Bounds==zones[0]&&projected[0].Tint==tint&&projected[1].Value=="Contact 01",
            "couleur opaque, position OCR et texte préservés");
        var colored=new CaptureSession(session.Apply(keep,true,true,null,null,Enumerable.Repeat(changed,keep.Length).ToArray()));
        using(var raw=new Bitmap(colored.Rows[0].Raw))
        using(var marked=new Bitmap(colored.Rows[0].Marked))
            Check(raw.GetPixel(71,110)==tint&&marked.GetPixel(71,110)==tint,"couleur identique dans les deux PNG");
        var mask=new MaskPlan(size,zones);
        Check(mask.Map(size).SequenceEqual(zones),"zones identiques à taille constante");
        var scaled=mask.Map(new Size(640,345)).ToArray();
        Check(scaled[0]==Rectangle.FromLTRB(64,93,335,148)&&scaled[4].Right==640&&scaled[4].Bottom==345,"arrondi vers l’extérieur et bord inférieur droit");
        var plans=Enumerable.Repeat(mask,keep.Length).ToArray();
        var crops=new CropPlan[keep.Length];
        crops[4]=new CropPlan(size,new Rectangle(40,25,630,340),false);
        var result=new CaptureSession(session.Apply(keep,true,true,null,crops,plans));
        int black=Color.Black.ToArgb();
        foreach(var row in result.Rows){
            using(var raw=new Bitmap(row.Raw))
            using(var marked=new Bitmap(row.Marked))
            using(var clean=row.Clean()){
                int x=row.Number==3?24:71,y=row.Number==3?68:110;
                Check(raw.GetPixel(x,y).ToArgb()==black&&marked.GetPixel(x,y).ToArgb()==black&&
                    raw.GetPixel(x-1,y).ToArgb()!=black&&marked.GetPixel(x-1,y).ToArgb()!=black,
                    "masque opaque et limite exacte dans les deux PNG "+row.Number);
                if(row.Number==3){
                    Check(raw.GetPixel(0,0).ToArgb()==black&&raw.GetPixel(6,0).ToArgb()!=black&&
                        marked.GetPixel(371,136).ToArgb()==black,"intersection avec deux recadrages et adaptation de la seconde zone");
                }else{
                    Check(raw.GetPixel(709,404).ToArgb()==black&&marked.GetPixel(503,195).ToArgb()==black,"zones multiples et dernier pixel "+row.Number);
                }
            }
        }
        using(var raw=new Bitmap(result.Rows[0].Raw))
        using(var original=new Bitmap(session.Rows[2].Raw)){
            bool exact=true;
            for(int y=0;y<size.Height;y++)for(int x=0;x<size.Width;x++){
                bool hidden=false;
                foreach(var box in zones)if(box.Contains(x,y)){hidden=true;break;}
                if(raw.GetPixel(x,y).ToArgb()!=(hidden?black:original.GetPixel(x,y).ToArgb()))exact=false;
            }
            Check(exact&&result.Rows[0].Click.Value==new Point(225,287),"tous les pixels vérifiés, y compris sous le clic");
        }
        var individual=new MaskPlan[keep.Length];individual[3]=mask;
        var single=new CaptureSession(session.Apply(keep,false,true,null,null,individual));
        using(var first=new Bitmap(single.Rows[0].Raw))
        using(var manual=new Bitmap(single.Rows[1].Marked))
            Check(first.GetPixel(71,110).ToArgb()!=black&&manual.GetPixel(71,110).ToArgb()==black&&
                File.ReadAllBytes(single.Rows[1].Raw).SequenceEqual(File.ReadAllBytes(single.Rows[1].Marked)),"capture manuelle seule, sans badge");
        var again=new CaptureSession(result.Apply(result.Rows.Select(r=>r.Number>1).ToArray(),true,false,null));
        using(var shot=again.Rows[0].Clean())Check(shot.Image.GetPixel(71,110).ToArgb()==black,"masquage conservé après nouveau tri");
        Check(Fingerprint(session.Folder)==hash,"session de départ intacte après masquage");
    }
    static bool SameRegion(Bitmap a,Bitmap b,Rectangle bounds){
        for(int x=bounds.Left;x<bounds.Right;x++)for(int y=bounds.Top;y<bounds.Bottom;y++)
            if(a.GetPixel(x,y).ToArgb()!=b.GetPixel(x,y).ToArgb())return false;
        return true;
    }
    static bool HasGlyphs(Bitmap image,Rectangle rect){
        int bg=image.GetPixel(rect.Left,rect.Top).ToArgb();
        int ink=0;
        for(int x=rect.Left;x<rect.Right;x++)for(int y=rect.Top;y<rect.Bottom;y++)
            if(image.GetPixel(x,y).ToArgb()!=bg)ink++;
        return ink>12;
    }
    static void TestReplacements(CaptureSession session,bool[] keep,string hash){
        var size=new Size(710,405);
        var first=new Rectangle(71,110,310,63);
        var second=new Rectangle(455,188,115,35);
        var mask=new Rectangle(50,280,50,45);
        var sample=new[]{new MaskZone(first,"durand.dupont@example.org"),new MaskZone(second,"192.0.2.42",ZoneStyle.Dark),new MaskZone(mask)};
        var plan=new MaskPlan(size,sample);
        var mapped=plan.MapZones(new Size(1420,810)).ToArray();
        Check(mapped[1].Bounds==new Rectangle(910,376,230,70)&&mapped[1].Value==sample[1].Value&&
            mapped[1].Style==ZoneStyle.Dark&&plan.TextCount==2,"proportion, texte et fond de chaque zone");
        var whole=new Rectangle(Point.Empty,size);
        using(var a=new Bitmap(size.Width,size.Height))
        using(var b=new Bitmap(size.Width,size.Height)){
            using(var g=Graphics.FromImage(a))g.Clear(Color.Red);
            using(var g=Graphics.FromImage(b))g.Clear(Color.Lime);
            using(var x=plan.Render(a,whole,whole))
            using(var y=plan.Render(b,whole,whole)){
                Check(sample.All(z=>SameRegion(x,y,z.Bounds)),"rendu indépendant des données sous les trois zones");
                Check(HasGlyphs(x,first)&&HasGlyphs(x,second)&&x.GetPixel(71,110).ToArgb()==Color.White.ToArgb()&&
                    x.GetPixel(455,188).ToArgb()==Color.FromArgb(29,42,58).ToArgb(),"textes lisibles sur fond blanc et fond sombre");
                Check(x.GetPixel(70,110).ToArgb()==Color.Red.ToArgb()&&x.GetPixel(381,162).ToArgb()==Color.Red.ToArgb()&&
                    x.GetPixel(50,280).ToArgb()==Color.Black.ToArgb(),"limites et coexistence avec un masque noir");
            }
            var small=new Rectangle(160,115,350,195);
            using(var x=plan.Render(a,whole,small))
            using(var y=plan.Render(b,whole,small))
                Check(SameRegion(x,y,new Rectangle(0,0,221,58))&&SameRegion(x,y,new Rectangle(295,73,55,35)),
                    "zones partiellement recadrées sans donnée résiduelle");
        }
        var plans=Enumerable.Repeat(plan,keep.Length).ToArray();
        var crops=new CropPlan[keep.Length];
        crops[2]=new CropPlan(size,new Rectangle(40,25,630,340),false);
        var result=new CaptureSession(session.Apply(keep,true,true,null,crops,plans));
        foreach(var row in result.Rows){
            using(var clean=row.Clean())
            using(var marked=new Bitmap(row.Marked)){
                var boxes=plan.Map(row.Number==3?new Size(640,345):size).ToArray();
                if(row.Number==1)for(int i=0;i<boxes.Length;i++)boxes[i].Offset(-40,-25);
                Check(HasGlyphs(clean.Image,boxes[0])&&HasGlyphs(clean.Image,boxes[1])&&
                    boxes.All(box=>SameRegion(clean.Image,marked,box))&&
                    clean.Image.GetPixel(boxes[2].X,boxes[2].Y).ToArgb()==Color.Black.ToArgb(),
                    "textes et masque dans les deux PNG "+row.Number);
            }
        }
        Check(!File.ReadAllText(Path.Combine(result.Folder,"Etapes.csv")).Contains("example.org")&&
            Fingerprint(session.Folder)==hash,"CSV sans texte fictif et session initiale intacte");
        var again=new CaptureSession(result.Apply(result.Rows.Select(r=>r.Number>1).ToArray(),false,true,null));
        using(var source=new Bitmap(result.Rows[1].Raw))
        using(var shot=again.Rows[0].Clean())
            Check(SameRegion(source,shot.Image,whole),"remplacements conservés après renumérotation");
    }
    static void ExpectBadFrame(Action job,string label){
        bool failed=false;try{job();}catch(InvalidDataException){failed=true;}Check(failed,label);
    }
    static void Mouse(ImageCanvas canvas,string method,Point where,MouseButtons button=MouseButtons.Left){
        canvas.GetType().GetMethod(method,BindingFlags.NonPublic|BindingFlags.Instance).Invoke(canvas,
            new object[]{new MouseEventArgs(button,1,where.X,where.Y,0)});
    }
    static void DrawZones(MaskCanvas canvas){
        var v=canvas.View;
        Func<int,int,Point> at=(x,y)=>Point.Round(new PointF(v.Left+x*v.Width/710,v.Top+y*v.Height/405));
        Action<Point,Point> drag=(a,b)=>{Mouse(canvas,"OnMouseDown",a);Mouse(canvas,"OnMouseMove",b);Mouse(canvas,"OnMouseUp",b);};
        drag(at(350,168),at(77,118));
        drag(at(458,188),at(548,220));
        Check(canvas.Count==2&&canvas.Plan().Map(new Size(710,405)).First().Contains(82,121),"tracé inverse et seconde zone");
        Mouse(canvas,"OnMouseDown",at(85,123),MouseButtons.Right);
        Check(canvas.Count==1,"retrait au clic droit");canvas.Undo();
        canvas.ClearZones();Check(canvas.Count==0,"effacement de toutes les zones");canvas.Undo();
        drag(at(689,383),at(810,501));
        var box=canvas.Plan().Map(new Size(710,405)).Last();
        Check(box.Right==710&&box.Bottom==405,"sélection bornée aux pixels de la capture");
        canvas.Undo();Check(canvas.Count==2,"annulation et restauration des zones");
    }
    static T Field<T>(object instance,string name){
        return (T)instance.GetType().GetField(name,BindingFlags.NonPublic|BindingFlags.Instance).GetValue(instance);
    }
    static async Task ReplaceDemo(SortWindow window,bool batch){
        using(var timer=new System.Windows.Forms.Timer{Interval=200}){
            Exception error=null;
            timer.Tick+=async(sender,e)=>{
                var dialog=Application.OpenForms.OfType<MaskWindow>().FirstOrDefault();
                if(dialog==null)return;
                timer.Stop();
                try{
                    var canvas=Field<MaskCanvas>(dialog,"canvas");
                    var value=Field<TextBox>(dialog,"replacement");
                    var style=Field<ComboBox>(dialog,"palette");
                    var zone=Field<ComboBox>(dialog,"selector");
                    if(batch){
                        DrawZones(canvas);
                        Check(zone.SelectedIndex==1&&value.Enabled,"nouvelle zone active");
                        value.Text="Anglais";style.SelectedIndex=1;
                        var v=canvas.View;
                        var p=Point.Round(new PointF(v.Left+v.Width*.2f,v.Top+v.Height*.36f));
                        Mouse(canvas,"OnMouseDown",p);Mouse(canvas,"OnMouseUp",p);
                        Check(zone.SelectedIndex==0&&value.Text==""&&style.SelectedIndex==0,"sélection par clic et paramètres individuels");
                        value.Text=(UiSample.In("Profil de Durand DUPONT","Durand DUPONT","Durand DUPONT","Durand DUPONT","Durand DUPONT"));
                        zone.SelectedIndex=1;
                        Check(value.Text=="Anglais"&&style.SelectedIndex==1,"retour à la seconde zone");
                        value.Text="Changement";canvas.Undo();
                        Check(value.Text=="Anglais","annulation du texte");
                        zone.SelectedIndex=0;
                        await Task.Delay(280);
                        using(var image=await new Source(Target.Demo(dialog.Handle),false).Take(true,null,false))
                            image.Image.Save("remplacement.png",ImageFormat.Png);
                    }else{
                        Check(value.Text==(UiSample.In("Profil de Durand DUPONT","Durand DUPONT","Durand DUPONT","Durand DUPONT","Durand DUPONT")),"réouverture du texte commun");
                        value.Text=(UiSample.In("Profil de Durand DUPONT (test)","Durand DUPONT (test)","Durand DUPONT (test)","Durand DUPONT (test)","Durand DUPONT (test)"));
                    }
                    Field<Button>(dialog,batch?"all":"single").PerformClick();
                }catch(Exception ex){error=ex;dialog.Close();}
            };
            timer.Start();
            await (Task)typeof(SortWindow).GetMethod("EditMasks",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(window,null);
            if(error!=null)throw error;
            await Task.Delay(550);
        }
    }
    static void EditMarkers(SortWindow window,int count,int percent,bool all=false,bool cancel=false,bool reset=false){
        using(var timer=new System.Windows.Forms.Timer{Interval=240}){
            Exception error=null;
            bool fired=false;
            timer.Tick+=async(sender,e)=>{
                var dialog=Application.OpenForms.OfType<MarkerWindow>().FirstOrDefault();
                if(dialog==null)return;
                timer.Stop();fired=true;
                try{
                    var scope=Field<ComboBox>(dialog,"scope");
                    Check(scope.SelectedIndex==0&&scope.Text.Contains(count==1?I18n.T("Cette capture"):count+(UiSample.In(" captures"," screenshots"," capturas"," Aufnahmen"," capturas"))),"portée limitée à la sélection");
                    if(all)scope.SelectedIndex=1;
                    if(reset)Field<Button>(dialog,"reset").PerformClick();
                    else if(count==3){
                        var presets=Field<ComboBox>(dialog,"presets");
                        presets.SelectedItem="Guide bleu";
                        Check(dialog.Result.Percent==140&&dialog.Result.Thickness==5&&
                            dialog.Result.Ring.ToArgb()==Color.FromArgb(0,105,185).ToArgb()&&scope.SelectedIndex==0,
                            "réutilisation du style enregistré dans les paramètres sur une sélection");
                        Field<NumericUpDown>(dialog,"size").Value=percent;
                        Check(Field<ToolStripMenuItem>(dialog,"updateStyle").Enabled&&new MarkerLibrary().Get("Guide bleu").Percent==140,
                            "ajustement ponctuel sans modification du style enregistré");
                    }
                    else{
                        Field<NumericUpDown>(dialog,"size").Value=percent;
                        Field<ColorField>(dialog,"ring").Value=Color.FromArgb(0,105,185);
                        Field<ColorField>(dialog,"fill").Value=Color.FromArgb(12,89,145);
                    }
                    if(count==3&&!reset){
                        await Task.Delay(320);
                        using(var image=await new Source(Target.Demo(dialog.Handle),false).Take(true,null,false))
                            image.Image.Save("reperes.png",ImageFormat.Png);
                    }
                    if(cancel)dialog.Close();else Field<Button>(dialog,"apply").PerformClick();
                }catch(Exception ex){error=ex;dialog.Close();}
            };
            timer.Start();Field<Button>(window,"markers").PerformClick();timer.Stop();
            if(error!=null)throw error;
            Check(fired,"éditeur de repères ouvert");
        }
    }
    static void ChooseImport(DataGridView grid,int row,string action){
        grid.CurrentCell=grid.Rows[row].Cells[3];
        if(!grid.IsCurrentCellInEditMode)grid.BeginEdit(true);
        var combo=(ComboBox)grid.EditingControl;
        combo.SelectedItem=action;
        grid.EndEdit();
        Check((string)grid.Rows[row].Cells[3].Value==action,"choix dans la liste de la ligne "+(row+1)+" : "+action);
    }
    static void ConfirmUndo(MarkerWindow editor,string original,bool confirm){
        using(var timer=new System.Windows.Forms.Timer{Interval=300}){
            Exception error=null;
            bool fired=false;
            timer.Tick+=async(sender,e)=>{
                var dialog=Application.OpenForms.OfType<MarkerExchangeWindow>().FirstOrDefault();
                if(dialog==null)return;
                timer.Stop();fired=true;
                try{
                    var grid=Field<DataGridView>(dialog,"grid");
                    var history=Field<ComboBox>(dialog,"history");
                    Check(history.Items.Count==3&&history.SelectedIndex==0&&grid.Rows.Count==1,
                        "sélection initiale du dernier import uniquement");
                    history.SelectedIndex=1;
                    Check(grid.Rows.Count==0&&Field<Label>(dialog,"summary").Text.Contains((UiSample.In("Aucun changement","No style changes","Sin cambios de estilo","Keine Stiländerungen","Sem alterações de estilo"))),
                        "aperçu neutre de deux remplacements inverses");
                    history.SelectedIndex=2;
                    await Task.Delay(150);
                    Check(Field<Button>(dialog,"accept").Text==(UiSample.In("Annuler 3 imports","Undo 3 imports","Deshacer 3 importaciones","3 Importe rückgängig machen","Anular 3 importações")),"nombre de lots sur le bouton de confirmation");
                    Check(grid.ReadOnly&&grid.Rows.Count==3&&Field<Label>(dialog,"summary").Text.Contains((UiSample.In("2 styles à supprimer","2 styles to delete","2 estilos que eliminar","2 Stile löschen","2 estilos a eliminar")))&&
                        Field<Label>(dialog,"summary").Text.Contains((UiSample.In("1 style à restaurer","1 style to restore","1 estilo que restaurar","1 Stil wiederherstellen","1 estilo a restaurar"))),"liste et décompte avant annulation");
                    Check(dialog.AcceptButton==dialog.CancelButton&&Field<PictureBox>(dialog,"localPreview").Visible,
                        "retour par défaut et comparaison avant restauration");
                    if(confirm){
                        using(var image=await new Source(Target.Demo(dialog.Handle),false).Take(true,null,false))
                            image.Image.Save(Path.Combine(original,"styles-annulation.png"),ImageFormat.Png);
                        Field<Button>(dialog,"accept").PerformClick();
                    }else ((Button)dialog.CancelButton).PerformClick();
                }catch(Exception ex){error=ex;dialog.Close();}
            };
            timer.Start();Field<ToolStripMenuItem>(editor,"undoImport").PerformClick();timer.Stop();
            if(error!=null)throw error;
            Check(fired,"aperçu de l’annulation depuis le menu Gérer");
        }
    }
    static async Task ConflictVisual(Form parent,string root,string original,MarkerStyle blue,MarkerStyle green){
        string file=Path.Combine(root,"conflits.cbstyles");
        Environment.CurrentDirectory=Directory.CreateDirectory(Path.Combine(root,"conflits")).FullName;
        MarkerLibrary.Export(file,new[]{
            new MarkerTransfer("Contrôle",blue),new MarkerTransfer("Guide",green),
            new MarkerTransfer("Navigation",blue),new MarkerTransfer("Repère rouge",MarkerStyle.Standard),
            new MarkerTransfer("Validation",green)
        });
        var book=new MarkerLibrary();
        using(var empty=new MarkerExchangeWindow(book,book.PreviewImport(file),true))
            Check(Field<Button>(empty,"allConflicts")==null,"commande collective absente sans conflit");
        book.Create("Contrôle",green);book.Create("Guide",blue);book.Create("Navigation",green);
        book.Create("Repère rouge",MarkerStyle.Standard);
        Check(StyleConflictPreference.Markers.Save(MarkerAction.Keep),"préférence de conservation disponible");
        using(var dialog=new MarkerExchangeWindow(book,book.PreviewImport(file),true)){
            dialog.Show(parent);await Task.Delay(150);
            var grid=Field<DataGridView>(dialog,"grid");
            Check(dialog.Selection().Single().Name=="Validation"&&grid.Rows[0].Cells[3].ToolTipText!=I18n.T("Une copie identique existe déjà."),
                "conservation par défaut sans faux signalement de copie");
            ChooseImport(grid,0,I18n.T("Remplacer"));
            Check(dialog.Count==2&&StyleConflictPreference.Markers.Load()==MarkerAction.Keep,"exception temporaire sur une seule ligne");
            dialog.SelectStyles(false);dialog.SelectStyles(true);
            Check(dialog.Selection().Count(e=>e.Action==MarkerAction.Copy)==3,"sélection manuelle possible après conservation");
            dialog.Close();
        }
        Check(StyleConflictPreference.Markers.Save(MarkerAction.Replace),"préférence de remplacement disponible");
        using(var dialog=new MarkerExchangeWindow(book,book.PreviewImport(file),true)){
            dialog.Show(parent);await Task.Delay(150);
            var accept=Field<Button>(dialog,"accept");
            Check(accept.Text.Contains("(3)")&&dialog.Count==4&&new MarkerLibrary().Get("Contrôle").Encode()==green.Encode(),
                "remplacements annoncés sans écriture avant confirmation");
            Field<ContextMenuStrip>(dialog,"conflictMenu").Items[0].PerformClick();
            Check(dialog.Count==1&&StyleConflictPreference.Markers.Load()==MarkerAction.Replace,"choix collectif temporaire");
            ((Button)dialog.CancelButton).PerformClick();
            dialog.Close();
        }
        Check(book.PreviewImport(file).Count(e=>e.Action==MarkerAction.Replace)==3&&StyleConflictPreference.Markers.Save(MarkerAction.Copy),
            "la préférence de remplacement reste active à la réouverture");
        string before=Fingerprint(LocalPreference.Folder);
        var entries=book.PreviewImport(file);
        using(var dialog=new MarkerExchangeWindow(book,entries,true)){
            dialog.Show(parent);await Task.Delay(180);
            var menu=Field<ContextMenuStrip>(dialog,"conflictMenu");
            var button=Field<Button>(dialog,"allConflicts");
            var grid=Field<DataGridView>(dialog,"grid");
            var accept=Field<Button>(dialog,"accept");
            Check(button.Visible&&button.Text.Contains("(3)")&&button.Right<=button.Parent.ClientSize.Width,
                "nombre de conflits et commande visibles");
            button.PerformClick();await Task.Delay(100);
            Check(menu.Visible&&menu.Items.Count==3,"menu collectif ouvert depuis la fenêtre d’import");
            menu.Items[0].PerformClick();menu.Close();
            Check(dialog.Selection().Single().Name=="Validation"&&grid.Rows[3].ReadOnly,
                "conservation collective sans modifier le nouveau style ni le doublon");
            grid.Rows[4].Cells[0].Value=false;
            Check(!accept.Enabled,"aucune écriture si tout est conservé ou écarté");
            menu.Items[1].PerformClick();
            Check(dialog.Count==3&&dialog.Selection().All(e=>e.Action==MarkerAction.Replace)&&accept.Text.Contains("(3)"),
                "remplacement des trois conflits sans réactiver le style écarté");
            menu.Items[2].PerformClick();
            Check(dialog.Count==3&&dialog.Selection().All(e=>e.Action==MarkerAction.Copy&&e.Target.EndsWith(" (2)"))&&
                accept.Text==I18n.T("Importer"),"copies collectives et actualisation des noms locaux");
            ChooseImport(grid,0,I18n.T("Remplacer"));
            menu.Items[0].PerformClick();
            Check(dialog.Count==0&&Fingerprint(LocalPreference.Folder)==before,"choix collectif réappliqué sans écriture");
            menu.Items[1].PerformClick();
            ((Button)dialog.CancelButton).PerformClick();
            Check(dialog.DialogResult==DialogResult.Cancel&&Fingerprint(LocalPreference.Folder)==before,
                "annulation du remplacement collectif");
            dialog.Close();
        }
        using(var dialog=new MarkerExchangeWindow(book,entries,true)){
            dialog.Show(parent);await Task.Delay(180);
            var menu=Field<ContextMenuStrip>(dialog,"conflictMenu");
            var grid=Field<DataGridView>(dialog,"grid");
            var accept=Field<Button>(dialog,"accept");
            Check(dialog.Selection().Count(e=>e.Action==MarkerAction.Copy)==3,"réouverture sans choix collectif mémorisé");
            menu.Items[1].PerformClick();
            ChooseImport(grid,1,I18n.T("Conserver"));
            ChooseImport(grid,2,I18n.T("Créer une copie"));
            grid.CurrentCell=grid.Rows[0].Cells[1];
            Check(dialog.Count==3&&accept.Text.Contains("(1)")&&dialog.Selection()[0].Action==MarkerAction.Replace&&
                dialog.Selection()[1].Action==MarkerAction.Copy&&dialog.Selection()[2].Action==MarkerAction.Add,
                "deux exceptions individuelles et un seul remplacement compté");
            await Task.Delay(250);
            using(var image=await new Source(Target.Demo(dialog.Handle),false).Take(true,null,false))
                image.Image.Save(Path.Combine(original,"styles-conflits.png"),ImageFormat.Png);
            accept.PerformClick();
            var saved=new MarkerLibrary();
            Check(dialog.DialogResult==DialogResult.OK&&saved.Names.Count()==6&&saved.Get("Contrôle").Encode()==blue.Encode()&&
                saved.Get("Guide").Encode()==blue.Encode()&&saved.Get("Navigation").Encode()==green.Encode()&&
                saved.Get("Navigation (2)").Encode()==blue.Encode()&&saved.Get("Validation").Encode()==green.Encode()&&
                saved.Get("Repère rouge").Encode()==MarkerStyle.Standard.Encode(),"résultat du lot et des exceptions après réouverture");
            dialog.Close();
        }
        ImportReplacement(book,"Contrôle",green);
        ImportReplacement(book,"Contrôle",blue);
        foreach(bool settings in new[]{false,true}){
            using(var editor=new MarkerWindow(MarkerStyle.Standard,settings)){
                editor.Show(parent);await Task.Delay(170);
                var menu=Field<ToolStripMenuItem>(editor,"undoImport");
                var presets=Field<ComboBox>(editor,"presets");
                Check(menu.Enabled,"annulation disponible après réouverture");
                presets.SelectedItem="Contrôle";
                ConfirmUndo(editor,original,settings);
                Check(settings?!menu.Enabled&&editor.Result.Encode()==green.Encode()&&presets.Items.Count==5:
                    menu.Enabled&&editor.Result.Encode()==blue.Encode()&&presets.Items.Count==7,
                    settings?"liste et aperçu restaurés après confirmation":"retour sans modification de la bibliothèque");
                editor.Close();
            }
        }
    }
    static async Task TransferVisual(Form parent){
        string original=Environment.CurrentDirectory;
        string root=Directory.CreateDirectory(Path.GetFullPath("partage-"+Guid.NewGuid().ToString("N"))).FullName;
        var blue=new MarkerStyle(Color.FromArgb(0,105,185),Color.FromArgb(12,89,145),Color.White,true,5,140);
        var green=new MarkerStyle(Color.Teal,Color.DarkGreen,Color.White,true,3,115);
        string file=Path.Combine(root,"styles.cbstyles");
        try{
            Environment.CurrentDirectory=Directory.CreateDirectory(Path.Combine(root,"source")).FullName;
            var sender=new MarkerLibrary();
            sender.Create("Guide bleu",blue);sender.Create("Validation",green);
            sender.Create("Repère rouge",MarkerStyle.Standard);sender.Create("Usage personnel",blue);
            using(var export=new MarkerExchangeWindow(sender,sender.ExportList(),false,"Guide bleu")){
                export.Show(parent);await Task.Delay(320);
                Check(Field<Button>(export,"allConflicts")==null,"commande collective absente à l’export");
                Check(export.Selection().Single().Name=="Guide bleu","export limité par défaut au style choisi");
                export.SelectStyles(false);
                Check(!Field<Button>(export,"accept").Enabled,"export désactivé sans sélection");
                export.SelectStyles(true);
                var grid=Field<DataGridView>(export,"grid");
                grid.Rows[2].Cells[0].Value=false;
                Check(export.Count==3&&export.Selection().All(e=>e.Name!="Usage personnel"),"export partiel de la grille");
                await Task.Delay(250);
                using(var image=await new Source(Target.Demo(export.Handle),false).Take(true,null,false))
                    image.Image.Save(Path.Combine(original,"styles-export.png"),ImageFormat.Png);
                MarkerLibrary.Export(file,export.Selection());export.Close();
            }
            Environment.CurrentDirectory=Directory.CreateDirectory(Path.Combine(root,"destination")).FullName;
            using(var editor=new MarkerWindow(MarkerStyle.Standard,true)){
                editor.Show(parent);await Task.Delay(200);
                var menu=Field<ContextMenuStrip>(editor,"styleMenu");
                Check(Field<Button>(editor,"manage").Enabled&&menu.Items[5].Enabled&&!menu.Items[4].Enabled&&!menu.Items[2].Enabled,
                    "import accessible en l’absence de style");
                editor.Close();
            }
            var target=new MarkerLibrary();
            target.Create("Guide bleu",green);target.Create("Repère rouge",MarkerStyle.Standard);
            var rows=target.PreviewImport(file);
            using(var dialog=new MarkerExchangeWindow(target,rows,true)){
                dialog.Show(parent);await Task.Delay(350);
                var grid=Field<DataGridView>(dialog,"grid");
                Check(Field<Button>(dialog,"allConflicts")==null,"choix individuel seul pour un conflit unique");
                Check(dialog.Count==2&&grid.Rows[1].ReadOnly&&grid.Rows[0].Cells[2].Value.ToString()=="Guide bleu (2)",
                    "aperçu des copies et des doublons");
                dialog.SelectStyles(false);dialog.SelectStyles(true);
                Check(dialog.Count==2&&!dialog.Selection().Any(e=>e.Skipped),"doublons exclus de la sélection globale");
                var confirm=Field<Button>(dialog,"accept");
                Check(Field<PictureBox>(dialog,"localPreview").Visible&&Field<PictureBox>(dialog,"preview").Visible,
                    "comparaison des deux styles");
                ChooseImport(grid,0,I18n.T("Conserver"));
                Check(dialog.Selection().Single().Name=="Validation"&&!(bool)grid.Rows[0].Cells[0].Value,
                    "conserver exclut le style entrant");
                ChooseImport(grid,0,I18n.T("Remplacer"));
                Check(dialog.Count==2&&dialog.Selection()[0].Action==MarkerAction.Replace&&confirm.Text.Contains("(1)")&&
                    grid.Rows[0].Cells[2].Value.ToString()=="Guide bleu","remplacement explicite et nombre visible");
                dialog.SelectStyles(false);dialog.SelectStyles(true);
                Check(dialog.Selection()[0].Action==MarkerAction.Copy,"une sélection globale ne réactive pas un remplacement");
                ChooseImport(grid,0,I18n.T("Créer une copie"));
                grid.CurrentCell=grid.Rows[0].Cells[1];
                await Task.Delay(180);
                using(var image=await new Source(Target.Demo(dialog.Handle),false).Take(true,null,false))
                    image.Image.Save(Path.Combine(original,"styles-import.png"),ImageFormat.Png);
                Field<Button>(dialog,"accept").PerformClick();
                Check(dialog.DialogResult==DialogResult.OK&&new MarkerLibrary().Get("Guide bleu (2)").Encode()==blue.Encode(),
                    "confirmation de l’import et conservation des réglages");
                dialog.Close();
            }
            using(var dialog=new MarkerExchangeWindow(target,target.PreviewImport(file),true)){
                dialog.Show(parent);await Task.Delay(180);
                Check(!Field<Button>(dialog,"accept").Enabled&&dialog.Count==0,"réimport entièrement identique bloqué");
                ChooseImport(Field<DataGridView>(dialog,"grid"),0,I18n.T("Remplacer"));
                ((Button)dialog.CancelButton).PerformClick();
                Check(dialog.DialogResult==DialogResult.Cancel&&new MarkerLibrary().Get("Guide bleu").Encode()==green.Encode(),
                    "annulation du remplacement sans écriture");
                dialog.Close();
            }
            using(var dialog=new MarkerExchangeWindow(target,target.PreviewImport(file),true)){
                dialog.Show(parent);await Task.Delay(180);
                ChooseImport(Field<DataGridView>(dialog,"grid"),0,I18n.T("Remplacer"));
                Field<Button>(dialog,"accept").PerformClick();
                var saved=new MarkerLibrary();
                Check(dialog.DialogResult==DialogResult.OK&&saved.Names.Count()==4&&saved.Get("Guide bleu").Encode()==blue.Encode(),
                    "remplacement du style initial après un premier import en copie");
                dialog.Close();
            }
            await ConflictVisual(parent,root,original,blue,green);
        }finally{Environment.CurrentDirectory=original;}
    }
    static async Task Visual(Form parent){
        await TransferVisual(parent);
        using(var editor=new MarkerWindow(MarkerStyle.Standard,true)){
            editor.Show(parent);await Task.Delay(350);
            Field<ColorField>(editor,"ring").Value=Color.FromArgb(0,105,185);
            Field<ColorField>(editor,"fill").Value=Color.FromArgb(12,89,145);
            Field<NumericUpDown>(editor,"size").Value=140;
            Field<NumericUpDown>(editor,"width").Value=5;
            Check(editor.Result.Percent==140&&editor.Result.Thickness==5&&editor.Result.Ink==Color.White,"aperçu et contraste du badge");
            var badgeSize=Field<NumericUpDown>(editor,"size");
            var maskField=Field<ColorField>(editor,"mask");
            Check(badgeSize.Bottom<maskField.Top&&badgeSize.Left==maskField.Left,"alignement de la taille et du masque");
            var save=Field<Button>(editor,"saveAs");
            var name=Field<TextBox>(editor,"styleName");
            var presets=Field<ComboBox>(editor,"presets");
            var manage=Field<Button>(editor,"manage");
            save.PerformClick();
            Check(name.Visible&&!save.Enabled&&manage.Text==I18n.T("Annuler"),"saisie du nom et validation du champ vide");
            name.Text="Guide bleu";
            await Task.Delay(350);
            using(var image=await new Source(Target.Demo(editor.Handle),false).Take(true,null,false))image.Image.Save("style-repere.png",ImageFormat.Png);
            save.PerformClick();
            Check(presets.Text=="Guide bleu"&&manage.Enabled&&new MarkerLibrary().Get("Guide bleu").Percent==140,
                "création du style depuis l’aperçu");
            save.PerformClick();name.Text="Brouillon";manage.PerformClick();
            Check(!name.Visible&&new MarkerLibrary().Names.Count()==1,"annulation de la création d’un style");
            var menu=Field<ContextMenuStrip>(editor,"styleMenu");
            menu.Items[1].PerformClick();name.Text="Bleu";save.PerformClick();
            Check(presets.Text=="Bleu"&&new MarkerLibrary().Get("Bleu").Percent==140,"renommage dans le gestionnaire");
            menu.Items[1].PerformClick();name.Text="Guide bleu";save.PerformClick();
            await Task.Delay(350);
            using(var image=await new Source(Target.Demo(editor.Handle),false).Take(true,null,false))image.Image.Save("annotations.png",ImageFormat.Png);
            Field<CheckBox>(editor,"automatic").Checked=false;
            Field<ColorField>(editor,"number").Value=Color.Gold;
            Check(editor.Result.Ink.ToArgb()==Color.Gold.ToArgb(),"couleur manuelle du numéro");
            editor.Close();
        }
        Check(MarkerStyle.Preferred.Encode()==MarkerStyle.Standard.Encode(),"annulation des préférences");
        using(var editor=new MarkerWindow(MarkerStyle.Standard,true)){
            editor.Show(parent);await Task.Delay(120);
            Field<ColorField>(editor,"mask").Value=Color.DarkSlateGray;
            Field<ComboBox>(editor,"presets").SelectedItem="Guide bleu";
            Check(editor.Result.Percent==140&&Field<ColorField>(editor,"mask").Value.ToArgb()==Color.DarkSlateGray.ToArgb(),
                "réouverture et chargement sans changer le masque");
            Field<ComboBox>(editor,"presets").SelectedIndex=0;
            Check(editor.Result.Percent==100,"retour aux réglages d’ouverture");
            editor.Close();
        }
        var folder=Sample(Path.GetFullPath("demo-ui-"+Guid.NewGuid().ToString("N")),false);
        using(var window=new SortWindow()){
            if(!window.LoadSession(folder,parent))throw new Exception("Échec du chargement");
            ((Label)typeof(SortWindow).GetField("location",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(window)).Text=@"C:\Captures\Session_Demonstration";
            window.Show();await Task.Delay(150);window.Hide();window.Show();
            var grid=(DataGridView)typeof(SortWindow).GetField("grid",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(window);
            var results=(Button)typeof(SortWindow).GetField("results",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(window);
            for(int i=0;i<80&&(!results.CanSelect||Field<PictureBox>(window,"picture").Image==null);i++)
                await Task.Delay(50);
            if(!results.CanSelect)throw new Exception("Bouton de tri indisponible");
            EditMarkers(window,1,135,true);
            Check(Field<MarkerPlan>(window,"draft").Base.Percent==135&&MarkerStyle.Preferred.Percent==100,
                "modification des repères limitée à la session");
            EditMarkers(window,1,100,true,false,true);
            grid.CurrentCell=grid.Rows[2].Cells[1];
            grid.ClearSelection();
            foreach(int i in new[]{0,2,4})grid.Rows[i].Selected=true;
            EditMarkers(window,3,145);
            await Task.Delay(520);
            var proposed=Field<MarkerPlan>(window,"draft");
            Check(new[]{1,3,5}.All(n=>proposed.For(n).Percent==145)&&!proposed.Custom(2)&&!proposed.Custom(4)&&
                grid.SelectedRows.Count==3&&window.Count==12,"sélection disjointe sans modifier le tri");
            using(var image=await new Source(Target.Demo(window.Handle),false).Take(true,null,false))image.Image.Save("reperes-selection.png",ImageFormat.Png);
            grid.ClearSelection();grid.Rows[2].Selected=true;
            EditMarkers(window,1,125,false,true);
            Check(proposed.For(3).Percent==145,"annulation du style individuel");
            EditMarkers(window,1,100,false,false,true);
            Check(!proposed.Custom(3)&&proposed.Custom(1)&&proposed.Custom(5),"restauration individuelle par l’éditeur");
            grid.Rows[0].Selected=true;grid.Rows[4].Selected=true;
            EditMarkers(window,3,100,false,false,true);
            Check(!proposed.HasCustom,"restauration d’une sélection de styles différents");
            grid.ClearSelection();grid.Rows[2].Selected=true;
            grid.Rows[2].Cells[0].Value=false;
            Check(!Field<Button>(window,"markers").Enabled,"ligne exclue du tri ignorée par les repères");
            grid.Rows[2].Cells[0].Value=true;
            Check(Field<Button>(window,"markers").Enabled,"repères disponibles après réintégration");
            results.PerformClick();
            Check(window.Count==10,"retirer deux résultats");
            grid.Rows[3].Cells[0].Value=false;
            grid.CurrentCell=grid.Rows[4].Cells[0];
            Check(window.Count==9&&grid.Rows[4].Cells[2].Value.ToString()=="0003","mise à jour de la grille");
            await Task.Delay(750);
            var info=(Label)typeof(SortWindow).GetField("info",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(window);
            Check(info.Text.Contains("0003_repere.png"),"aperçu correspondant à la sélection");
            using(var image=await new Source(Target.Demo(window.Handle),false).Take(true,null,false))image.Image.Save("tri.png",ImageFormat.Png);
            var box=(CheckBox)typeof(SortWindow).GetField("badges",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(window);
            Check(box.Checked&&box.Width>=box.GetPreferredSize(Size.Empty).Width&&box.Height>=box.Font.Height,"option de numérotation visible à l’échelle de la fenêtre");
            box.Checked=false;await Task.Delay(180);box.Checked=true;await Task.Delay(220);
            Check(box.Checked,"réactivation de la numérotation");
            var session=new CaptureSession(folder);
            CropPlan plan=null;
            using(var shot=session.Rows[4].Clean())
            using(var frame=new CropWindow(shot,null,session.Rows[4].Name)){
                frame.Show(window);await Task.Delay(250);
                var canvas=(CropCanvas)typeof(CropWindow).GetField("canvas",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(frame);
                var view=canvas.View;
                var a=Point.Round(new PointF(view.X+view.Width*0.09f,view.Y+view.Height*0.14f));
                var b=Point.Round(new PointF(view.X+view.Width*0.87f,view.Y+view.Height*0.81f));
                Mouse(canvas,"OnMouseDown",b);Mouse(canvas,"OnMouseMove",a);Mouse(canvas,"OnMouseUp",a);
                Check(Math.Abs(canvas.Frame.X-64)<=1&&Math.Abs(canvas.Frame.Top-57)<=1&&Math.Abs(canvas.Frame.Width-554)<=2,"sélection inverse et mise à l’échelle");
                var all=(Button)typeof(CropWindow).GetField("all",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(frame);
                canvas.SelectFrame(new Rectangle(300,10,360,360));
                Check(!all.Enabled,"cadre sans le clic détecté");
                canvas.SelectFrame(new Rectangle(45,34,620,333));await Task.Delay(250);
                using(var image=await new Source(Target.Demo(frame.Handle),false).Take(true,null,false))image.Image.Save("recadrage.png",ImageFormat.Png);
                all.PerformClick();
                Check(frame.ForAll&&frame.Result.Frame==canvas.Frame,"application du cadre à la session");
                plan=frame.Result;
            }
            await window.SetCrop(4,plan,true);
            Action update=()=>typeof(SortWindow).GetMethod("Renumber",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(window,null);
            update();
            var apply=(Button)typeof(SortWindow).GetField("apply",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(window);
            Check(!apply.Enabled&&grid.CurrentRow.Index==11&&grid.Rows[11].Cells[2].Value.ToString()=="!","conflit de recadrage sélectionné et validation bloquée");
            await window.SetCrop(11,null,false);update();
            grid.CurrentCell=grid.Rows[4].Cells[0];await Task.Delay(500);
            Check(apply.Enabled&&info.Text.Contains("620 × 333"),"exception individuelle et aperçu du résultat");
            using(var image=await new Source(Target.Demo(window.Handle),false).Take(true,null,false))image.Image.Save("apercu-recadrage.png",ImageFormat.Png);
            var clear=(Button)typeof(SortWindow).GetField("clearCrops",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(window);
            clear.PerformClick();
            await Task.Delay(350);
            Check(info.Text.Contains("710 × 405")&&!clear.Enabled,"annulation des cadres sans perte du tri");
            // Exercise the real modal path and the numeric margin editor on the demo only.
            using(var timer=new System.Windows.Forms.Timer{Interval=120}){
                timer.Tick+=(sender,e)=>{
                    var dialog=Application.OpenForms.OfType<CropWindow>().FirstOrDefault();
                    if(dialog==null)return;
                    timer.Stop();
                    var fields=(NumericUpDown[])typeof(CropWindow).GetField("fields",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(dialog);
                    fields[0].Value=20;fields[1].Value=15;
                    var button=(Button)typeof(CropWindow).GetField("all",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(dialog);
                    button.PerformClick();
                };
                timer.Start();
                await (Task)typeof(SortWindow).GetMethod("EditCrop",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(window,null);
                await Task.Delay(500);
                Check(apply.Enabled&&clear.Enabled&&info.Text.Contains("690 × 390"),"édition des marges et application depuis la fenêtre de tri");
                var views=(CropPlan[])typeof(SortWindow).GetField("crops",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(window);
                var exported=new CaptureSession(session.Apply(session.Rows.Select(r=>true).ToArray(),true,true,null,views));
                Check(exported.Rows.All(r=>r.Width==690&&r.Height==390),"marges appliquées à la totalité de la session");
                Check(exported.Rows[11].Click.Value==new Point(684,384),"dernier clic conservé en bordure");
            }
            using(var timer=new System.Windows.Forms.Timer{Interval=220}){
                Exception error=null;
                timer.Tick+=async(sender,e)=>{
                    var dialog=Application.OpenForms.OfType<MaskWindow>().FirstOrDefault();
                    if(dialog==null)return;
                    timer.Stop();
                    try{
                        var canvas=(MaskCanvas)typeof(MaskWindow).GetField("canvas",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(dialog);
                        DrawZones(canvas);
                        var field=(ColorField)typeof(MaskWindow).GetField("tint",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(dialog);
                        Field<Button>(dialog,"pipette").PerformClick();
                        var v=canvas.View;
                        Mouse(canvas,"OnMouseDown",Point.Round(new PointF(v.Left+v.Width*90/710,v.Top+v.Height*130/405)));
                        Check(field.Value.ToArgb()==Color.White.ToArgb(),"pipette sur le fond original sous un masque");
                        canvas.Undo();
                        field.Value=Color.SteelBlue;
                        Check(canvas.Current.Tint.ToArgb()==Color.SteelBlue.ToArgb(),"couleur de la zone sélectionnée");
                        canvas.Recolor(Color.White,true);
                        Check(canvas.Plan().MapZones(new Size(710,405)).All(z=>z.Tint.ToArgb()==Color.White.ToArgb()),"tous les masques de la capture");
                        canvas.Undo();canvas.Undo();
                        Check(canvas.Current.Tint.ToArgb()==Color.Black.ToArgb(),"annulation de la couleur");
                        await Task.Delay(260);
                        using(var image=await new Source(Target.Demo(dialog.Handle),false).Take(true,null,false))image.Image.Save("masquage.png",ImageFormat.Png);
                        var button=(Button)typeof(MaskWindow).GetField("all",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(dialog);
                        button.PerformClick();
                    }catch(Exception ex){error=ex;dialog.Close();}
                };
                timer.Start();
                await (Task)typeof(SortWindow).GetMethod("EditMasks",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(window,null);
                if(error!=null)throw error;
                await Task.Delay(500);
                var masks=(MaskPlan[])typeof(SortWindow).GetField("masks",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(window);
                Check(masks.All(m=>m!=null&&m.Count==2)&&info.Text.Contains((UiSample.In("2 zones","2 areas","2 zonas","2 Bereiche","2 áreas"))),"masquage sur toutes les lignes, y compris décochées");
                var preview=(PictureBox)typeof(SortWindow).GetField("picture",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(window);
                Check(((Bitmap)preview.Image).GetPixel(80,115).ToArgb()==Color.Black.ToArgb(),"aperçu masqué après recadrage");
                using(var image=await new Source(Target.Demo(window.Handle),false).Take(true,null,false))image.Image.Save("apercu-masquage.png",ImageFormat.Png);
                clear.PerformClick();await Task.Delay(450);
                Check(((Bitmap)preview.Image).GetPixel(100,130).ToArgb()==Color.Black.ToArgb(),"masque ancré après annulation du recadrage");
                using(var adjust=new System.Windows.Forms.Timer{Interval=150}){
                    adjust.Tick+=(sender,e)=>{
                        var dialog=Application.OpenForms.OfType<MaskWindow>().FirstOrDefault();
                        if(dialog==null)return;
                        adjust.Stop();
                        var canvas=(MaskCanvas)typeof(MaskWindow).GetField("canvas",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(dialog);
                        canvas.ClearZones();
                        var single=(Button)typeof(MaskWindow).GetField("single",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(dialog);
                        single.PerformClick();
                    };
                    adjust.Start();
                    await (Task)typeof(SortWindow).GetMethod("EditMasks",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(window,null);
                    Check(masks[4]==null&&masks.Count(m=>m!=null)==11,"correction individuelle après masquage de toute la session");
                }
                Array.Clear(masks,0,masks.Length);
                await ReplaceDemo(window,true);
                Check(masks.All(m=>m!=null&&m.TextCount==2)&&info.Text.Contains((UiSample.In("2 textes","2 texts","2 textos","2 Texte","2 textos"))),"deux textes sur la session entière");
                Check(HasGlyphs((Bitmap)preview.Image,new Rectangle(77,118,273,50)),"aperçu des remplacements");
                using(var image=await new Source(Target.Demo(window.Handle),false).Take(true,null,false))
                    image.Image.Save("apercu-remplacement.png",ImageFormat.Png);
                await ReplaceDemo(window,false);
                Check(masks.Select((m,i)=>m.MapZones(new Size(710,405)).First().Value==(i==4?(UiSample.In("Profil de Durand DUPONT (test)","Durand DUPONT (test)","Durand DUPONT (test)","Durand DUPONT (test)","Durand DUPONT (test)")):(UiSample.In("Profil de Durand DUPONT","Durand DUPONT","Durand DUPONT","Durand DUPONT","Durand DUPONT")))).All(x=>x),
                    "seule la capture sélectionnée change de texte");
                Array.Clear(masks,0,masks.Length);
            }
            window.Close();
        }
    }
    static void CheckPlacement(){
        var key=SourceLink.Token("secondaire");
        var area=new Rectangle(-1920,-1080,1920,1040);
        var original=new Rectangle(-1770,-950,900,610);
        var layout=new WindowMemory(key,area,original,96,true);
        Check(layout.Save(),"enregistrement de la géométrie locale");
        var loaded=WindowMemory.Load();
        Check(loaded.Monitor==key&&loaded.Maximized&&loaded.Fit(area,96,Size.Empty,true)==original,
            "restauration exacte à coordonnées négatives et état maximisé");
        Check(loaded.Fit(new Rectangle(2000,80,1920,1040),96,Size.Empty,true)==new Rectangle(2150,210,900,610),
            "écran réorganisé et déplacement de la barre des tâches");
        Check(loaded.Fit(new Rectangle(0,0,3840,2080),192,Size.Empty,true)==new Rectangle(300,260,1800,1220),
            "passage de 100 à 200 pour cent en gardant la position relative");
        Check(loaded.Fit(new Rectangle(0,0,1600,900),96,Size.Empty,false)==new Rectangle(350,145,900,610),
            "centrage sur un autre écran en cas de déconnexion");
        Check(loaded.TargetScreen().Primary,"écran principal pour une identité introuvable");
        var small=new Rectangle(-500,200,500,400);
        Check(loaded.Fit(small,192,new Size(1240,990),false)==small,"bureau plus petit que la taille minimale");
        var edge=new WindowMemory(key,area,new Rectangle(-2000,-140,300,200),96,false);
        Check(edge.Fit(area,96,new Size(640,525),true)==new Rectangle(-1920,-565,640,525),
            "fenêtre partiellement hors écran et taille minimale");
        var content=LocalPreference.Read(WindowMemory.FileName,192);
        foreach(var value in new[]{"",new string('x',200),"1|invalide",content.Replace("|96|","|99999999999|"),
            content.Replace("|900|","|-900|"),content.Replace("|610|1","|610|2")}){
            Check(LocalPreference.Write(WindowMemory.FileName,value)&&WindowMemory.Load()==null,"préférence invalide ignorée");
        }
        LocalPreference.Write(WindowMemory.FileName,"");
    }
    static void LogWindow(Form form,string phase){
        using(var g=form.CreateGraphics())
            Console.WriteLine("{0} {1} {2} {3} normal={4} min={5} dpi={6} graphics={7}",phase,
                Screen.FromControl(form).DeviceName,form.WindowState,form.Bounds,form.RestoreBounds,form.MinimumSize,
                WindowMemory.Dpi(form),g.DpiX);
    }
    static async Task PlacementVisual(Form host){
        CheckPlacement();
        var target=Target.Demo(host.Handle);
        foreach(var screen in Screen.AllScreens.OrderBy(x=>x.Primary)){
            var area=screen.WorkingArea;
            Console.WriteLine("Écran "+screen.DeviceName+" "+area);
            Rectangle normal;
            using(var ui=new Dashboard(target,true)){
                ui.Show(host);
                await Task.Delay(150);
                LogWindow(ui,"départ");
                ui.Bounds=new Rectangle(area.Left+48,area.Top+74,Math.Min(screen.Primary?1698:854,area.Width-80),Math.Min(screen.Primary?1180:600,area.Height-90));
                await Task.Delay(250);
                ui.Size=new Size(Math.Min(screen.Primary?1698:854,area.Width-80),Math.Min(screen.Primary?1180:600,area.Height-90));
                await Task.Delay(200);
                LogWindow(ui,"déplacée");
                normal=ui.Bounds;
                Check(Screen.FromControl(ui).DeviceName==screen.DeviceName,"déplacement sur le moniteur choisi");
                ui.Close();
            }
            using(var ui=new Dashboard(target,true)){
                ui.Show(host);await Task.Delay(300);LogWindow(ui,"rouverte");
                using(var image=await new Source(Target.Demo(ui.Handle),false).Take(true,null,false))
                    image.Image.Save(screen.Primary?"principal.png":"secondaire.png",ImageFormat.Png);
                Check(ui.Bounds==normal&&ui.WindowState==FormWindowState.Normal,"taille et position exactes au redémarrage");
                var panel=(TableLayoutPanel)typeof(Dashboard).GetField("recording",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(ui);
                Check(panel.Controls.Cast<Control>().All(c=>panel.ClientRectangle.Contains(c.Bounds)&&c.Height>10),
                    "options visibles à la mise à l’échelle de l’écran");
                ui.WindowState=FormWindowState.Minimized;await Task.Delay(180);LogWindow(ui,"réduite");
                ui.Close();
            }
            using(var ui=new Dashboard(target,true)){
                ui.Show(host);await Task.Delay(250);LogWindow(ui,"après réduction");
                Check(ui.Bounds==normal&&ui.WindowState==FormWindowState.Normal,"réouverture visible après réduction");
                ui.WindowState=FormWindowState.Maximized;await Task.Delay(250);LogWindow(ui,"maximisée");
                ui.Close();
            }
            using(var ui=new Dashboard(target,true)){
                ui.Show(host);await Task.Delay(350);LogWindow(ui,"après maximisation");
                Check(ui.WindowState==FormWindowState.Maximized&&Screen.FromControl(ui).DeviceName==screen.DeviceName,
                    "maximisation sur le bon écran");
                ui.WindowState=FormWindowState.Normal;await Task.Delay(250);LogWindow(ui,"restaurée");
                Check(ui.Bounds==normal,"rectangle normal conservé après maximisation");
                ui.Close();
            }
        }
        var missing=new WindowMemory(SourceLink.Token("absent"),new Rectangle(-5000,0,4800,3200),
            new Rectangle(-4500,100,1500,1000),144,false);
        missing.Save();
        using(var ui=new Dashboard(target,true)){
            ui.Show(host);await Task.Delay(200);
            Check(Screen.PrimaryScreen.WorkingArea.Contains(ui.Bounds),"repli visible sur l’écran principal");
            ui.Close();
        }
    }
    static void RestartWindow(bool first){
        using(var demo=new Form{ShowInTaskbar=false,Opacity=0})
        using(var ui=new Dashboard(Target.Demo(demo.Handle),true)){
            var screen=Screen.AllScreens.OrderBy(x=>x.Primary).First();
            ui.Shown+=async (sender,e)=>{
                try{
                    await Task.Delay(180);
                    if(first){
                        var area=screen.WorkingArea;
                        ui.Location=new Point(area.Left+57,area.Top+40);
                        await Task.Delay(250);
                        ui.Size=new Size(941,673);
                        await Task.Delay(180);
                        File.WriteAllText("normal.txt",ui.Bounds.ToString());
                    }
                    LogWindow(ui,"processus");
                    Check(Screen.FromControl(ui).DeviceName==screen.DeviceName,"moniteur du processus de test");
                    if(!first)Check(File.ReadAllText("normal.txt")==ui.Bounds.ToString(),"même rectangle après arrêt du processus");
                }catch(Exception ex){Console.WriteLine(ex);Environment.ExitCode=1;}
                ui.Close();
            };
            Application.Run(ui);
        }
    }
    static void OcrLanguageTests(){
        string[] sample={"de-DE","en-US","en-GB","fr-CA","fr-FR"};
        Check(sample.OrderBy(t=>OcrLanguage.Priority(t,"Auto")).First()=="fr-CA","priorité au français en automatique");
        Check(sample.OrderBy(t=>OcrLanguage.Priority(t,"EN-gb")).First()=="en-GB","variante exacte sans distinction de casse");
        Check(sample.Take(3).OrderBy(t=>OcrLanguage.Priority(t,"pt-PT")).First()=="en-US","repli anglais");
        Check(sample.Take(1).OrderBy(t=>OcrLanguage.Priority(t,"Auto")).First()=="de-DE","autre moteur installé");
        Check(OcrLanguage.Load()==OcrLanguage.Auto&&!Directory.Exists(LocalPreference.Folder),"aucune préférence créée à la lecture");
        var installed=OcrLanguage.Installed();
        Check(!OcrLanguage.Save("invalid/tag"),"langue absente refusée");
        if(installed.Length==0)return;
        var fallback=new LocalReader().Language;
        Check(LocalPreference.Write(OcrLanguage.FileName,"zz-ZZ"),"simulation d’une langue désinstallée");
        var reader=new LocalReader();
        Check(reader.Language==fallback&&reader.Fallback&&OcrLanguage.Load()=="zz-ZZ","repli signalé sans écraser la préférence");
        var diagnostic=new StringWriter();
        CommandLine.Execute(new[]{"-check"},diagnostic);
        Check(diagnostic.ToString().Contains("[AVERTISSEMENT] Langue de reconnaissance OCR • "+fallback),"diagnostic du repli");
        Check(OcrLanguage.Save(OcrLanguage.Auto),"rétablissement automatique");
        var folder=OcrTests.Sample();
        var original=Fingerprint(folder);
        foreach(var lang in installed){
            string tag=lang.LanguageTag;
            Check(OcrLanguage.Save(tag),"sélection "+tag);
            var session=new CaptureSession(folder);
            var report=new OcrReport(session.Rows.Count);
            Task.Run(()=>report.Scan(session,System.Threading.CancellationToken.None,(n,total)=>{})).GetAwaiter().GetResult();
            Check(report.Language==tag&&!report.LanguageFallback&&report.Scanned==3&&report.Empty<3,"lecture réelle avec "+tag);
            diagnostic=new StringWriter();
            CommandLine.Execute(new[]{"-check"},diagnostic);
            Check(diagnostic.ToString().Contains("[OK] Langue de reconnaissance OCR • "+tag),"diagnostic "+tag);
        }
        Check(Fingerprint(folder)==original,"images et session inchangées");
        Check(OcrLanguage.Save(OcrLanguage.Auto)&&new LocalReader().Language==fallback,"retour à la priorité automatique");
    }
    static void LanguageTests(){
        Check(I18n.Resolve("Windows","fr-CA")=="fr-FR"&&I18n.Resolve("Windows","fr")=="fr-FR","famille française");
        Check(I18n.Resolve("Windows","en-GB")=="en-US"&&I18n.Resolve("Windows","ja-JP")=="en-US","anglais américain et langue de repli");
        Check(I18n.Resolve("Windows","es-MX")=="es-ES"&&I18n.Resolve("Windows","es")=="es-ES","famille espagnole");
        Check(I18n.Resolve("Windows","de-AT")=="de-DE"&&I18n.Resolve("Windows","de-CH")=="de-DE","famille allemande");
        Check(I18n.Resolve("Windows","pt-BR")=="pt-PT"&&I18n.Resolve("Windows","pt")=="pt-PT","portugais du Portugal");
        Check(I18n.Resolve("fr-FR","en-US")=="fr-FR"&&I18n.Resolve("en-US","fr-FR")=="en-US","choix explicite");
        Check(!Directory.Exists(LocalPreference.Folder),"répertoire de test isolé");
        I18n.Initialize(false);
        Check(I18n.Choice=="Windows"&&!Directory.Exists(LocalPreference.Folder),"nouveau compte sans écriture de diagnostic");
        Check(ThemePreference.Save(AppTheme.Dark),"préférence existante");
        I18n.Initialize(true);
        Check(I18n.Choice=="fr-FR"&&LocalPreference.Read(I18n.FileName,32)=="fr-FR","mise à niveau en français");
        string key=OcrReport.Manual("12345-jdoe").Key;
        var fixture=OcrTests.Sample();
        string original=Fingerprint(fixture);
        Dashboard.State state=null;
        using(var host=new Form()){
            host.CreateControl();
            foreach(var language in new[]{"en-US","es-ES","de-DE","pt-PT","fr-FR","Windows"}){
                using(var ui=new Dashboard(Target.Demo(host.Handle))){
                    if(state!=null)ui.Restore(state);
                    Exception failure=null;
                    ui.Shown+=(s,e)=>ui.BeginInvoke(new Action(()=>{
                        try{
                            string settings=UiSample.In("Paramètres","Settings","Configuración","Einstellungen","Definições");
                            var button=Field<FluentButton>(ui,"preferences");
                            if(state==null){
                                Field<ComboBox>(ui,"mode").SelectedIndex=2;
                                Field<CheckBox>(ui,"follow").Checked=true;
                                button.PerformClick();
                            }
                            Check(button.Current&&button.Text==settings,"navigation et langue de la fenêtre");
                            Check(Field<ComboBox>(ui,"mode").SelectedIndex==2&&Field<CheckBox>(ui,"follow").Checked,"mode et options restaurés");
                            var list=Field<ComboBox>(ui,"languageChoice");
                            Check(list.Visible&&list.Items.Count==6&&list.SelectedIndex==Array.IndexOf(I18n.Choices,I18n.Choice),"sélecteur de langue visible");
                            var recognition=Field<ComboBox>(ui,"ocrChoice");
                            var engines=OcrLanguage.Installed().OrderBy(l=>l.NativeName).ToArray();
                            Check(recognition.Visible&&recognition.Items.Count==engines.Length+1&&recognition.Enabled==(engines.Length>0),
                                "liste des moteurs Windows et choix automatique");
                            if(engines.Length>0){
                                Check(recognition.SelectedIndex==(state==null?0:1),"choix OCR conservé au changement d’interface");
                                recognition.SelectedIndex=language=="Windows"?0:1;
                                typeof(ComboBox).GetMethod("OnSelectionChangeCommitted",BindingFlags.Instance|BindingFlags.NonPublic)
                                    .Invoke(recognition,new object[]{EventArgs.Empty});
                                Check(OcrLanguage.Load()==(language=="Windows"?OcrLanguage.Auto:engines[0].LanguageTag)&&ui.Reopen==null&&
                                    LocalPreference.Read(I18n.FileName,32)==I18n.Choice,"choix OCR immédiat sans réouverture");
                            }
                            list.SelectedIndex=Array.IndexOf(I18n.Choices,language);
                            typeof(ComboBox).GetMethod("OnSelectionChangeCommitted",BindingFlags.Instance|BindingFlags.NonPublic)
                                .Invoke(list,new object[]{EventArgs.Empty});
                        }catch(Exception ex){failure=ex;ui.Close();}
                    }));
                    Application.Run(ui);
                    if(failure!=null)throw failure;
                    state=ui.Reopen;
                    Check(state!=null&&state.Language==language,"réouverture demandée");
                }
                I18n.Initialize(false);
                Check(I18n.Choice==language&&ThemePreference.Load()==AppTheme.Dark,"langue enregistrée et thème conservé");
                var report=OcrReport.Manual("12345-jdoe");
                Check(report.Key==key&&I18n.T(report.Kind)==UiSample.In("Identifiant","User ID","ID de usuario","Benutzer-ID","ID de utilizador"),"clé OCR stable et libellé traduit");
                Check(new CaptureSession(fixture).Rows.Count==3&&Fingerprint(fixture)==original,"relecture de la session sans modification");
                var output=new StringWriter();
                Check(CommandLine.Execute(new[]{"-help"},output)==0&&output.ToString().Contains(UiSample.In("Utilisation","Usage:","Uso:","Aufruf:","Utilização:")),"aide localisée");
            }
        }
    }
    [STAThread] static void Main(string[] args){
        I18n.Select(I18n.French);
        if(args.Length>0&&Array.IndexOf(I18n.Choices,args[0])>=0){
            I18n.Select(args[0]);
            args=args.Skip(1).ToArray();
        }
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        if(args.Length==2&&args[0]=="session"){
            var legacy=new CaptureSession(args[1]);
            var before=Fingerprint(legacy.Folder);
            var all=legacy.Rows.Select(r=>true).ToArray();
            var first=legacy.Rows.First();
            first.Notes.Add(new TextNote{Position=new Point(24,18),Text="Guide"});
            var edited=new CaptureSession(legacy.ApplyMarkers(all,false,true,null,null,null,legacy.Markers,true));
            Check(edited.Rows.Count==legacy.Rows.Count&&edited.Markers.Same(legacy.Markers)&&edited.Choices.SequenceEqual(legacy.Choices),"session et réglages conservés");
            Check(edited.Rows.Select(r=>r.Title).SequenceEqual(legacy.Rows.Select(r=>r.Title)),"titres conservés");
            Check(edited.Rows[0].Notes.Single().Text=="Guide","annotation sur session existante");
            foreach(var r in edited.Rows)using(var shot=r.Clean())Check(shot.Image!=null,"relecture des pixels");
            Check(Fingerprint(legacy.Folder)==before,"aucune écriture dans la session héritée");
            return;
        }
        if(args.Length==1&&args[0]=="ocrlanguage"){OcrLanguageTests();return;}
        if(args.Length==1&&args[0]=="language"){LanguageTests();return;}
        if(args.Length==2&&args[0]=="history"){
            var library=new MarkerLibrary();
            if(args[1]=="save"){
                library.Import(new[]{new MarkerTransfer("Essai 2",MarkerStyle.Standard)});
                Check(library.UndoCount==2,"import repris et nouveau lot enregistrés");
            }else{
                Check(library.UndoCount==2,"historique relu dans un autre processus");
                library.UndoImport(2);
                Check(!new MarkerLibrary().CanUndo&&!library.Names.Any(),"deux lots annulés après redémarrage");
            }
            return;
        }
        if(args.Length==2&&args[0]=="undo"){
            var library=new MarkerLibrary();
            if(args[1]=="save"){
                library.Import(new[]{new MarkerTransfer("Essai",MarkerStyle.Standard)});
                Check(library.CanUndo,"import mémorisé");
            }else{
                library.UndoImport();
                Check(!library.CanUndo&&!new MarkerLibrary().Names.Any(),"annulation après redémarrage");
            }
            return;
        }
        if(args.Length==2&&args[0]=="textundo"){
            var styles=new NoteLibrary();
            var old=new NoteStyle(new TextNote{Face=4,Size=30,Ink=Color.Teal,Transparent=true,Arrow=true});
            if(args[1]=="save"){
                styles.Create("Repère",old);
                var next=new NoteStyle(new TextNote());
                styles.Import(new[]{new StyleTransfer<NoteStyle>("Repère",next,"Repère",old,null,MarkerAction.Replace),
                    new StyleTransfer<NoteStyle>("Aide",next)});
                Check(styles.CanUndo,"annulation de texte mémorisée");
            }else if(args[1]=="extend"){
                Check(styles.UndoCount==1,"import de texte initial retrouvé");
                styles.Import(new[]{new StyleTransfer<NoteStyle>("Suite",old)});
                styles.Import(new[]{new StyleTransfer<NoteStyle>("Suite",new NoteStyle(new TextNote()),"Suite",old,null,MarkerAction.Replace)});
                Check(styles.UndoCount==3,"trois imports de textes enregistrés");
            }else if(args[1]=="history"){
                Check(styles.UndoCount==3&&styles.UndoPreview(2).Single().Name=="Suite","aperçu groupé après redémarrage");
                styles.UndoImport(2);
                Check(!styles.Names.Contains("Suite")&&styles.UndoCount==1,"import initial encore disponible après annulation groupée");
            }else{
                Check(styles.CanUndo&&styles.UndoPreview().Length==2,"annulation de texte retrouvée au redémarrage");
                styles.UndoImport();
                Check(styles.Names.Single()=="Repère"&&styles.Get("Repère").Encode()==old.Encode()&&!new NoteLibrary().CanUndo,
                    "restauration dans un autre processus");
            }
            return;
        }
        if(args.Length==2&&args[0]=="textconflict"){
            if(args[1]=="save")Check(StyleConflictPreference.Text.Save(MarkerAction.Keep)&&StyleConflictPreference.Markers.Save(MarkerAction.Replace),
                "choix distincts enregistrés");
            else Check(StyleConflictPreference.Text.Load()==MarkerAction.Keep&&StyleConflictPreference.Markers.Load()==MarkerAction.Replace,
                "préférences de conflit distinctes relues dans un autre processus");
            return;
        }
        if(args.Length==2&&args[0]=="conflict"){
            if(args[1]=="save")Check(StyleConflictPreference.Markers.Save(MarkerAction.Replace),"préférence enregistrée sur disque");
            else Check(StyleConflictPreference.Markers.Load()==MarkerAction.Replace,"préférence retrouvée dans un autre processus");
            return;
        }
        if(args.Length==1&&args[0]=="textfile"){
            var presets=new NoteLibrary();
            var incoming=presets.PreviewImport("styles.cbtextstyles");
            Check(incoming.All(row=>!row.Skipped&&!row.Conflict),"styles à ajouter");
            presets.Import(incoming);
            var reloaded=new NoteLibrary();
            Check(reloaded.PreviewImport("styles.cbtextstyles").All(row=>row.Skipped&&!row.Conflict),"réouverture sans doublon");
            NoteLibrary.Export("copy.cbtextstyles",reloaded.ExportList().Where(row=>incoming.Any(x=>x.Name==row.Name)).ToArray());
            Check(File.ReadAllBytes("styles.cbtextstyles").SequenceEqual(File.ReadAllBytes("copy.cbtextstyles")),"réexport identique");
            return;
        }
        if(args.Length==2&&args[0]=="notestyles"){
            var presets=new NoteLibrary();
            var sample=new NoteStyle(new TextNote{Size=23,Face=3,Ink=Color.Teal,Transparent=true,Arrow=true});
            if(args[1]=="save")Check(presets.Create("Exemple",sample)=="Exemple","style de texte enregistré");
            else Check(presets.Get("Exemple").Encode()==sample.Encode(),"style de texte retrouvé dans un second processus");
            return;
        }
        if(args.Length==2&&args[0]=="styles"){
            var presets=new MarkerLibrary();
            if(args[1]=="save"){
                presets.Create("Exemple foncé",new MarkerStyle(Color.SteelBlue,Color.Navy,Color.Gold,false,7,160));
                Check(presets.Names.Count()==1,"style créé dans un processus indépendant");
            }else{
                var saved=presets.Get("Exemple foncé");
                Check(!saved.Automatic&&saved.Ink.ToArgb()==Color.Gold.ToArgb()&&saved.Percent==160&&saved.Thickness==7,
                    "style retrouvé au redémarrage");
            }
            return;
        }
        if(args.Length==2&&args[0]=="restart"){RestartWindow(args[1]=="save");return;}
        if(args.Length==2&&args[0]=="theme"){OcrTests.CheckTheme(args[1]);return;}
        if(args.Length>0&&args[0]=="ocr"){Task.Run(()=>OcrTests.ReadDemo()).GetAwaiter().GetResult();return;}
        if(args.Length==0){Run();return;}
        var host=new Form{ShowInTaskbar=false,Opacity=0};
        host.Shown+=async (sender,ev)=>{
            try{
                if(args[0]=="homeui"||args[0]=="allui")await OcrTests.HomeVisual(host);
                if(args[0]=="placement"||args[0]=="allui")await PlacementVisual(host);
                if(args[0]=="profileui")await OcrTests.ProfileLanguageVisual(host);
                else if(args[0]=="zoneui")await AreaVisual();
                else if(args[0]=="textundoui")await TextUndoVisual(host);
                else if(args[0]=="textshareui")await TextExchangeVisual(host);
                else if(args[0]=="stylenoteui")await StyleNoteVisual(host);
                else if(args[0]=="noteui")await NoteVisual(host);
                else if(args[0]=="titleui")await TitleVisual(host);
                else if(args[0]=="triui")await Visual(host);
                else if(args[0]=="resetui")await OcrTests.ResetWindowsVisual(host);
                else if(args[0]=="savewindows"||args[0]=="openwindows")await OcrTests.SecondaryVisual(host,args[0]=="savewindows");
                else if(args[0]=="mixedui")await OcrTests.MixedVisual(host);
                else if(args[0]!="homeui"&&args[0]!="placement"){
                    if(args[0]=="ocrui"||args[0]=="rulesui"){host.Hide();host.Show();}
                    else await Visual(host);
                    if(args[0]!="rulesui")await OcrTests.Visual(host);
                    if(args[0]!="ocrui")await OcrTests.RuleVisual(host);
                }
                File.WriteAllText("tri-test.txt","OK");
            }
            catch(Exception e){Environment.ExitCode=1;File.WriteAllText("tri-test.txt",e.ToString());}
            host.Close();
        };
        Application.Run(host);
    }
}

static class UiSample {
    internal static string In(string fr,string en,string es,string de,string pt){
        switch(I18n.Language){
            case I18n.American:return en;
            case I18n.Spain:return es;
            case I18n.Germany:return de;
            case I18n.Portugal:return pt;
            default:return fr;
        }
    }
}
