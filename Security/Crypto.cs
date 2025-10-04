using System;
using System.Security.Cryptography;
using System.Text;

namespace Security
{
   public class Crypto
   {
      public static string CreateSalt(int length)
      {
         RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider();
         StringBuilder salt = new StringBuilder();
         byte[] buffer = null;

         while (salt.Length < length)
         {
            buffer = new byte[length];
            rng.GetBytes(buffer);

            salt.Append(Convert.ToBase64String(buffer));
         }

         rng.Dispose();

         return salt.ToString().Substring(0, length);
      }

      public static byte[] CreateByteSalt(int length)
      {
         byte[] salt = new byte[length];
         RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider();
         rng.GetBytes(salt);

         return salt;
      }

      public static byte[] Md5(string words)
      {
         return Hash(new MD5CryptoServiceProvider(), words);
      }

      public static byte[] Sha1(string words)
      {
         return Hash(new SHA1CryptoServiceProvider(), words);
      }

      public static byte[] Sha256(string words)
      {
         return Hash(new SHA256CryptoServiceProvider(), words);
      }

      public static byte[] Sha256(byte[] words)
      {
         return Hash(new SHA256CryptoServiceProvider(), words);
      }

      public static byte[] Sha512(string words)
      {
         return Hash(new SHA512CryptoServiceProvider(), words);
      }

      private static byte[] Hash(HashAlgorithm algorithm, string words)
      {
         return Hash(algorithm, Encoding.Default.GetBytes(words));
      }

      private static byte[] Hash(HashAlgorithm algorithm, byte[] words)
      {
         byte[] bytes = null;

         try
         {
            bytes = algorithm.ComputeHash(words);
         }
         catch { }

         algorithm.Clear();

         return bytes;
      }
   }
}
