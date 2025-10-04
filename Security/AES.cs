using System.IO;
using System.Security.Cryptography;

namespace Security
{
   public class AES
   {
      private static int[] _legalKeySizes = null;
      private static int[] _legalBlockSizes = null;

      public static int[] LegalKeySizes
      {
         get
         {
            if (_legalKeySizes == null)
            {
               using (AesCryptoServiceProvider aes = new AesCryptoServiceProvider())
               {
                  int max = aes.LegalKeySizes[0].MaxSize;
                  int min = aes.LegalKeySizes[0].MinSize;
                  int skip = (aes.LegalKeySizes[0].SkipSize == 0 ? 1 : aes.LegalKeySizes[0].SkipSize);

                  _legalKeySizes = new int[((max - min) / skip) + 1];
                  for (int size = min, i = 0; size <= max; size += skip, i++)
                     _legalKeySizes[i] = (size / 8);
               }
            }

            return _legalKeySizes;
         }
      }
      public static int[] LegalBlockSizes
      {
         get
         {
            if (_legalBlockSizes == null)
            {
               using (AesCryptoServiceProvider aes = new AesCryptoServiceProvider())
               {
                  int max = aes.LegalBlockSizes[0].MaxSize;
                  int min = aes.LegalBlockSizes[0].MinSize;
                  int skip = (aes.LegalBlockSizes[0].SkipSize == 0 ? 1 : aes.LegalBlockSizes[0].SkipSize);

                  _legalBlockSizes = new int[((max - min) / skip) + 1];
                  for (int size = min, i = 0; size <= max; size += skip, i++)
                     _legalBlockSizes[i] = (size / 8);
               }
            }

            return _legalBlockSizes;
         }
      }

      public static byte[] GenerateNewKey(int length)
      {
         byte[] key = null;

         using (AesCryptoServiceProvider aes = new AesCryptoServiceProvider())
         {
            aes.KeySize = length;
            aes.GenerateKey();
            key = aes.Key;
         }

         return key;
      }

      public static byte[] GenerateNewIV()
      {
         byte[] iv = null;

         using (AesCryptoServiceProvider aes = new AesCryptoServiceProvider())
         {
            aes.GenerateIV();
            iv = aes.IV;
         }

         return iv;
      }

      public static byte[] Encrypt(string data, byte[] iv, byte[] key)
      {
         byte[] encryptedData = null;

         using (AesCryptoServiceProvider aes = new AesCryptoServiceProvider())
         {
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            try
            {
               using (ICryptoTransform transformer = aes.CreateEncryptor(key, iv))
                  encryptedData = transformer.Encrypt(data);
            }
            catch { }
         }

         return encryptedData;
      }

      public static byte[] Encrypt1(string data, byte[] iv, byte[] key)
      {
         byte[] encryptedData = null;

         using (AesCryptoServiceProvider aes = new AesCryptoServiceProvider())
         {
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;
            aes.IV = iv;
            aes.Key = key;

            try
            {
               using (ICryptoTransform transformer = aes.CreateEncryptor())
               {
                  using (MemoryStream memStream = new MemoryStream())
                  {
                     using (CryptoStream cryptoStream = new CryptoStream(memStream, transformer, CryptoStreamMode.Write))
                     {
                        using (StreamWriter writer = new StreamWriter(cryptoStream))
                           writer.Write(data);

                        encryptedData = memStream.ToArray();
                     }
                  }

               }
            }
            catch { }
         }

         return encryptedData;
      }

      public static string Decrypt1(byte[] data, byte[] iv, byte[] key)
      {
         string decryptedData = null;

         using (AesCryptoServiceProvider aes = new AesCryptoServiceProvider())
         {
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;
            aes.IV = iv;
            aes.Key = key;

            try
            {
               using (ICryptoTransform transformer = aes.CreateEncryptor())
               {
                  using (MemoryStream memStream = new MemoryStream(data))
                  {
                     using (CryptoStream cryptoStream = new CryptoStream(memStream, transformer, CryptoStreamMode.Read))
                     {
                        using (StreamReader reader = new StreamReader(cryptoStream))
                           decryptedData = reader.ReadToEnd();
                     }
                  }
               }
            }
            catch { }
         }

         return decryptedData;
      }

      public static byte[] Encrypt(string data, byte[] iv, byte[] key, CipherMode mode, PaddingMode padding)
      {
         byte[] encryptedData = null;

         using (AesCryptoServiceProvider aes = new AesCryptoServiceProvider())
         {
            aes.Mode = mode;
            aes.Padding = padding;

            try
            {
               using (ICryptoTransform transformer = aes.CreateEncryptor(key, iv))
                  encryptedData = transformer.Encrypt(data);
            }
            catch { }
         }

         return encryptedData;
      }

      public static string Decrypt(byte[] data, byte[] iv, byte[] key, CipherMode mode, PaddingMode padding)
      {
         string decryptedData = null;

         using (AesCryptoServiceProvider aes = new AesCryptoServiceProvider())
         {
            aes.Mode = mode;
            aes.Padding = padding;

            try
            {
               using (ICryptoTransform transformer = aes.CreateDecryptor(key, iv))
                  decryptedData = transformer.Decrypt(data);
            }
            catch { }
         }

         return decryptedData;
      }

      public static string Decrypt(byte[] data, byte[] iv, byte[] key)
      {
         string decryptedData = null;

         using (AesCryptoServiceProvider aes = new AesCryptoServiceProvider())
         {
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            try
            {
               using (ICryptoTransform transformer = aes.CreateDecryptor(key, iv))
                  decryptedData = transformer.Decrypt(data);
            }
            catch { }
         }

         return decryptedData;
      }
   }
}
