using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Threading.Tasks;
using System.Windows.Automation;
using System.Text;
using System.Diagnostics;
using System.Linq;

sealed class Shot : IDisposable {
    public Bitmap Image;
    public Rectangle Area;
    public Point? Click;
    internal bool HasBadge;
    internal string SiteToken;
    internal Stream Stream; // GDI+ needs the backing stream for the lifetime of a decoded PNG.
    public void Dispose(){if(Image!=null)Image.Dispose();if(Stream!=null)Stream.Dispose();}
}

sealed class Source : IDisposable {
    public readonly Target Target;
    readonly ScreenArea region;
    internal bool IsRegion {get{return region!=null;}}
    internal bool Active {get{return IsRegion||Target.Active;}}
    internal bool CanMark(Point p){return Area.Contains(p)&&(IsRegion||Target.UnderPointer(p));}
    internal Source(ScreenArea region){
        this.region=region;Area=region.Bounds;
    }
    public readonly TabScope Tab;
    public Rectangle Area;
    Frames stream;
    Rectangle windowBounds;
    SourceLink[] associations=new SourceLink[0];
    internal string ApplicationToken {get;private set;}
    internal string MatchHint {get;private set;}
    bool readSite;
    Task<string> probe;
    internal void Configure(ProfileStore store){
        readSite=false;ApplicationToken=null;MatchHint=null;
        if(IsRegion)return;
        try{
            associations=store.Links();
            readSite=BrowserSite.Supported(Target.ProcessKey)&&associations.Any(x=>x.Web);
            if(readSite||associations.Any(x=>x.Key==Target.ProcessKey))ApplicationToken=SourceLink.Token(Target.ProcessKey);
        }catch(Exception){MatchHint=I18n.T("Associations OCR illisibles.");}
    }
    async Task<string> ReadSite(){
        if(!readSite)return "";
        if(probe!=null&&!probe.IsCompleted)return null;
        probe=Task.Run(()=>BrowserSite.Read(Target.Handle));
        if(await Task.WhenAny(probe,Task.Delay(1900))!=probe)return null;
        return await probe;
    }
    public Source(Target target,bool tab){
        Target=target;
        if(tab) Tab=new TabScope(target);
    }
    public void Start(){
        if(IsRegion){region.Check();return;}
        Target.Check(allowMinimized:Tab==null);
        Dispose();
        if(Tab==null&&Target.Minimized)return;
        if(Tab==null){
            var bounds=Target.WindowBounds();
            // The host can expose different DWM and WGC borders. Keep the exact preview origin.
            if(!Target.Hosted||Area.IsEmpty||bounds!=windowBounds)Area=bounds;
            windowBounds=bounds;
        }
        stream=new Frames(Target.Handle);
    }
    public void Dispose(){
        if(stream!=null)stream.Dispose();
        stream=null;
        Buffered=false;
    }
    internal bool NeedsRestart {get{return !IsRegion&&stream==null;}}
    internal bool NeedsTabFit {get{return Tab!=null&&(stream==null||windowBounds!=Target.WindowBounds());}}
    // Keep the original tab identity. Never scale the previous pixels or fall back to the full window.
    internal async Task FitTab(Func<bool> current){
        Dispose();
        var before=Target.WindowBounds();
        var next=await Task.Run(()=>Tab.Inspect(Target.Handle,false));
        if(!current())return;
        if(before!=Target.WindowBounds()||!before.Contains(next))throw new FrameChangedException();
        Area=next;windowBounds=before;
        Start();
    }
    internal void AlignWindow(){
        if(IsRegion||Tab!=null)return;
        var current=Target.WindowBounds();
        if(stream==null||current.Size!=windowBounds.Size){Start();return;}
        if(current.Location!=windowBounds.Location){
            Area.Offset(current.Left-windowBounds.Left,current.Top-windowBounds.Top);
            windowBounds=current;
        }
    }
    public bool Buffered {get; private set;}
    public void Update(){
        if(stream!=null) Buffered=stream.Refresh();
    }
    public async Task<Shot> Take(bool preview,Point? point,bool useBuffer){
        if(IsRegion)return region.Read(point);
        Target.Check();
        var before=Target.WindowBounds();
        var siteTask=ReadSite();
        Rectangle doc=Rectangle.Empty;
        if(Tab!=null){
            doc=await Task.Run(()=>Tab.Inspect(Target.Handle,preview));
            if(!preview&&stream==null)throw new FrameChangedException();
            if(doc!=Area||before!=windowBounds)useBuffer=false;
            if(before!=Target.WindowBounds())throw new FrameChangedException();
        }
        if(!preview && !Target.Active) throw new Exception(I18n.T("La fenêtre a perdu le premier plan. Reprenez la session."));
        Bitmap full;
        if(useBuffer && stream!=null && Buffered){
            Buffered=false;
            full=await stream.Read();
        } else {
            using(var fresh=new Frames(Target.Handle)){
                var timer=Stopwatch.StartNew();
                while(!fresh.Refresh()){
                    if(timer.ElapsedMilliseconds>2500) throw new Exception(I18n.T("Aucune image. Vérifiez la fenêtre et les restrictions de capture."));
                    await Task.Delay(20);
                }
                full=await fresh.Read();
            }
        }
        try {
            Target.Check();
            var bounds=Target.Bounds(full.Size);
            var area=bounds;
            if(Tab!=null){
                var after=await Task.Run(()=>Tab.Inspect(Target.Handle,false));
                if(before!=Target.WindowBounds()||doc!=after||!bounds.Contains(doc))throw new FrameChangedException();
                area=doc;
            }
            string site=await siteTask;
            Target.Check();
            if(!preview && !Target.Active) throw new Exception(I18n.T("Premier plan perdu pendant la capture."));
            if(Tab!=null&&before!=Target.WindowBounds())throw new FrameChangedException();
            windowBounds=Target.WindowBounds();
            Area=area;
            if(point.HasValue && !area.Contains(point.Value)) throw new FrameChangedException();
            var crop=new Rectangle(area.Left-bounds.Left,area.Top-bounds.Top,area.Width,area.Height);
            var shot=new Shot{Area=area,Image=full.Clone(crop,PixelFormat.Format32bppRgb)};
            if(ApplicationToken!=null){
                var match=associations.FirstOrDefault(x=>x.Key==site);
                shot.SiteToken=site==null?null:match==null?"":SourceLink.Token(site);
                var link=match??associations.FirstOrDefault(x=>x.Key==Target.ProcessKey);
                MatchHint=(site==null?I18n.T("Site non identifié. "):"")+(link==null?I18n.T("Aucune association OCR reconnue."):
                    (link.Web?I18n.T("OCR par site   •   "):I18n.T("OCR par application   •   "))+link.Name);
            }
            if(point.HasValue)shot.Click=new Point(point.Value.X-area.Left,point.Value.Y-area.Top);
            return shot;
        } finally { full.Dispose(); }
    }
}

