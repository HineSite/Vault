using System.Security.Cryptography;
using System.Text;

namespace Security
{
   public class RSA2
   {
      public static byte[] Encrypt(byte[] data, RSAParameters publicKey)
      {
         try
         {
            using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider())
            {
               rsa.ImportParameters(publicKey);
               return rsa.Encrypt(data, false);
            }
         }
         catch { }

         return null;
      }

      public static byte[] Encrypt(string data, RSAParameters publicKey)
      {
         try
         {
            return Encrypt(Encoding.Default.GetBytes(data), publicKey);
         }
         catch { }

         return null;
      }

      public static byte[] Decrypt(byte[] data, RSAParameters privatekey)
      {
         byte[] decryptedBytes = null;

         try
         {
            using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider())
            {
               rsa.ImportParameters(privatekey);
               decryptedBytes = rsa.Decrypt(data, false);
            }
         }
         catch { }

         return decryptedBytes;
      }

      public static string DecryptToString(byte[] data, RSAParameters privatekey)
      {
         try
         {
            return Encoding.Default.GetString(Decrypt(data, privatekey));
         }
         catch { }

         return null;
      }

      public static RSAParameters GenerateNewKey(int size)
      {
         RSAParameters privateKey = new RSAParameters();
         using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider(size))
            privateKey = rsa.ExportParameters(true);

         return privateKey;
      }
   }
}
