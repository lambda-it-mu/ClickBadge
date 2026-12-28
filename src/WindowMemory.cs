using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

// Roles identify windows independently of titles, sessions and profile names.
enum WindowRole {
    Accueil, Tri, Recadrage, Masquage, Detection, ChoixCaptures, Profils, Associations,
    Partage, Fusion, AjoutRegle, ModificationRegle, CreationProfil, Renommage,
    Duplication, Suppression, CreationDepuisOcr, Annotations, PartageStyles, Titres, Textes
}

// Store normal bounds relative to the work area (which excludes the taskbar).
// Display names such as DISPLAY2 can be reassigned after docking.
sealed class WindowMemory {
    internal const string FileName="fenetre.txt";
    [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]
    struct DisplayDevice {
        public int Size;
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst=32)] public string Name;
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst=128)] public string Description;
        public int Flags;
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst=128)] public string Id;
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst=128)] public string Key;
    }
    [DllImport("user32.dll",CharSet=CharSet.Unicode,ExactSpelling=true)]
    static extern bool EnumDisplayDevicesW(string name,int index,ref DisplayDevice device,int flags);
    [DllImport("user32.dll")] static extern int GetDpiForWindow(IntPtr handle);

    internal static string Identity(Screen screen){
        var info=new DisplayDevice{Size=Marshal.SizeOf(typeof(DisplayDevice))};
        const int EDD_GET_DEVICE_INTERFACE_NAME=1;
        string key=EnumDisplayDevicesW(screen.DeviceName,0,ref info,EDD_GET_DEVICE_INTERFACE_NAME)&&
            !String.IsNullOrEmpty(info.Id)?info.Id:screen.DeviceName;
        return SourceLink.Token(key.ToUpperInvariant());
    }
    internal static int Dpi(Form window){
        int dpi=GetDpiForWindow(window.Handle);
        return dpi>=48&&dpi<=960?dpi:96;
    }
    internal readonly string Monitor;
    internal readonly bool Maximized;
    readonly int dpi;
    readonly Size desktop;
    readonly Rectangle relative;
    internal WindowMemory(string monitor,Rectangle area,Rectangle bounds,int dpi,bool maximized){
        Monitor=monitor;this.dpi=dpi;Maximized=maximized;desktop=area.Size;
        relative=new Rectangle(bounds.Left-area.Left,bounds.Top-area.Top,bounds.Width,bounds.Height);
    }
    internal static string FileFor(WindowRole role){
        return role==WindowRole.Accueil?FileName:"fenetre-"+role.ToString().ToLowerInvariant()+".txt";
    }
    // Only the fixed filenames owned by WindowRole are eligible for reset.
    // Unknown files, links and directories must never be removed.
    internal static int ResetAll(){
        int failures=0;
        foreach(WindowRole role in Enum.GetValues(typeof(WindowRole))){
            try{
                var file=Path.Combine(LocalSession.DirectoryPath(LocalPreference.Folder),FileFor(role));
                if((File.GetAttributes(file)&(FileAttributes.ReparsePoint|FileAttributes.Directory))!=0){
                    failures++;continue;
                }
                File.Delete(file);
            }catch(FileNotFoundException){}catch(DirectoryNotFoundException){}
            catch(IOException){failures++;}
            catch(UnauthorizedAccessException){failures++;}
            catch(System.Security.SecurityException){failures++;}
        }
        return failures;
    }
    internal bool Save(WindowRole role=WindowRole.Accueil){
        string text=String.Format(CultureInfo.InvariantCulture,"1|{0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}",
            Monitor,dpi,desktop.Width,desktop.Height,relative.X,relative.Y,relative.Width,relative.Height,Maximized?1:0);
        return LocalPreference.Write(FileFor(role),text);
    }
    internal static WindowMemory Load(WindowRole role=WindowRole.Accueil){
        string text=LocalPreference.Read(FileFor(role),192);
        if(String.IsNullOrEmpty(text))return null;
        var parts=text.Split('|');
        if(parts.Length!=10||parts[0]!="1"||parts[1].Length!=44)return null;
        try{if(Convert.FromBase64String(parts[1]).Length!=32)return null;}
        catch(FormatException){return null;}
        var n=new int[8];
        for(int i=0;i<n.Length;i++)
            if(!Int32.TryParse(parts[i+2],NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out n[i])||
                n[i]<-131072||n[i]>131072)return null;
        if(n[0]<48||n[0]>960||n[1]<1||n[2]<1||n[5]<1||n[6]<1||n[7]<0||n[7]>1)return null;
        return new WindowMemory(parts[1],new Rectangle(0,0,n[1],n[2]),new Rectangle(n[3],n[4],n[5],n[6]),n[0],n[7]==1);
    }
    internal Screen TargetScreen(){
        return Screen.AllScreens.FirstOrDefault(s=>Identity(s)==Monitor)??Screen.PrimaryScreen;
    }
    static int Position(int offset,int formerSpace,int space){
        if(formerSpace<=0)return space/2;
        return (int)Math.Round(Math.Min(1,Math.Max(0,(double)offset/formerSpace))*space);
    }
    internal Rectangle Fit(Rectangle area,int targetDpi,Size minimum,bool sameMonitor){
        double ratio=(double)targetDpi/dpi;
        int w=Math.Min(area.Width,Math.Max(minimum.Width,(int)Math.Round(relative.Width*ratio)));
        int h=Math.Min(area.Height,Math.Max(minimum.Height,(int)Math.Round(relative.Height*ratio)));
        int dx=area.Width-w,dy=area.Height-h;
        int x=sameMonitor?Position(relative.X,desktop.Width-relative.Width,dx):dx/2;
        int y=sameMonitor?Position(relative.Y,desktop.Height-relative.Height,dy):dy/2;
        return new Rectangle(area.Left+x,area.Top+y,w,h);
    }
}

