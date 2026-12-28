using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Windows.Graphics.Imaging;
using Windows.Media.Ocr;

// The full OCR transcript and geometry stay in memory during review.
sealed class ReadLine {
    public readonly string Text;
    internal static string Normalize(string token){
        return token.Replace('–','-').Replace('‑','-').Replace('＠','@').Replace('．','.');
    }
    readonly List<Rectangle> positions=new List<Rectangle>();
    public ReadLine(IEnumerable<Tuple<string,Rectangle>> words){
        var line=new StringBuilder();
        foreach(var word in words){
            if(line.Length!=0){line.Append(' ');positions.Add(Rectangle.Empty);}
            string token=Normalize(word.Item1);
            line.Append(token);
            for(int i=0;i<token.Length;i++)positions.Add(word.Item2);
        }
        Text=line.ToString();
    }
    public Rectangle Locate(int index,int length,Size image){
        var box=Rectangle.Empty;
        for(int i=index;i<index+length;i++){
            var r=positions[i];
            if(!r.IsEmpty)box=box.IsEmpty?r:Rectangle.Union(box,r);
        }
        if(box.IsEmpty)return box;
        int pad=Math.Max(3,(int)Math.Ceiling(box.Height*.20));
        box.Inflate(pad,pad);
        return Rectangle.Intersect(box,new Rectangle(Point.Empty,image));
    }
}

static class OcrLanguage {
    internal const string FileName="ocr-language.txt";
    internal const string Auto="Auto";
    internal static string Load(){return LocalPreference.Read(FileName,128)??Auto;}
    internal static bool Automatic(string tag){return String.IsNullOrEmpty(tag)||tag==Auto;}
    internal static bool Same(string a,string b){return String.Equals(a,b,StringComparison.OrdinalIgnoreCase);}
    internal static Windows.Globalization.Language[] Installed(){
        try{return OcrEngine.AvailableRecognizerLanguages.ToArray();}
        catch(System.Runtime.InteropServices.COMException){}
        catch(UnauthorizedAccessException){}
        catch(NotSupportedException){}
        catch(TypeLoadException){}
        return new Windows.Globalization.Language[0];
    }
    // A regional preference must match the complete Windows language tag.
    internal static int Priority(string tag,string preferred){
        if(Same(tag,preferred))return 0;
        var primary=tag.Split('-')[0];
        return Same(primary,"fr")?1:Same(primary,"en")?2:3;
    }
    internal static bool Save(string tag){
        if(tag!=Auto&&!Installed().Any(l=>Same(l.LanguageTag,tag)))return false;
        return LocalPreference.Write(FileName,tag);
    }
}

sealed class LocalReader {
    readonly OcrEngine engine;
    public string Language {get{return engine.RecognizerLanguage.LanguageTag;}}
    internal readonly bool Fallback;
    public LocalReader():this("",OcrLanguage.Load()){}
    internal LocalReader(string profile,string general){
        string preferred=String.IsNullOrEmpty(profile)?general:profile;
        foreach(var chosen in OcrLanguage.Installed().OrderBy(l=>OcrLanguage.Same(l.LanguageTag,preferred)?-1:
            OcrLanguage.Priority(l.LanguageTag,general))){
            try{engine=OcrEngine.TryCreateFromLanguage(chosen);}
            catch(System.Runtime.InteropServices.COMException){continue;}
            if(engine!=null)break;
        }
        if(engine==null)throw new InvalidOperationException(I18n.T("Aucune langue OCR Windows disponible. Installez la reconnaissance optique de caractères dans les options linguistiques Windows ou utilisez les zones manuelles."));
        Fallback=!OcrLanguage.Automatic(preferred)&&!OcrLanguage.Same(preferred,Language);
    }
    static SoftwareBitmap Prepare(Bitmap image,int w,int h){
        var bitmap=new SoftwareBitmap(BitmapPixelFormat.Bgra8,w,h,BitmapAlphaMode.Ignore);
        try{
            using(var locked=bitmap.LockBuffer(BitmapBufferAccessMode.Write))
            using(var reference=locked.CreateReference()){
            IntPtr address;uint length;
            ((Frames.IMemoryBufferByteAccess)reference).GetBuffer(out address,out length);
            var plane=locked.GetPlaneDescription(0);
            if(plane.Stride<w*4||plane.StartIndex+(long)plane.Stride*(h-1)+w*4>length)
                throw new InvalidOperationException(I18n.T("Format d’image OCR inattendu."));
            using(var surface=new Bitmap(w,h,plane.Stride,PixelFormat.Format32bppRgb,IntPtr.Add(address,plane.StartIndex)))
            using(var g=Graphics.FromImage(surface)){
                g.Clear(Color.White);
                g.InterpolationMode=InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode=PixelOffsetMode.Half;
                g.DrawImage(image,new Rectangle(0,0,w,h),0,0,image.Width,image.Height,GraphicsUnit.Pixel);
            }
            }
            return bitmap;
        }catch{bitmap.Dispose();throw;}
    }
    public async Task<List<ReadLine>> Read(Bitmap image,CancellationToken cancel){
        cancel.ThrowIfCancellationRequested();
        // Magnify small UI text, staying below the Windows OCR dimension limit.
        double scale=Math.Min(2,Math.Min(3200,OcrEngine.MaxImageDimension)/(double)Math.Max(image.Width,image.Height));
        int w=Math.Max(1,(int)Math.Round(image.Width*scale)),h=Math.Max(1,(int)Math.Round(image.Height*scale));
        double sx=image.Width/(double)w,sy=image.Height/(double)h;
        var output=new List<ReadLine>();
        using(var bitmap=Prepare(image,w,h)){
            var operation=engine.RecognizeAsync(bitmap);
            while(operation.Status==Windows.Foundation.AsyncStatus.Started)await Task.Delay(25);
            cancel.ThrowIfCancellationRequested();
            var result=operation.GetResults();
            foreach(var line in result.Lines){
                var words=new List<Tuple<string,Rectangle>>();
                foreach(var word in line.Words){
                    var b=word.BoundingRect;
                    words.Add(Tuple.Create(word.Text,Rectangle.FromLTRB((int)Math.Floor(b.Left*sx),(int)Math.Floor(b.Top*sy),
                        (int)Math.Ceiling(b.Right*sx),(int)Math.Ceiling(b.Bottom*sy))));
                }
                if(words.Count>0)output.Add(new ReadLine(words));
            }
        }
        return output;
    }
}
