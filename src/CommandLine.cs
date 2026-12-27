using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;

static class CommandLine {
    static string Help { get { return
        I18n.T("Utilisation : ClickBadge.exe [-check | -version | -help]\r\n")+
        I18n.T("  -check    Vérifier les prérequis locaux sans effectuer de capture.\r\n")+
        I18n.T("  -version  Afficher la version.\r\n")+
        I18n.T("  -help     Afficher cette aide.\r\n")+
        I18n.T("Sans argument, ClickBadge ouvre la fenêtre principale.\r\n")+
        I18n.T("Dans cmd.exe : start \"\" /b /wait \".\\ClickBadge.exe\" -check\r\n")+
        I18n.T("Codes de retour : 0 succès, 1 avertissement, 2 prérequis obligatoire absent,\r\n")+
        I18n.T("                  3 commande incorrecte ou erreur de diagnostic."); } }

    internal static int Run(string[] args){
        var output=new StringWriter();
        int code;
        try{code=Execute(args,output);}
        catch(Exception){output.WriteLine(I18n.T("Erreur interne. Relancez ClickBadge depuis un dossier local."));code=3;}
        try{return Print(output.ToString())?code:3;}
        catch(Exception){return 3;}
    }

    internal static int Execute(string[] args,TextWriter output){
        output.WriteLine("ClickBadge "+typeof(Program).Assembly.GetName().Version.ToString(3));
        string command=args.Length==1?args[0].ToLowerInvariant():"";
        if(command=="-version")return 0;
        if(command=="-check")return Diagnose(output);
        if(command!="-help")output.WriteLine(I18n.T("Commande incorrecte. Utilisez un seul commutateur."));
        output.WriteLine(Help);
        return command=="-help"?0:3;
    }

    // A WinExe can inherit a redirected handle even when it has no console.
    [DllImport("kernel32.dll")] static extern bool AttachConsole(uint process);
    [DllImport("kernel32.dll")] static extern IntPtr GetStdHandle(int id);
    [DllImport("kernel32.dll")] static extern uint GetFileType(IntPtr handle);
    [DllImport("kernel32.dll")] static extern bool GetConsoleMode(IntPtr handle,out uint mode);
    [DllImport("kernel32.dll",ExactSpelling=true,CharSet=CharSet.Unicode)]
    static extern bool WriteConsoleW(IntPtr handle,string text,int length,out int written,IntPtr reserved);

    static bool Print(string text){
        const int stdout=-11;
        IntPtr handle=GetStdHandle(stdout);
        if(GetFileType(handle)==0){
            AttachConsole(uint.MaxValue);
            handle=GetStdHandle(stdout);
        }
        uint mode;
        if(GetConsoleMode(handle,out mode)){
            int written;
            return WriteConsoleW(handle,text,text.Length,out written,IntPtr.Zero)&&written==text.Length;
        }
        if(GetFileType(handle)==0)return false;
        byte[] bytes=new UTF8Encoding(false).GetBytes(text);
        using(var stream=new FileStream(new SafeFileHandle(handle,false),FileAccess.Write))
            stream.Write(bytes,0,bytes.Length);
        return true;
    }

    internal sealed class Report {
        readonly TextWriter output;
        readonly int[] totals=new int[4];
        int result;
        internal Report(TextWriter output){this.output=output;}
        internal void Probe(string name,bool required,Func<bool> test,string remedy){
            int code=required?2:1;
            try{if(test())code=0;}
            catch(Exception e){
                if(!(e is IOException || e is UnauthorizedAccessException || e is System.Security.SecurityException ||
                     e is CryptographicException || e is COMException || e is TypeLoadException ||
                     e is DllNotFoundException || e is EntryPointNotFoundException || e is NotSupportedException))
                    code=3;
            }
            totals[code]++;
            result=Math.Max(result,code);
            string label=new[]{"OK",I18n.T("AVERTISSEMENT"),I18n.T("BLOQUANT"),I18n.T("ERREUR")}[code];
            output.WriteLine("[{0}] {1}",label,name);
            if(code!=0)output.WriteLine("  "+(code==3?I18n.T("Contrôle impossible. Relancez le diagnostic. "): "")+remedy);
        }
        internal int Finish(){
            output.WriteLine(I18n.T("OK : {0} | Avertissements : {1} | Blocages : {2} | Erreurs : {3}"),
                totals[0],totals[1],totals[2],totals[3]);
            output.WriteLine(I18n.T("Code de retour : ")+result);
            return result;
        }
    }

