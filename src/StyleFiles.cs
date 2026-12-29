using System;
using System.IO;
using System.Linq;
using System.Text;

static class StyleFiles {
    internal const int NameLength=48;
    internal const int MaxBytes=256*1024;
    static readonly UTF8Encoding Utf8=new UTF8Encoding(false,true);
    internal static string ValidName(string input){
        var name=(input??"").Trim().Normalize();
        if(String.Equals(name,"Réglages à l’ouverture",StringComparison.OrdinalIgnoreCase))throw new ArgumentException(I18n.T("Choisissez un autre nom."));
        if(name.Length==0||name.Length>NameLength||name.Any(c=>Char.IsControl(c)||c=='\u2028'||c=='\u2029'||
            Char.GetUnicodeCategory(c)==System.Globalization.UnicodeCategory.Format))
            throw new ArgumentException(I18n.T("Utilisez un nom de 1 à 48 caractères sur une ligne."));
        return name;
    }
    internal static string Read(string fileName){
        string path=Path.Combine(LocalSession.DirectoryPath(LocalPreference.Folder),fileName);
        try{
            if((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw new IOException();
            using(var file=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read)){
                if(file.Length>MaxBytes)throw new InvalidDataException();
                using(var reader=new StreamReader(file,Utf8,false))return reader.ReadToEnd();
            }
        }catch(FileNotFoundException){return null;}
        catch(DirectoryNotFoundException){return null;}
    }
}