class Album : IDisposable {
    readonly FileStream active;
    public void Dispose(){active.Dispose();}
    public readonly string Folder;
    public int Count;
    readonly SessionSource source;
    readonly MarkerStyle style=MarkerStyle.Preferred;
    public Album(string root,string applicationToken=null){
        if(applicationToken!=null)source=new SessionSource(applicationToken);
        Folder=Path.Combine(LocalSession.DirectoryPath(root),"Session_"+DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss_fff")+"_"+Guid.NewGuid().ToString("N").Substring(0,12));
        Directory.CreateDirectory(Path.Combine(Folder,"Originaux"));
        Directory.CreateDirectory(Path.Combine(Folder,"Annotes"));
        File.WriteAllText(Path.Combine(Folder,"Etapes.csv"),"Numero;HeureLocale;Action;X;Y;Largeur;Hauteur\r\n",new UTF8Encoding(true));
        style.Write(Folder);
        active=File.Open(Path.Combine(Folder,"Etapes.csv"),FileMode.Open,FileAccess.Read,FileShare.ReadWrite);
    }
    static void Write(Bitmap b,string path){
        using(var file=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None)) b.Save(file,ImageFormat.Png);
    }
    public static void Mark(Bitmap b,Point p,int n,MarkerStyle style=null,int zoom=1){
        style=style??MarkerStyle.Standard;
        float r=Math.Max(15,Math.Min(34,b.Width/zoom/83f));
        float badge=style.Percent==100?r:r*style.Percent/100f;
        using(var g=Graphics.FromImage(b))
        using(var white=new Pen(Color.White,style.Thickness+3))
        using(var ring=new Pen(style.Ring,style.Thickness))
        using(var paint=new SolidBrush(style.Fill))
        using(var ink=new SolidBrush(style.Ink))
        using(var font=new Font("Segoe UI",badge*.78f,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var center=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center}){
            if(zoom!=1)g.ScaleTransform(zoom,zoom);
            g.SmoothingMode=SmoothingMode.AntiAlias;
            foreach(var pen in new[]{white,ring})g.DrawEllipse(pen,p.X-r,p.Y-r,2*r,2*r);
            float width=Math.Max(badge*1.52f,g.MeasureString(n.ToString(),font).Width+6);
            float x=p.X+1.15f*r+width>b.Width/zoom-4?p.X-1.15f*r-width:p.X+1.15f*r;
            float y=Math.Max(4,Math.Min(b.Height/zoom-badge*1.52f-4,p.Y-badge*.76f));
            var rect=new RectangleF(x,y,width,badge*1.52f);
            g.DrawEllipse(white,x,y,rect.Width,rect.Height);
            g.FillEllipse(paint,rect);
            g.DrawString(n.ToString(),font,ink,rect,center);
        }
    }
    public void Save(Shot shot,string kind){
        int n=Count+1;
        string name=n.ToString("D4")+"_"+kind+".png";
        var b=shot.Image;
        Write(b,Path.Combine(Folder,"Originaux",name));
        if(shot.Click.HasValue)Mark(b,shot.Click.Value,n,style);
        Write(b,Path.Combine(Folder,"Annotes",name));
        var xy=shot.Click.HasValue?shot.Click.Value.X+";"+shot.Click.Value.Y:";";
        File.AppendAllText(Path.Combine(Folder,"Etapes.csv"),string.Format("{0};{1:yyyy-MM-dd HH:mm:ss.fff zzz};{2};{3};{4};{5}\r\n",n,DateTimeOffset.Now,kind,xy,b.Width,b.Height),Encoding.UTF8);
        Count=n;
        if(source!=null){
            source.Add(shot.SiteToken);
            source.Save(Folder);
        }
    }
}
