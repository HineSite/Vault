using System;
using System.Security.Cryptography;
using System.Text;

namespace Security
{
   public class TripleDES
   {
      public static byte[] Encrypt(string str, byte[] key)
      {
         return Encrypt(str, key, CipherMode.ECB, PaddingMode.PKCS7);
      }
      public static byte[] Encrypt(byte[] data, byte[] key)
      {
         return Encrypt(data, key, CipherMode.ECB, PaddingMode.PKCS7);
      }

      public static byte[] Encrypt(string str, byte[] key, CipherMode mode, PaddingMode padding)
      {
         byte[] bytedStr = null;

         if (string.IsNullOrEmpty(str))
            return null;

         bytedStr = Encoding.UTF8.GetBytes(str);

         if (bytedStr == null || bytedStr.Length == 0)
            return null;

         return Encrypt(bytedStr, key, mode, padding);
      }

      public static byte[] Encrypt(byte[] data, byte[] key, CipherMode mode, PaddingMode padding)
      {
         TripleDESCryptoServiceProvider tripleDES = new TripleDESCryptoServiceProvider();
         ICryptoTransform encryptor = null;
         byte[] bytedEnc = null;

         if (data == null || data.Length <= 0 || key == null || key.Length == 0)
            return null;

         tripleDES.Key = key;
         tripleDES.Mode = mode;
         tripleDES.Padding = padding;

         try
         {
            encryptor = tripleDES.CreateEncryptor();
            bytedEnc = encryptor.TransformFinalBlock(data, 0, data.Length);
         }
         catch { }

         tripleDES.Clear();

         if (bytedEnc != null)
            return bytedEnc;

         return null;
      }

      public static string Decrypt(string str, byte[] key)
      {
         return Decrypt(str, key, CipherMode.ECB, PaddingMode.PKCS7);
      }

      public static byte[] Decrypt(byte[] data, byte[] key)
      {
         return Decrypt(data, key, CipherMode.ECB, PaddingMode.PKCS7);
      }

      public static string Decrypt(string str, byte[] key, CipherMode mode, PaddingMode padding)
      {
         TripleDESCryptoServiceProvider tripleDES = new TripleDESCryptoServiceProvider();
         ICryptoTransform decryptor = null;
         byte[] bytedStr = null;
         byte[] bytedEnc = null;

         if (string.IsNullOrEmpty(str) || key.Length <= 0)
            return string.Empty;

         try
         {
            bytedStr = Convert.FromBase64String(str);
         }
         catch { }

         if (bytedStr == null)
            return string.Empty;

         if (bytedStr.Length <= 0)
            return string.Empty;

         tripleDES.Key = key;
         tripleDES.Mode = mode;
         tripleDES.Padding = padding;

         try
         {
            decryptor = tripleDES.CreateDecryptor();
            bytedEnc = decryptor.TransformFinalBlock(bytedStr, 0, bytedStr.Length);
         }
         catch { }

         tripleDES.Clear();

         if (bytedEnc != null)
            return Encoding.UTF8.GetString(bytedEnc);

         return null;
      }

      public static byte[] Decrypt(byte[] data, byte[] key, CipherMode mode, PaddingMode padding)
      {
         TripleDESCryptoServiceProvider tripleDES = new TripleDESCryptoServiceProvider();
         ICryptoTransform decryptor = null;
         byte[] bytedDec = null;

         if (data == null || data.Length == 0)
            return new byte[0];

         if (key == null || key.Length == 0)
            return null;

         tripleDES.Key = key;
         tripleDES.Mode = mode;
         tripleDES.Padding = padding;

         try
         {
            decryptor = tripleDES.CreateDecryptor();
            bytedDec = decryptor.TransformFinalBlock(data, 0, data.Length);
         }
         catch { }

         tripleDES.Clear();

         if (bytedDec != null)
            return bytedDec;

         return null;
      }
   }
}
