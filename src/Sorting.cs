using System;
using System.IO;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Globalization;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

// Check existing ancestors from the drive down before creating or reopening a session.
static class LocalSession {
    internal static string DirectoryPath(string input){
        string path=Path.GetFullPath(input);
        if(path.StartsWith(@"\\",StringComparison.Ordinal)||new DriveInfo(Path.GetPathRoot(path)).DriveType==DriveType.Network)
            throw new IOException(I18n.T("Choisissez une session sur un disque local."));
        var chain=new Stack<DirectoryInfo>();
        for(var dir=new DirectoryInfo(path);dir!=null;dir=dir.Parent)chain.Push(dir);
        foreach(var dir in chain){
            FileAttributes attributes;
            try{attributes=File.GetAttributes(dir.FullName);}
            catch(DirectoryNotFoundException){break;}
            catch(FileNotFoundException){break;}
            if((attributes&FileAttributes.ReparsePoint)!=0||(attributes&FileAttributes.Directory)==0)
                throw new IOException(I18n.T("Choisissez un dossier local sans lien ni jonction."));
        }
        return path;
    }
}

// A row is identified by its original number, never by its position in the list.
sealed class CaptureRow {
    public readonly int Number,Width,Height;
    public readonly string Time,Kind,Raw,Marked;
    public readonly Point? Click;
    public readonly bool Present;
    public string Name {get{return FileName(Number);}}
    public string FileName(int id){return id.ToString("D4",CultureInfo.InvariantCulture)+"_"+Kind+".png";}
    readonly MarkerStyle originalStyle;
    internal readonly string SavedTitle;
    internal string Title;
    internal readonly List<TextNote> SavedNotes=new List<TextNote>();
    internal List<TextNote> Notes=new List<TextNote>();
    internal bool NotesChanged {get{return !Notes.Select(n=>n.Encode()).SequenceEqual(SavedNotes.Select(n=>n.Encode()));}}
    internal List<TextNote> InFrame(Rectangle box){
        // Preserve the target of a hidden arrow only while it belongs to the saved frame.
        return Notes.Select(n=>{
            var local=n.Move(-box.X,-box.Y);
            if(!local.Arrow&&!box.Contains(n.Tip))local.Tip=Point.Empty;
            return local;
        }).ToList();
    }
    public CaptureRow(string folder,string line,MarkerPlan markers,bool titled=false){
        string[] f=line.Split(new[]{';'},8);
        if(f.Length!=(titled?8:7))throw new FormatException(I18n.T("Ligne incomplète dans Etapes.csv."));
        Title=SavedTitle=titled?CaptureTitle.Parse(f[7]):"";
        Number=Positive(f[0]);originalStyle=markers.For(Number);Time=f[1];Kind=f[2];
        DateTimeOffset.ParseExact(Time,"yyyy-MM-dd HH:mm:ss.fff zzz",CultureInfo.InvariantCulture);
        if(!new[]{"gauche","droit","repere","manuel","resultat"}.Contains(Kind))
            throw new FormatException(I18n.T("Action inconnue à l’étape ")+Number+".");
        Width=Positive(f[5]);Height=Positive(f[6]);
        if(Kind=="manuel"||Kind=="resultat"){
            if(f[3]!=""||f[4]!="")throw new FormatException(I18n.T("Coordonnées inattendues."));
        }else{
            int x=int.Parse(f[3],NumberStyles.None,CultureInfo.InvariantCulture);
            int y=int.Parse(f[4],NumberStyles.None,CultureInfo.InvariantCulture);
            if(x>=Width||y>=Height)throw new FormatException(I18n.T("Repère hors de l’image."));
            Click=new Point(x,y);
        }
        Raw=Path.Combine(folder,"Originaux",Name);
        Marked=Path.Combine(folder,"Annotes",Name);
        Present=File.Exists(Raw)&&File.Exists(Marked);
    }
    static int Positive(string value){
        int n=int.Parse(value,NumberStyles.None,CultureInfo.InvariantCulture);
        if(n<1)throw new FormatException(I18n.T("Valeur incorrecte dans Etapes.csv."));
        return n;
    }
    public string ActionName {
        get{switch(Kind){
            case "gauche":return I18n.T("Clic gauche");
            case "droit":return I18n.T("Clic droit");
            case "repere":return I18n.T("Repère");
            case "resultat":return I18n.T("Résultat");
            default:return I18n.T("Manuelle");
        }}
    }
    // Bound the file and PNG canvas before GDI+ decoding. Keep the same stream
    // open while decoding so that the header and the pixels come from one file.
    static readonly byte[] PngHeader={137,80,78,71,13,10,26,10,0,0,0,13,73,72,68,82};
    static long Dimension(byte[] data,int offset){
        return ((long)data[offset]<<24)+(data[offset+1]<<16)+(data[offset+2]<<8)+data[offset+3];
    }
    internal Shot ReadImage(bool original){
        string path=original?Raw:Marked;
        LocalSession.DirectoryPath(Path.GetDirectoryName(path));
        if((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw new IOException(I18n.T("Lien image refusé."));
        var shot=new Shot();
        try{
            var file=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
            shot.Stream=file;
            byte[] header=new byte[24];
            if(file.Read(header,0,24)!=24)throw new IOException(I18n.T("En-tête PNG incomplet."));
            if(!header.Take(16).SequenceEqual(PngHeader)||file.Length>256L*1024*1024)
                throw new IOException(I18n.T("Fichier PNG absent, invalide ou trop volumineux."));
            long w=Dimension(header,16),h=Dimension(header,20);
            if(w<1||h<1||w>Width||h>Height||w*h>64000000L||original&&(w!=Width||h!=Height))
                throw new IOException(I18n.T("Dimensions PNG incohérentes ou supérieures à 64 millions de pixels."));
            file.Position=0;
            shot.Image=new Bitmap(file);
            if(shot.Image.Width!=w||shot.Image.Height!=h)throw new IOException(I18n.T("Dimensions PNG incohérentes."));
            return shot;
        }catch{shot.Dispose();throw;}
    }
    // Read pixels, not PNG byte streams. A lossless crop can change the encoding.
    static int[] Pixels(Bitmap b){
        var pixels=new int[checked(b.Width*b.Height)];
        var bits=b.LockBits(new Rectangle(Point.Empty,b.Size),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);
        try{
            for(int y=0;y<b.Height;y++)
                Marshal.Copy(IntPtr.Add(bits.Scan0,y*bits.Stride),pixels,y*b.Width,b.Width);
        }finally{b.UnlockBits(bits);}
        return pixels;
    }
    static Rectangle? Locate(Bitmap whole,int[] part,int w,int h){
        int W=whole.Width,H=whole.Height;
        if(w>W||h>H)return null;
        int[] pixels=Pixels(whole);
        Rectangle? match=null;
        // A sparse comparison rejects candidates cheaply. Require equality of every pixel.
        int[] sample=new int[49];
        for(int i=0;i<49;i++)sample[i]=((i/7)*(h-1)/6)*w+(i%7)*(w-1)/6;
        for(int dy=0;dy<=H-h;dy++)for(int dx=0;dx<=W-w;dx++){
            int start=dy*W+dx;
            bool same=true;
            foreach(int i in sample)if(pixels[start+(i/w)*W+i%w]!=part[i]){same=false;break;}
            if(!same)continue;
            for(int y=0;y<h&&same;y++){
                int a=start+W*y,z=w*y;
                for(int x=0;x<w;x++)if(pixels[a+x]!=part[z+x]){same=false;break;}
            }
            if(!same)continue;
            if(w==W && h==H)return new Rectangle(0,0,w,h);
            if(match.HasValue)throw new InvalidDataException(I18n.T("Recadrage ambigu. Plusieurs zones identiques."));
            match=new Rectangle(dx,dy,w,h);
        }
        return match;
    }
    internal static void Badge(Bitmap image,int number,MarkerStyle style,int zoom=1){
        float size=Math.Max(13,Math.Min(26,image.Width/zoom/88f));
        if(style.Percent!=100)size*=style.Percent/100f;
        using(var g=Graphics.FromImage(image))
        using(var font=new Font("Segoe UI",size,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var fill=new SolidBrush(style.Fill))
        using(var ink=new SolidBrush(style.Ink))
        using(var outline=new Pen(Color.White,3))
        using(var centered=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center}){
            if(zoom!=1)g.ScaleTransform(zoom,zoom);
            g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            float d=Math.Max(size*2,g.MeasureString(number.ToString(),font).Width+10);
            var box=new RectangleF(6,6,d,size*2);
            g.FillEllipse(fill,box);g.DrawEllipse(outline,box);
            g.DrawString(number.ToString(),font,ink,box,centered);
        }
    }
    // Only re-create a known annotation. Never undo edits, e.g. a user-applied mask.
    public Shot Clean(CropPlan crop=null,MaskPlan masks=null){
        using(var original=ReadImage(true))
        using(var annotated=ReadImage(false)){
            var raw=original.Image;
            var marked=annotated.Image;
            int[] p=Pixels(marked);
            Rectangle? region=null;
            if(!Click.HasValue){
                if(SavedNotes.Count==0)region=Locate(raw,p,marked.Width,marked.Height);
                else using(var plain=raw.Clone(new Rectangle(Point.Empty,raw.Size),PixelFormat.Format32bppRgb)){
                    TextNote.Render(plain,SavedNotes);
                    region=Locate(plain,p,marked.Width,marked.Height);
                }
            }
            bool numbered=!region.HasValue;
            if(!region.HasValue){
                using(var expected=raw.Clone(new Rectangle(Point.Empty,raw.Size),PixelFormat.Format32bppRgb)){
                    Draw(expected,Click,Number,true,originalStyle);
                    if(SavedNotes.Count!=0)TextNote.Render(expected,SavedNotes);
                    region=Locate(expected,p,marked.Width,marked.Height);
                }
            }
            if(!region.HasValue)throw new InvalidDataException(I18n.T("Image retouchée ou recadrage non reconnu. Le tri est bloqué pour préserver vos modifications."));
            Rectangle box=region.Value;
            if(crop!=null){
                var part=crop.Region(box.Size);
                part.Offset(box.Location);
                box=part;
            }
            Point? relative=null;
            if(Click.HasValue){
                if(!box.Contains(Click.Value))throw new InvalidDataException(I18n.T("Le cadre exclut le centre du clic. Élargissez-le ou retirez cette capture."));
                relative=new Point(Click.Value.X-box.X,Click.Value.Y-box.Y);
            }
            var image=masks==null?raw.Clone(box,PixelFormat.Format32bppRgb):masks.Render(raw,region.Value,box);
            return new Shot{Image=image,Click=relative,Area=box,HasBadge=numbered};
        }
    }
    public static void Draw(Bitmap image,Point? point,int number,bool badges,MarkerStyle style=null){
        style=style??MarkerStyle.Standard;
        if(point.HasValue)Album.Mark(image,point.Value,number,style);
        else if(badges)Badge(image,number,style);
    }
    public void Write(string stage,int id,bool? badges,StreamWriter csv,CropPlan crop,MaskPlan masks,MarkerStyle style,bool titles,bool strip,List<string> lines){
        using(var s=Clean(crop,masks)){
            var b=s.Image;
            string name=FileName(id);
            if(masks==null&&b.Width==Width&&b.Height==Height)File.Copy(Raw,Path.Combine(stage,"Originaux",name));
            else b.Save(Path.Combine(stage,"Originaux",name),ImageFormat.Png);
            bool add=badges??s.HasBadge;
            var notes=InFrame(s.Area);
            foreach(var note in notes)lines.Add(id.ToString(CultureInfo.InvariantCulture)+"|"+note.Encode());
            if(!NotesChanged&&id==Number&&crop==null&&masks==null&&b.Width==Width&&b.Height==Height&&
               style.Encode()==originalStyle.Encode()&&(s.Click.HasValue||add==s.HasBadge))
                File.Copy(Marked,Path.Combine(stage,"Annotes",name));
            else if(notes.Count==0&&!s.Click.HasValue&&!add)
                File.Copy(Path.Combine(stage,"Originaux",name),Path.Combine(stage,"Annotes",name));
            else{
                Draw(b,s.Click,id,add,style);
                if(notes.Count!=0)TextNote.Render(b,notes);
                b.Save(Path.Combine(stage,"Annotes",name),ImageFormat.Png);
            }
            if(strip||Title.Length!=0||Title!=SavedTitle){
                foreach(string folder in new[]{"Originaux","Annotes"})
                    CaptureTitle.Update(Path.Combine(stage,folder,name),strip?"":Title,strip);
            }
            string coords=s.Click.HasValue?s.Click.Value.X+";"+s.Click.Value.Y:";";
            csv.WriteLine("{0};{1};{2};{3};{4};{5}{6}",id,Time,Kind,coords,b.Width,b.Height,titles?";"+CaptureTitle.Csv(Title):"");
        }
    }
}

sealed class CaptureSession {
    internal bool StripMetadata;
    internal bool TitlesChanged {get{return StripMetadata||Rows.Any(r=>r.Title!=r.SavedTitle);}}
    const string Header="Numero;HeureLocale;Action;X;Y;Largeur;Hauteur";
    public readonly string Folder;
    public readonly List<CaptureRow> Rows=new List<CaptureRow>();
    public readonly bool HasOtherFiles;
    internal readonly SessionSource Source;
    internal readonly MarkerPlan Markers;
    internal MarkerStyle Style {get{return Markers.Base;}}
    internal readonly bool SourceUnreadable,ChoicesUnreadable;
    readonly string[] savedChoices;
    internal string[] Choices {get;private set;}
    internal bool ChoicesChanged {get{return !Choices.SequenceEqual(savedChoices);}}
    internal void SetChoices(string[] choices){
        if(choices.Length!=Rows.Count)throw new ArgumentException();
        Choices=(string[])choices.Clone();
    }
    readonly string snapshot;
    public string Backup {get;private set;}
    static void Ordinary(string path){
        if((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)
            throw new IOException(I18n.T("Les liens et jonctions ne sont pas pris en charge."));
    }
    public CaptureSession(string location){
        string path=LocalSession.DirectoryPath(location);
        var dir=new DirectoryInfo(path);
        if(dir.Name.Equals("Annotes",StringComparison.OrdinalIgnoreCase)||dir.Name.Equals("Originaux",StringComparison.OrdinalIgnoreCase))dir=dir.Parent;
        if(dir==null||dir.Parent==null)throw new IOException(I18n.T("Choisissez le dossier de la session."));
        Folder=dir.FullName.TrimEnd(Path.DirectorySeparatorChar);
        Ordinary(Folder);
        foreach(string name in new[]{"Originaux","Annotes","Etapes.csv"}){
            string item=Path.Combine(Folder,name);
            if(!File.Exists(item)&&!Directory.Exists(item))throw new IOException(I18n.T("Choisissez une session avec Etapes.csv, Originaux et Annotes."));
            Ordinary(item);
        }
        string csv=Path.Combine(Folder,"Etapes.csv");
        if(new FileInfo(csv).Length>16L*1024*1024)throw new IOException(I18n.T("Etapes.csv dépasse 16 Mio."));
        string[] lines=File.ReadAllLines(csv,Encoding.UTF8);
        bool titled=lines.Length>0&&lines[0]==Header+";Titre";
        if(lines.Length<2||(!titled&&lines[0]!=Header))throw new FormatException(I18n.T("Session vide ou format CSV non reconnu."));
        var stored=MarkerPlan.Read(Folder,lines.Length-1);
        Markers=stored??new MarkerPlan(MarkerStyle.Standard);
        int last=0;
        foreach(string line in lines.Skip(1)){
            var row=new CaptureRow(Folder,line,Markers,titled);
            if(row.Number<=last)throw new FormatException(I18n.T("Numéro dupliqué ou ordre incohérent dans Etapes.csv."));
            Rows.Add(row);last=row.Number;
        }
        Markers.Validate(Rows.Select(r=>r.Number));
        var allowed=new HashSet<string>(Rows.Select(r=>r.Name),StringComparer.OrdinalIgnoreCase);
        try{Source=SessionSource.Read(Folder,Rows.Count);}
        catch(Exception){SourceUnreadable=true;}
        string[] recorded=null;
        try{recorded=CaptureProfiles.Read(Folder,Rows.Count);}
        catch(Exception){ChoicesUnreadable=true;}
        savedChoices=recorded??Enumerable.Repeat("",Rows.Count).ToArray();
        SetChoices(savedChoices);
        bool notes=TextNote.Read(Folder,Rows);
        HasOtherFiles=Directory.GetFileSystemEntries(Folder).Length!=3+(notes?1:0)+(stored==null?0:1)+(Source==null?0:1)+(recorded==null?0:1);
        foreach(string sub in new[]{"Originaux","Annotes"})
            foreach(string item in Directory.EnumerateFileSystemEntries(Path.Combine(Folder,sub))){
                Ordinary(item);
                if(!File.Exists(item)||!allowed.Contains(Path.GetFileName(item)))HasOtherFiles=true;
            }
        snapshot=Fingerprint();
    }
    string Fingerprint(){
        var s=new StringBuilder();
        foreach(string dir in new[]{Folder,Path.Combine(Folder,"Originaux"),Path.Combine(Folder,"Annotes")}){
            Ordinary(dir);
            foreach(string p in Directory.EnumerateFileSystemEntries(dir).OrderBy(f=>f,StringComparer.Ordinal)){
                Ordinary(p);
                var info=new FileInfo(p);
                s.Append(p).Append('|').Append(info.LastWriteTimeUtc.Ticks).Append('|').Append(info.Exists?info.Length:-1).AppendLine();
            }
        }
        return s.ToString();
    }
    void Unchanged(){
        LocalSession.DirectoryPath(Folder);
        if(snapshot!=Fingerprint())throw new IOException(I18n.T("Session modifiée depuis l’ouverture. Rechargez-la avant de trier."));
        using(File.Open(Path.Combine(Folder,"Etapes.csv"),FileMode.Open,FileAccess.Read,FileShare.None)){}
    }
    public string Apply(bool[] keep,bool badges,bool copy,Action<int,int> progress,CropPlan[] crops=null,MaskPlan[] masks=null,MarkerStyle style=null){
        return ApplyMarkers(keep,badges,copy,progress,crops,masks,style==null?Markers:new MarkerPlan(style));
    }
    internal string ApplyMarkers(bool[] keep,bool badges,bool copy,Action<int,int> progress,CropPlan[] crops,MaskPlan[] masks,
        MarkerPlan markers,bool preserveOthers=false){
        markers.Validate(Rows.Select(r=>r.Number));
        var outputMarkers=new MarkerPlan(markers.Base);
        if(masks!=null&&masks.Length!=Rows.Count)throw new ArgumentException(I18n.T("Liste de masquage incohérente."));
        if(crops!=null&&crops.Length!=Rows.Count)throw new ArgumentException(I18n.T("Liste de recadrage incohérente."));
        if(keep.Length!=Rows.Count||!keep.Any(k=>k))throw new InvalidOperationException(I18n.T("Conservez au moins une capture."));
        if(!copy&&HasOtherFiles)throw new IOException(I18n.T("La session contient des fichiers supplémentaires. Créez une copie triée."));
        Unchanged();
        var parent=Directory.GetParent(Folder).FullName;
        string token=DateTime.Now.ToString("yyyyMMdd-HHmmss")+"_"+Guid.NewGuid().ToString("N").Substring(0,8);
        string stage=Path.Combine(parent,".tri_"+token);
        string output=copy?Path.Combine(parent,"Session_triee_"+token):Folder;
        string backup=Path.Combine(parent,"Sauvegarde_"+token);
        if(Directory.Exists(stage)||Directory.Exists(backup))throw new IOException(I18n.T("Destination déjà utilisée."));
        int id=0,total=keep.Count(v=>v);
        Directory.CreateDirectory(stage);
        try{
            foreach(string sub in new[]{"Originaux","Annotes"})Directory.CreateDirectory(Path.Combine(stage,sub));
            var lines=new List<string>();
            using(var csv=new StreamWriter(Path.Combine(stage,"Etapes.csv"),false,new UTF8Encoding(true))){
                bool titles=!StripMetadata&&Rows.Where((row,index)=>keep[index]).Any(row=>row.Title.Length!=0);
                csv.WriteLine(Header+(titles?";Titre":""));
                for(int i=0;i<Rows.Count;i++)if(keep[i]){
                    var row=Rows[i];
                    var style=markers.For(row.Number);
                    if(markers.Custom(row.Number))outputMarkers.Set(id+1,style);
                    bool? add=preserveOthers&&style.Encode()==Markers.For(row.Number).Encode()?(bool?)null:badges;
                    try{row.Write(stage,++id,add,csv,crops==null?null:crops[i],masks==null?null:masks[i],style,titles,StripMetadata,lines);}
                    catch(Exception ex){throw new IOException(I18n.T("Étape ")+row.Number+" • "+ex.Message,ex);}
                    if(progress!=null)progress(id,total);
                }
            }
            TextNote.Write(stage,lines);
            outputMarkers.Write(stage);
            if(Source!=null)Source.Save(stage,keep);
            var retained=Choices.Where((idValue,index)=>keep[index]).ToArray();
            CaptureProfiles.Save(stage,retained);
            var completed=new CaptureSession(stage);
            if(!lines.SequenceEqual(completed.Rows.SelectMany(row=>row.Notes.Select(note=>row.Number.ToString(CultureInfo.InvariantCulture)+"|"+note.Encode()))))
                throw new IOException(I18n.T("La copie est incomplète."));
            if(!completed.Rows.Select(r=>r.Title).SequenceEqual(Rows.Where((r,i)=>keep[i]).Select(r=>StripMetadata?"":r.Title)))
                throw new IOException(I18n.T("La copie est incomplète."));
            if(!outputMarkers.Same(completed.Markers))throw new IOException(I18n.T("Styles des repères incomplets."));
            if(completed.ChoicesUnreadable||!retained.SequenceEqual(completed.Choices))throw new IOException(I18n.T("Choix de profils illisibles."));
            if(Source!=null&&completed.Source==null)throw new IOException(I18n.T("Source de la session illisible."));
            if(completed.Rows.Count!=total || completed.Rows.Any(r=>!r.Present))throw new IOException(I18n.T("La copie est incomplète."));
            Unchanged();
            if(copy)Directory.Move(stage,output);
            else{
                // Rename within one volume. The original remains intact under Backup.
                Directory.Move(Folder,backup);
                try{Directory.Move(stage,Folder);}
                catch{
                    try{Directory.Move(backup,Folder);}
                    catch{throw new IOException(I18n.T("Remise en place impossible. La session initiale reste dans ")+backup);}
                    throw;
                }
                Backup=backup;
            }
            return output;
        }catch{
            // Only remove files produced by this run, never the source or its backup.
            try{
                Ordinary(stage);
                foreach(string sub in new[]{"Originaux","Annotes"}){
                    var dir=Path.Combine(stage,sub);
                    if(!Directory.Exists(dir))continue;
                    Ordinary(dir);int j=0;
                    for(int i=0;i<Rows.Count;i++)if(keep[i])File.Delete(Path.Combine(dir,Rows[i].FileName(++j)));
                    Directory.Delete(dir);
                }
                if(Source!=null)File.Delete(Path.Combine(stage,SessionSource.FileName));
                File.Delete(Path.Combine(stage,TextNote.FileName));
                File.Delete(Path.Combine(stage,MarkerStyle.FileName));
                File.Delete(Path.Combine(stage,CaptureProfiles.FileName));
                File.Delete(Path.Combine(stage,"Etapes.csv"));Directory.Delete(stage);
            }catch{ /* A locked staging folder is left for manual recovery. */ }
            throw;
        }
    }
}
