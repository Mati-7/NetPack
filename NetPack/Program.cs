using System;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace NetPack
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string resourceName = "P02_ArithmeticOperationLib";
            string mainClassName = "Counter";

            var currentAssembly = Assembly.GetExecutingAssembly();
            using var stream = currentAssembly.GetManifestResourceStream("NetPack." + resourceName + ".enc");
            if (stream == null)
            {
                Console.WriteLine("Resource not found: " + resourceName);
                return;
            }

            using var ms = new MemoryStream();
            stream.CopyTo(ms);
            byte[] encryptedBytes = ms.ToArray();

            byte[] decryptedDllBytes = DecryptAes(encryptedBytes);

            var loadedAssembly = Assembly.Load(decryptedDllBytes);
            Console.WriteLine($"Library loaded: {loadedAssembly.FullName}");

            var type = loadedAssembly.GetType(resourceName + "." + mainClassName);
            if (type == null)
            {
                Console.WriteLine("Class not found: " + mainClassName);
                return;
            }

            var runMethod = type.GetMethod("Run", BindingFlags.Public | BindingFlags.Static);
            if (runMethod == null)
            {
                Console.WriteLine("Run method not found!");
                return;
            }

            runMethod.Invoke(null, new object[] { args });
        }

        static byte[] DecryptAes(byte[] cipherBytes)
        {
            byte[] key = Encoding.UTF8.GetBytes("SecretPasswordForAesEncryptor123");
            byte[] iv = Encoding.UTF8.GetBytes("VectorAes1234567");

            using var aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;
            aes.Padding = PaddingMode.PKCS7;
            aes.Mode = CipherMode.CBC;

            using var decryptor = aes.CreateDecryptor();
            using var ms = new MemoryStream(cipherBytes);
            using var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
            using var decryptedStream = new MemoryStream();
            cs.CopyTo(decryptedStream);

            return decryptedStream.ToArray();
        }
    }
}
