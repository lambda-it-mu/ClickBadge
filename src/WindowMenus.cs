using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

partial class Target {
    [StructLayout(LayoutKind.Sequential)]
    struct GuiThreadInfo {
        public int size,flags;
        public IntPtr active,focus,capture,menuOwner,moveSize,caret;
        public Rect caretArea;
    }
    [DllImport("user32.dll")] static extern bool GetGUIThreadInfo(uint thread,ref GuiThreadInfo info);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetClassName(IntPtr hwnd,StringBuilder name,int length);
    [DllImport("user32.dll")] static extern IntPtr GetWindow(IntPtr hwnd,uint command);
    [DllImport("user32.dll")] static extern bool EnumThreadWindows(uint thread,Each callback,IntPtr data);

    // Check both ownership and thread identity. Explorer may host many unrelated windows.
    bool IsTargetMenu(IntPtr candidate){
        if(candidate==IntPtr.Zero||candidate==Handle||!Active||!IsWindowVisible(candidate))return false;
        uint process,menuProcess;
        uint thread=GetWindowThreadProcessId(Handle,out process);
        if(thread==0||process!=pid||GetWindowThreadProcessId(candidate,out menuProcess)!=thread||menuProcess!=pid)return false;
        var name=new StringBuilder(96);
        GetClassName(candidate,name,name.Capacity);
        if(name.ToString()=="#32768"){
            var info=new GuiThreadInfo{size=Marshal.SizeOf(typeof(GuiThreadInfo))};
            return GetGUIThreadInfo(thread,ref info)&&(info.flags&0x10)!=0&&info.menuOwner!=IntPtr.Zero
                &&GetAncestor(info.menuOwner,2)==Handle;
        }
        return ProcessKey=="app:explorer.exe"&&name.ToString()=="Microsoft.UI.Content.PopupWindowSiteBridge"
            &&GetWindow(candidate,4)==Handle;
    }
    List<IntPtr> Menus(Rectangle bounds){
        var menus=new List<IntPtr>();
        uint process;
        var thread=GetWindowThreadProcessId(Handle,out process);
        if(thread==0||pid!=process)return menus;
        EnumThreadWindows(thread,(h,data)=>{
            Rect box;
            if(IsTargetMenu(h)&&GetWindowRect(h,out box)&&bounds.IntersectsWith(box.Bounds)
                &&box.Bounds.Width>=60&&box.Bounds.Height>=20)menus.Add(h);
            return menus.Count<4;
        },IntPtr.Zero);
        menus.Reverse();
        return menus;
    }
    internal async Task IncludeMenus(Shot shot,bool right,Func<bool> current){
        // Keep the click image as a fallback. Most context menus open on button release.
        if(right){
            var held=Stopwatch.StartNew();
            while((Control.MouseButtons&MouseButtons.Right)!=0&&held.ElapsedMilliseconds<1800){
                if(!current()||!Active)return;
                await Task.Delay(20);
            }
        }
        if(!current()||!Active)return;
        var bounds=shot.Area;
        var originalWindow=WindowBounds();
        var menus=Menus(bounds);
        if(right){
            var wait=Stopwatch.StartNew();
            int timeout=ProcessKey=="app:explorer.exe"?2000:480;
            while(menus.Count==0&&wait.ElapsedMilliseconds<timeout){
                await Task.Delay(35);
                if(!current()||!Active)return;
                menus=Menus(bounds);
            }
            if(menus.Count==0)return;
            await Task.Delay(ProcessKey=="app:explorer.exe"?250:150); // let the opening animation finish
            if(!current()||!Active)return;
            menus=Menus(bounds);
        }
        foreach(var menu in menus){
            Rect box;
            if(!current()||!IsTargetMenu(menu)||!GetWindowRect(menu,out box))continue;
            var area=box.Bounds;
            if(!CanInclude(bounds,area))continue;
            try{
                using(var frames=new Frames(menu)){
                    var wait=Stopwatch.StartNew();
                    while(!frames.Refresh()){
                        if(!current()||!IsTargetMenu(menu)||wait.ElapsedMilliseconds>=360)return;
                        await Task.Delay(15);
                    }
                    using(var image=await frames.Read(true)){
                        if(!current()||!IsTargetMenu(menu)||!GetWindowRect(menu,out box)||area!=box.Bounds
                            ||image.Size!=area.Size||WindowBounds()!=originalWindow)continue;
                        AddMenu(shot,area,image);
                    }
                }
            }catch(COMException){} // the user may have dismissed the popup
            catch(UnauthorizedAccessException){}
            catch(FrameChangedException){}
            catch(ArgumentException){}
            catch(InvalidOperationException){}
        }
    }
    internal static bool CanInclude(Rectangle bounds,Rectangle menu){
        if(menu.Width<=0||menu.Height<=0||!bounds.IntersectsWith(menu))return false;
        var union=Rectangle.Union(bounds,menu);
        return union.Width>0&&union.Height>0&&(long)union.Width*union.Height<=64000000L;
    }
    internal static void AddMenu(Shot shot,Rectangle area,Bitmap menu){
        if(!CanInclude(shot.Area,area)||menu.Size!=area.Size)return;
        var union=Rectangle.Union(shot.Area,area);
        int dx=shot.Area.Left-union.Left,dy=shot.Area.Top-union.Top;
        if(union!=shot.Area){
            // No desktop pixels, even for the parts of a menu outside the selected window.
            var expanded=new Bitmap(union.Width,union.Height,PixelFormat.Format32bppRgb);
            try{
                using(var g=Graphics.FromImage(expanded)){
                    g.Clear(Color.FromArgb(235,238,242));
                    g.DrawImageUnscaled(shot.Image,dx,dy);
                }
            }catch{expanded.Dispose();throw;}
            shot.Image.Dispose();shot.Image=expanded;shot.Area=union;
            if(shot.Click.HasValue)shot.Click=new Point(shot.Click.Value.X+dx,shot.Click.Value.Y+dy);
        }
        using(var g=Graphics.FromImage(shot.Image))g.DrawImageUnscaled(menu,area.Left-union.Left,area.Top-union.Top);
    }
}
