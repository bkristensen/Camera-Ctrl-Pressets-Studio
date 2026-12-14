using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography;

namespace ZoomShareTest
{
    [DataContract]
    internal sealed class ZoomLogin
    {
        [DataMember(IsRequired = true)]
        internal string ClientId { get; set; }

        [DataMember]
        internal string RefreshToken { get; set; }
    }

    internal sealed class ZoomLoginStore
    {
        private readonly string directory;
        private readonly string loginPath;

        internal ZoomLoginStore(string directory)
        {
            this.directory = directory;
            loginPath = Path.Combine(directory, "zoom-login.dat");
        }

        // Keep the read, refresh and write together when two copies of the test app are open.
        internal FileStream OpenWriteLock()
        {
            Directory.CreateDirectory(directory);
            return File.Open(Path.Combine(directory, "zoom-login.lock"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
        }

        internal ZoomLogin Read()
        {
            byte[] encrypted;
            try
            {
                using (var file = new FileStream(loginPath, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete))
                using (var buffer = new MemoryStream())
                {
                    if (file.Length > 65536)
                        throw new SerializationException();
                    file.CopyTo(buffer);
                    encrypted = buffer.ToArray();
                }
            }
            catch (FileNotFoundException)
            {
                return null;
            }
            catch (DirectoryNotFoundException)
            {
                return null;
            }

            var clear = ProtectedData.Unprotect(encrypted, null, DataProtectionScope.CurrentUser);
            try
            {
                using (var data = new MemoryStream(clear))
                    return (ZoomLogin)new DataContractJsonSerializer(typeof(ZoomLogin)).ReadObject(data);
            }
            finally
            {
                Array.Clear(clear, 0, clear.Length);
            }
        }

        internal void Save(ZoomLogin login)
        {
            byte[] encrypted;
            using (var data = new MemoryStream())
            {
                try
                {
                    new DataContractJsonSerializer(typeof(ZoomLogin)).WriteObject(data, login);
                    byte[] clear = data.ToArray();
                    try
                    {
                        encrypted = ProtectedData.Protect(clear, null, DataProtectionScope.CurrentUser);
                    }
                    finally
                    {
                        Array.Clear(clear, 0, clear.Length);
                    }
                }
                finally
                {
                    Array.Clear(data.GetBuffer(), 0, (int)data.Length);
                }
            }

            string temporary = Path.Combine(directory, Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                File.WriteAllBytes(temporary, encrypted);
                if (File.Exists(loginPath))
                    File.Replace(temporary, loginPath, null);
                else
                    File.Move(temporary, loginPath);
            }
            finally
            {
                File.Delete(temporary);
            }
        }

        internal void Forget() => File.Delete(loginPath);
    }
}
