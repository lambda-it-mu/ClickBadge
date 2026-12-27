using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.Graphics;
using Windows.Graphics.Capture;
using Windows.Graphics.DirectX;
using Windows.Graphics.DirectX.Direct3D11;
using Windows.Graphics.Imaging;

sealed class FrameChangedException : Exception {
    internal FrameChangedException():base(I18n.T("La fenêtre a changé de dimensions. Relancez l’aperçu.")){}
}

// This frame pool reads one window through Windows Graphics Capture. ScreenArea handles desktop rectangles.
sealed class Frames : IDisposable {
    [ComImport, Guid("3628e81b-3cac-4c60-b7f4-23ce0e0c3356"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IItemFactory {
        void CreateForWindow(IntPtr window, ref Guid iid, out IntPtr item);
    }
    [DllImport("d3d11.dll", PreserveSig=false)]
    static extern void D3D11CreateDevice(IntPtr adapter,int driver,IntPtr software,uint flags,IntPtr levels,uint count,uint sdk,out IntPtr dev,out int level,out IntPtr ctx);
    [DllImport("d3d11.dll",PreserveSig=false)]
    static extern void CreateDirect3D11DeviceFromDXGIDevice(IntPtr dxgi,out IntPtr device);
    static IDirect3DDevice Device() {
        IntPtr d=IntPtr.Zero, c=IntPtr.Zero, x=IntPtr.Zero, z=IntPtr.Zero;
        int level;
        try {
            try { D3D11CreateDevice(IntPtr.Zero,1,IntPtr.Zero,32,IntPtr.Zero,0,7,out d,out level,out c); }
            catch(COMException) { D3D11CreateDevice(IntPtr.Zero,5,IntPtr.Zero,32,IntPtr.Zero,0,7,out d,out level,out c); }
            Guid guid = new Guid("54ec77fa-1377-44e6-8c32-88fd5f44c84c");
            Marshal.ThrowExceptionForHR(Marshal.QueryInterface(d,ref guid,out x));
            CreateDirect3D11DeviceFromDXGIDevice(x,out z);
            return (IDirect3DDevice)Marshal.GetObjectForIUnknown(z);
        } finally {
            foreach(var p in new[]{z,x,c,d}) if(p!=IntPtr.Zero) Marshal.Release(p);
        }
    }
    internal static bool Supported(){
        if(!GraphicsCaptureSession.IsSupported())return false;
        using(var device=Device())return device!=null;
    }
    IDirect3DDevice dev;
    GraphicsCaptureItem item;
    Direct3D11CaptureFramePool pool;
    GraphicsCaptureSession session;
    SizeInt32 size;
    Direct3D11CaptureFrame last;
    public Frames(IntPtr hwnd) {
        try {
            if(!GraphicsCaptureSession.IsSupported()) throw new Exception(I18n.T("Capture de fenêtre indisponible sur ce poste."));
            var factory=(IItemFactory)WindowsRuntimeMarshal.GetActivationFactory(typeof(GraphicsCaptureItem));
            Guid guid=new Guid("79c3f95b-31f7-4ec2-a464-632ef5d30760");
            IntPtr obj;
            factory.CreateForWindow(hwnd,ref guid,out obj);
            try { item=(GraphicsCaptureItem)Marshal.GetObjectForIUnknown(obj); }
            finally { if(obj!=IntPtr.Zero) Marshal.Release(obj); }
            dev=Device();
            size=item.Size;
            pool=Direct3D11CaptureFramePool.CreateFreeThreaded(dev,DirectXPixelFormat.B8G8R8A8UIntNormalized,4,size);
            session=pool.CreateCaptureSession(item);
            session.IsCursorCaptureEnabled=false;
            session.StartCapture();
        } catch { Dispose(); throw; }
    }
    public bool Refresh() {
        for(int i=0;i<4;i++) {
            var next=pool.TryGetNextFrame();
            if(next==null) break;
            if(last!=null) last.Dispose();
            last=next;
            if(last.ContentSize.Width!=size.Width || last.ContentSize.Height!=size.Height)
                throw new FrameChangedException();
        }
        return last!=null;
    }
    [ComImport, Guid("5b0d3235-4dba-4d44-865e-8f1d0e4fd04d"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IMemoryBufferByteAccess { void GetBuffer(out IntPtr pointer,out uint capacity); }
    public async Task<Bitmap> Read(bool alpha=false) {
        var f=last;
        last=null;
        if(f==null) throw new Exception(I18n.T("Image indisponible."));
        using(f) {
        var op=SoftwareBitmap.CreateCopyFromSurfaceAsync(f.Surface, alpha?BitmapAlphaMode.Premultiplied:BitmapAlphaMode.Ignore);
        while(op.Status==Windows.Foundation.AsyncStatus.Started) await Task.Delay(5);
        using(var sw=op.GetResults())
        using(var locked=sw.LockBuffer(BitmapBufferAccessMode.Read))
        using(var reference=locked.CreateReference()) {
            int w=sw.PixelWidth, h=sw.PixelHeight;
            IntPtr p; uint capacity;
            ((IMemoryBufferByteAccess)reference).GetBuffer(out p,out capacity);
            var plane=locked.GetPlaneDescription(0);
            if(plane.Stride<w*4 || plane.StartIndex+(long)plane.Stride*(h-1)+w*4>capacity) throw new Exception(I18n.T("Format d’image inattendu."));
            var format=alpha?PixelFormat.Format32bppPArgb:PixelFormat.Format32bppRgb;
            var result=new Bitmap(w,h,format);
            using(var bmp=new Bitmap(w,h,plane.Stride,format,IntPtr.Add(p,plane.StartIndex)))
            using(var g=Graphics.FromImage(result)) g.DrawImageUnscaled(bmp,0,0);
            GC.KeepAlive(reference);
            return result;
        }
        }
    }
    public void Dispose(){
        if(last!=null) last.Dispose();
        if(session!=null) session.Dispose();
        if(pool!=null) pool.Dispose();
        if(dev!=null) dev.Dispose();
        last=null; session=null; pool=null; dev=null;
    }
}
