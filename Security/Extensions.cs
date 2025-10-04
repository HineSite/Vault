using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Security
{
   public static class Extensions
   {
      public static RSAParameters ToPublicKey(this RSAParameters privateParams)
      {
         return new RSAParameters()
         {
            Modulus = privateParams.Modulus,
            Exponent = privateParams.Exponent
         };
      }

      public static string ConvertToBase64(this byte[] bytes)
      {
         if (bytes == null)
            return null;

         return Convert.ToBase64String(bytes);
      }

      public static byte[] ConvertFromBase64(this string data)
      {
         if (data == null)
            return null;

         return Convert.FromBase64String(data);
      }

      public static string ConvertToHex(this byte[] bytes)
      {
         if (bytes == null)
            return null;

         StringBuilder builder = new StringBuilder();
         foreach (byte bite in bytes)
            builder.Append(bite.ToString("x2"));

         return builder.ToString();
      }

      public static byte[] ConvertHexToBytes(this string hexString)
      {
         List<byte> buffer = new List<byte>();
         int strCount = 0;
         string hexPair = "";

         while (true)
         {
            if (strCount > (hexString.Length - 2))
               break;

            hexPair = hexString.Substring(strCount, 2);
            strCount += 2;

            buffer.Add(Convert.ToByte(Convert.ToInt32(hexPair, 16)));
         }

         return buffer.ToArray();
      }

      public static byte[] GenerateNewKey(this SymmetricAlgorithm algo, int length)
      {
         if (algo.ValidKeySize(length))
         {
            algo.KeySize = length;
            algo.GenerateKey();
            return algo.Key;
         }

         return null;
      }

      public static byte[] Encrypt(this ICryptoTransform transformer, string data)
      {
         byte[] encryptedData = null;

         using (MemoryStream memStream = new MemoryStream())
         {
            using (CryptoStream cryptoStream = new CryptoStream(memStream, transformer, CryptoStreamMode.Write))
            {
               using (StreamWriter writer = new StreamWriter(cryptoStream))
                  writer.Write(data);

               encryptedData = memStream.ToArray();
            }
         }

         return encryptedData;
      }

      public static string Decrypt(this ICryptoTransform transformer, byte[] data)
      {
         string decryptedData = null;

         using (MemoryStream memStream = new MemoryStream(data))
         {
            using (CryptoStream cryptoStream = new CryptoStream(memStream, transformer, CryptoStreamMode.Read))
            {
               using (StreamReader reader = new StreamReader(cryptoStream))
                  decryptedData = reader.ReadToEnd();
            }
         }

         return decryptedData;
      }
   }
}