    static int Diagnose(TextWriter output){
        var report=new Report(output);
        report.Probe("Windows 11 x64",true,()=>Environment.OSVersion.Version.Build>=22000 &&
            String.Equals("Client",Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows NT\CurrentVersion","InstallationType",null) as string,StringComparison.OrdinalIgnoreCase),
            I18n.T("Utilisez un poste client Windows 11."));
        report.Probe(I18n.T("Architecture 64 bits"),true,()=>Environment.Is64BitOperatingSystem && Environment.Is64BitProcess,
            I18n.T("Utilisez la version x64 sur un système 64 bits."));
        report.Probe(I18n.T(".NET Framework 4.8 ou supérieur"),true,()=>Convert.ToInt32(
            Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full","Release",null))>=528040,
            I18n.T("Installez ou réparez .NET Framework 4.8 ou supérieur."));
        report.Probe(I18n.T("Windows Graphics Capture et Direct3D 11"),true,Frames.Supported,
            I18n.T("Vérifiez les pilotes graphiques et les autorisations de capture Windows."));
        string language=null;
        report.Probe(I18n.T("Moteur OCR Windows"),false,()=>{
            try{language=new LocalReader().Language;return !String.IsNullOrEmpty(language);}
            catch(InvalidOperationException){return false;}
        },I18n.T("Installez une langue OCR Windows ou utilisez les zones manuelles."));
        report.Probe(I18n.T("Langue OCR française"),false,()=>language!=null && language.StartsWith("fr",StringComparison.OrdinalIgnoreCase),
            I18n.T("Ajoutez la reconnaissance optique dans les options linguistiques du français."));
        report.Probe(I18n.T("Protection des données du compte (DPAPI)"),false,ProtectionWorks,
            I18n.T("Vérifiez le profil du compte Windows avant d’utiliser les profils OCR."));
        report.Probe(I18n.T("Dossier des préférences"),false,()=>CanStore(Preferences(),false),
            I18n.T("Vérifiez les droits sur le dossier local des préférences."));
        string root=AppDomain.CurrentDomain.BaseDirectory;
        report.Probe(I18n.T("Dossier Captures par défaut"),false,()=>CanStore(Path.Combine(root,"Captures"),true),
            I18n.T("Choisissez un dossier local accessible en écriture dans ClickBadge."));
        report.Probe(I18n.T("Guide.html"),false,()=>ReadableGuide(root),
            I18n.T("Extrayez le guide et ses illustrations à côté de l’exécutable."));
        report.Probe(I18n.T("Disponibilité des raccourcis configurés"),false,()=>{
            Preferences();
            return Shortcuts.Unavailable(IntPtr.Zero,Shortcuts.Load())==null;
        },I18n.T("Arrêtez toute capture en cours ou modifiez les raccourcis dans les paramètres."));
        return report.Finish();
    }

    static bool ProtectionWorks(){
        byte[] sample=Guid.NewGuid().ToByteArray();
        byte[] encrypted=ProtectedData.Protect(sample,null,DataProtectionScope.CurrentUser);
        byte[] restored=ProtectedData.Unprotect(encrypted,null,DataProtectionScope.CurrentUser);
        return new Guid(restored)==new Guid(sample);
    }

    static string Preferences(){
        string parent=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData,
            Environment.SpecialFolderOption.DoNotVerify);
        if(String.IsNullOrEmpty(parent))throw new IOException();
        LocalSession.DirectoryPath(parent);
        return LocalSession.DirectoryPath(LocalPreference.Folder);
    }

    [DllImport("kernel32.dll",ExactSpelling=true,CharSet=CharSet.Unicode)]
    static extern SafeFileHandle CreateFileW(string path,uint access,uint share,IntPtr security,
        uint disposition,uint flags,IntPtr template);

    // Check access on a directory handle without creating any files or subdirectories.
    internal static bool CanStore(string folder,bool subdirectories){
        const uint list=1,addFile=2,addDirectory=4,openExisting=3,backupSemantics=0x02000000;
        string path=LocalSession.DirectoryPath(folder);
        uint access=list|(subdirectories?addDirectory:addFile);
        if(!Directory.Exists(path)){
            path=Path.GetDirectoryName(path);
            access=addDirectory;
        }
        using(var handle=CreateFileW(path,access,7,IntPtr.Zero,openExisting,backupSemantics,IntPtr.Zero))
            return !handle.IsInvalid;
    }

    internal static bool ReadableGuide(string root){
        string path=Path.Combine(LocalSession.DirectoryPath(root),I18n.T("Guide.html"));
        if(!File.Exists(path)||(File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)return false;
        using(var stream=File.OpenRead(path))return stream.Length>0;
    }
}
