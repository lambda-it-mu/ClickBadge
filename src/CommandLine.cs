using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;

static class CommandLine {
    const string Help =
        "Utilisation : ClickBadge.exe [-check | -version | -help]\r\n"+
        "  -check    Vérifier les prérequis locaux sans effectuer de capture.\r\n"+
        "  -version  Afficher la version.\r\n"+
        "  -help     Afficher cette aide.\r\n"+
        "Sans argument, ClickBadge ouvre la fenêtre principale.\r\n"+
        "Dans cmd.exe : start \"\" /b /wait \".\\ClickBadge.exe\" -check\r\n"+
        "Codes de retour : 0 succès, 1 avertissement, 2 prérequis obligatoire absent,\r\n"+
        "                  3 commande incorrecte ou erreur de diagnostic.";

    internal static int Run(string[] args){
        var output=new StringWriter();
        int code;
        try{code=Execute(args,output);}
        catch(Exception){output.WriteLine("Erreur interne. Relancez ClickBadge depuis un dossier local.");code=3;}
        try{return Print(output.ToString())?code:3;}
        catch(Exception){return 3;}
    }

    internal static int Execute(string[] args,TextWriter output){
        output.WriteLine("ClickBadge "+typeof(Program).Assembly.GetName().Version.ToString(3));
        string command=args.Length==1?args[0].ToLowerInvariant():"";
        if(command=="-version")return 0;
        if(command=="-check")return Diagnose(output);
        if(command!="-help")output.WriteLine("Commande incorrecte. Utilisez un seul commutateur.");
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
            string label=new[]{"OK","AVERTISSEMENT","BLOQUANT","ERREUR"}[code];
            output.WriteLine("[{0}] {1}",label,name);
            if(code!=0)output.WriteLine("  "+(code==3?"Contrôle impossible. Relancez le diagnostic. ": "")+remedy);
        }
        internal int Finish(){
            output.WriteLine("OK : {0} | Avertissements : {1} | Blocages : {2} | Erreurs : {3}",
                totals[0],totals[1],totals[2],totals[3]);
            output.WriteLine("Code de retour : "+result);
            return result;
        }
    }

    static int Diagnose(TextWriter output){
        var report=new Report(output);
        report.Probe("Windows 11 x64",true,()=>Environment.OSVersion.Version.Build>=22000 &&
            String.Equals("Client",Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows NT\CurrentVersion","InstallationType",null) as string,StringComparison.OrdinalIgnoreCase),
            "Utilisez un poste client Windows 11.");
        report.Probe("Architecture 64 bits",true,()=>Environment.Is64BitOperatingSystem && Environment.Is64BitProcess,
            "Utilisez la version x64 sur un système 64 bits.");
        report.Probe(".NET Framework 4.8 ou supérieur",true,()=>Convert.ToInt32(
            Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full","Release",null))>=528040,
            "Installez ou réparez .NET Framework 4.8 ou supérieur.");
        report.Probe("Windows Graphics Capture et Direct3D 11",true,Frames.Supported,
            "Vérifiez les pilotes graphiques et les autorisations de capture Windows.");
        string language=null;
        report.Probe("Moteur OCR Windows",false,()=>{
            try{language=new LocalReader().Language;return !String.IsNullOrEmpty(language);}
            catch(InvalidOperationException){return false;}
        },"Installez une langue OCR Windows ou utilisez les zones manuelles.");
        report.Probe("Langue OCR française",false,()=>language!=null && language.StartsWith("fr",StringComparison.OrdinalIgnoreCase),
            "Ajoutez la reconnaissance optique dans les options linguistiques du français.");
        report.Probe("Protection des données du compte (DPAPI)",false,ProtectionWorks,
            "Vérifiez le profil du compte Windows avant d’utiliser les profils OCR.");
        report.Probe("Dossier des préférences",false,()=>CanStore(Preferences(),false),
            "Vérifiez les droits sur le dossier local des préférences.");
        string root=AppDomain.CurrentDomain.BaseDirectory;
        report.Probe("Dossier Captures par défaut",false,()=>CanStore(Path.Combine(root,"Captures"),true),
            "Choisissez un dossier local accessible en écriture dans ClickBadge.");
        report.Probe("Guide.html",false,()=>ReadableGuide(root),
            "Extrayez le guide et ses illustrations à côté de l’exécutable.");
        report.Probe("Disponibilité des raccourcis configurés",false,()=>{
            Preferences();
            return Shortcuts.Unavailable(IntPtr.Zero,Shortcuts.Load())==null;
        },"Arrêtez toute capture en cours ou modifiez les raccourcis dans les paramètres.");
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
        string path=Path.Combine(LocalSession.DirectoryPath(root),"Guide.html");
        if(!File.Exists(path)||(File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)return false;
        using(var stream=File.OpenRead(path))return stream.Length>0;
    }
}