partial class FluentForm {
    protected bool resettingPlacement;
    protected Rectangle resetBounds;
    protected void RememberWindow(){
        var saved=WindowMemory.Load(Role);
        bool maximized=false;
        Rectangle normalBeforeMax=Rectangle.Empty;
        if(saved!=null){
            Load+=(s,e)=>{
                var screen=saved.TargetScreen();
                var work=screen.WorkingArea;
                bool same=WindowMemory.Identity(screen)==saved.Monitor;
                // Windows reports the previous monitor DPI until the handle actually moves.
                // Do this while hidden, then use the destination DPI and minimum size.
                for(int pass=0;pass<2;pass++){
                    int dpi=WindowMemory.Dpi(this);
                    Bounds=saved.Fit(work,dpi,MinimumSize,same);
                    FitWindow();
                    if(dpi==WindowMemory.Dpi(this)&&Bounds==saved.Fit(work,dpi,MinimumSize,same))break;
                }
            };
            if(saved.Maximized)Shown+=(s,e)=>WindowState=FormWindowState.Maximized;
        }
        else if(Role!=WindowRole.Accueil){
            Load+=(s,e)=>{
                // On first use, centre on the parent and respect the usable work area.
                var screen=Owner==null?Screen.FromControl(this):Screen.FromControl(Owner);
                var work=screen.WorkingArea;
                var parent=Owner==null?work:Owner.Bounds;
                var initial=Size;
                for(int pass=0;pass<2;pass++){
                    float ratio=WindowMemory.Dpi(this)/(96f*initialScale);
                    int w=Math.Min(work.Width,Math.Max(MinimumSize.Width,(int)Math.Round(initial.Width*ratio)));
                    int h=Math.Min(work.Height,Math.Max(MinimumSize.Height,(int)Math.Round(initial.Height*ratio)));
                    Bounds=new Rectangle(Math.Max(work.Left,Math.Min(work.Right-w,parent.Left+(parent.Width-w)/2)),
                        Math.Max(work.Top,Math.Min(work.Bottom-h,parent.Top+(parent.Height-h)/2)),w,h);
                    FitWindow();
                }
            };
        }
        Resize+=(s,e)=>{
            if(WindowState==FormWindowState.Minimized)return;
            bool previous=maximized;
            maximized=WindowState==FormWindowState.Maximized;
            if(maximized&&!previous)normalBeforeMax=RestoreBounds;
            if(!resettingPlacement&&!maximized&&previous&&!normalBeforeMax.IsEmpty){
                // WinForms can add the primary monitor's non-client frame to the
                // restored size. Do not disturb a drag to a different position.
                var expected=normalBeforeMax;
                BeginInvoke((Action)(()=>{
                    if(!IsDisposed&&WindowState==FormWindowState.Normal&&Location==expected.Location&&
                        Size!=expected.Size&&Screen.FromControl(this).WorkingArea.Contains(expected))
                        Bounds=expected;
                }));
            }
        };
        LocationChanged+=(s,e)=>{if(Visible&&!IsDisposed&&IsHandleCreated)FitWindow();};
        FormClosed+=(s,e)=>{
            var normal=WindowState==FormWindowState.Normal?Bounds:RestoreBounds;
            if(!IsHandleCreated||normal.Width<1||normal.Height<1)return;
            // Do not recreate the preference just by closing the freshly reset dashboard.
            if(!maximized&&normal==resetBounds)return;
            var screen=Screen.FromHandle(Handle);
            var area=screen.WorkingArea;
            var source=Screen.FromRectangle(normal);
            if(source.DeviceName!=screen.DeviceName){
                normal.Offset(area.X-source.WorkingArea.X,area.Y-source.WorkingArea.Y);
            }
            new WindowMemory(WindowMemory.Identity(screen),area,normal,WindowMemory.Dpi(this),maximized).Save(Role);
        };
    }
}
