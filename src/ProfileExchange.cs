using System;
using System.IO;
using System.Linq;
using System.Text;
using Windows.Security.Cryptography;
using Windows.Security.Cryptography.Core;
using Windows.Storage.Streams;

// .cgocrx v1: signature with version, random 16-byte salt, 12-byte nonce,
// 16-byte GCM tag, encrypted profile. The entire header is authenticated.
// Algorithms and work factor are fixed by version, not chosen by the file.
static class ProfileExchange {
    const int SaltSize=16,NonceSize=12,TagSize=16,MaxBytes=16*1024*1024;
    const uint Iterations=600000;
    public const int Minimum=15,Maximum=256;
    static readonly byte[] Signature=Encoding.ASCII.GetBytes("CGOCRX01");
    static readonly int HeaderSize=Signature.Length+SaltSize+NonceSize;
    public static bool PasswordAllowed(string password){
        return !String.IsNullOrWhiteSpace(password)&&password.Length>=Minimum&&password.Length<=Maximum;
    }
    static IBuffer BufferOf(byte[] data){return CryptographicBuffer.CreateFromByteArray(data);}
    static byte[] Bytes(IBuffer buffer){
        byte[] bytes;CryptographicBuffer.CopyToByteArray(buffer,out bytes);return bytes;
    }
    static CryptographicKey Key(string password,IBuffer salt){
        var kdf=KeyDerivationAlgorithmProvider.OpenAlgorithm(KeyDerivationAlgorithmNames.Pbkdf2Sha256);
        var bytes=new UTF8Encoding(false,true).GetBytes(password);
        try{
            var input=kdf.CreateKey(BufferOf(bytes));
            var settings=KeyDerivationParameters.BuildForPbkdf2(salt,Iterations);
            var material=CryptographicEngine.DeriveKeyMaterial(input,settings,32);
            return SymmetricKeyAlgorithmProvider.OpenAlgorithm(SymmetricAlgorithmNames.AesGcm).CreateSymmetricKey(material);
        }finally{Array.Clear(bytes,0,bytes.Length);}
    }
    public static void Export(OcrProfile profile,string path,string password){
        if(profile.Count==0)throw new InvalidDataException(I18n.T("Profil vide."));
        if(!PasswordAllowed(password))throw new ArgumentException();
        if(!String.Equals(Path.GetExtension(path),".cgocrx",StringComparison.OrdinalIgnoreCase))throw new InvalidDataException();
        path=Path.GetFullPath(path);
        if(File.Exists(path))throw new IOException();
        var salt=CryptographicBuffer.GenerateRandom(SaltSize);
        var nonce=CryptographicBuffer.GenerateRandom(NonceSize);
        var header=Signature.Concat(Bytes(salt)).Concat(Bytes(nonce)).ToArray();
        var key=Key(password,salt);
        var plain=profile.Serialize();
        byte[] tag,cipher;
        try{
            var result=CryptographicEngine.EncryptAndAuthenticate(key,BufferOf(plain),nonce,BufferOf(header));
            tag=Bytes(result.AuthenticationTag);cipher=Bytes(result.EncryptedData);
            if(tag.Length!=TagSize||cipher.Length!=plain.Length)throw new InvalidDataException();
        }finally{Array.Clear(plain,0,plain.Length);}
        string temporary=Path.Combine(Path.GetDirectoryName(path),Guid.NewGuid().ToString("N")+".tmp");
        bool created=false;
        try{
            using(var output=new FileStream(temporary,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
                created=true;output.Write(header,0,header.Length);output.Write(tag,0,tag.Length);
                output.Write(cipher,0,cipher.Length);output.Flush(true);
            }
            File.Move(temporary,path);created=false;
        }finally{if(created)File.Delete(temporary);}
    }
    public static OcrProfile Open(string path,string password,string name){
        if(!PasswordAllowed(password))throw new ArgumentException();
        if(!String.Equals(Path.GetExtension(path),".cgocrx",StringComparison.OrdinalIgnoreCase)||
            (File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException();
        byte[] header,tag,cipher;
        using(var file=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read))
        using(var reader=new BinaryReader(file)){
            long length=file.Length-HeaderSize-TagSize;
            if(length<1||length>MaxBytes)throw new InvalidDataException();
            header=reader.ReadBytes(HeaderSize);
            if(!header.Take(Signature.Length).SequenceEqual(Signature))throw new InvalidDataException();
            tag=reader.ReadBytes(TagSize);cipher=reader.ReadBytes((int)length);
            if(tag.Length!=TagSize||cipher.Length!=length)throw new InvalidDataException();
        }
        var salt=BufferOf(header.Skip(Signature.Length).Take(SaltSize).ToArray());
        var nonce=BufferOf(header.Skip(Signature.Length+SaltSize).ToArray());
        var key=Key(password,salt);
        var result=CryptographicEngine.DecryptAndAuthenticate(key,BufferOf(cipher),nonce,BufferOf(tag),BufferOf(header));
        var plain=Bytes(result);
        try{return OcrProfile.Parse(name,plain,true);}
        finally{Array.Clear(plain,0,plain.Length);}
    }
}
