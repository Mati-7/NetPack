using System.Security.Cryptography;
using System.Text;

namespace AESEncryptor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string inputPath = "P02_ArithmeticOperationLib.dll";
                byte[] plainAssembly = File.ReadAllBytes(inputPath);

                byte[] aesKey = Encoding.UTF8.GetBytes("SecretPasswordForAesEncryptor123");
                byte[] aesIV = Encoding.UTF8.GetBytes("VectorAes1234567");

                byte[] encryptedAssembly = EncryptData(plainAssembly, aesKey, aesIV);

                string outputPath = "P02_ArithmeticOperationLib.enc";
                File.WriteAllBytes(outputPath, encryptedAssembly);

                Console.WriteLine("The file was successfully encrypted and saved as: " + outputPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
        }

        private static byte[] EncryptData(byte[] data, byte[] key, byte[] iv)
        {
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = key;
                aesAlg.IV = iv;
                aesAlg.Mode = CipherMode.CBC;
                aesAlg.Padding = PaddingMode.PKCS7;

                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

                using (MemoryStream ms = new MemoryStream())
                using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                {
                    cs.Write(data, 0, data.Length);
                    cs.FlushFinalBlock();
                    return ms.ToArray();
                }
            }
        }
    }
}
