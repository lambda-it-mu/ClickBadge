using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Reflection;
using System.Runtime.InteropServices;
[assembly: DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
[assembly: AssemblyTitle("ClickBadge")]
[assembly: AssemblyCopyright("Copyright (C) 2026 lambda-it-mu")]
[assembly: AssemblyDescription("ClickBadge - GNU GPL v3 (GPL-3.0-only)")]
[assembly: AssemblyProduct("ClickBadge")]
[assembly: AssemblyInformationalVersion("1.48.0")]
[assembly: AssemblyVersion("1.48.0.0")]
class Program {
    [STAThread] static int Main(string[] args) {
        I18n.Initialize(args.Length==0);
        if(args.Length!=0 && !(args.Length==1 && args[0]=="--test"))
            return CommandLine.Run(args);
        RunDesktop(args);
        return 0;
    }
    static void RunDesktop(string[] args) {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        if(args.Length==1 && args[0]=="--test"){
            AppDomain.CurrentDomain.UnhandledException+=(s,e)=>File.AppendAllText("capture-test.txt"," "+e.ExceptionObject);
            Application.ThreadException+=(s,e)=>{File.AppendAllText("capture-test.txt"," "+e.Exception);Application.Exit();};
            File.WriteAllText("capture-test.txt","Début");
            var f=new Form{Text="Test ClickBadge",ClientSize=new Size(650,380),BackColor=Color.Turquoise,ShowInTaskbar=false,StartPosition=FormStartPosition.CenterScreen};
            f.Shown+=async (s,e)=>{
                string log="";
                try {
                    await Task.Delay(350);
                    using(var camera=new Frames(f.Handle)){
                        File.AppendAllText("capture-test.txt"," caméra");
                        for(int i=0;i<60 && !camera.Refresh();i++) await Task.Delay(50);
                        using(var b=await camera.Read()){
                            File.AppendAllText("capture-test.txt"," lecture");
                            log=b.Size+" "+b.GetPixel(b.Width/2,b.Height/2);
                            if(b.GetPixel(b.Width/2,b.Height/2).ToArgb()!=Color.Turquoise.ToArgb()) throw new Exception("Couleur incorrecte");
                        }
                    }
                    var target=Target.Demo(f.Handle);
                    var src=new Source(target,false);
                    using(var shot=await src.Take(true,null,false)){
                        log+=" bounds="+shot.Area;
                        shot.Click=new Point(150,160);
                        var a=new Album("test-images");a.Save(shot,"gauche");
                        using(var raw=new Bitmap(Path.Combine(a.Folder,"Originaux","0001_gauche.png")))
                        using(var marked=new Bitmap(Path.Combine(a.Folder,"Annotes","0001_gauche.png"))){
                            if(raw.GetPixel(165,160)==marked.GetPixel(165,160))throw new Exception("Aucun repère");
                        }
                        a.Dispose();
                        log+=" PNG OK";
                    }
                    using(var testUI=new Dashboard(target)){
                        testUI.Show();
                        await Task.Delay(320);
                        await testUI.Inspect();
                        await Task.Delay(300);
                        log+=" visible="+testUI.Visible+" state="+testUI.WindowState+" handle="+testUI.Handle;
                        testUI.Hide();testUI.Show();await Task.Delay(250);
                        using(var image=await new Source(Target.Demo(testUI.Handle),false).Take(true,null,false))
                            image.Image.Save("test-ui.png",System.Drawing.Imaging.ImageFormat.Png);
                    }
                    log+=" UI OK";
                } catch(Exception ex){log+=" "+ex;}
                File.WriteAllText("capture-test.txt",log);
                f.Close();
            };
            Application.Run(f);return;
        }
        Dashboard.State state=null;
        do{
            using(var dashboard=new Dashboard()){
                if(state!=null)dashboard.Restore(state);
                Application.Run(dashboard);
                state=dashboard.Reopen;
            }
            if(state!=null)I18n.Select(state.Language);
        }while(state!=null);
    }
}
