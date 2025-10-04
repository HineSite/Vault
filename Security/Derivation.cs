using System.Security.Cryptography;

namespace Security
{
   public class Derivation
   {
      public static byte[] DeriveFrom(string password, int derivationLength, byte[] salt, int iterations = 2000)
      {
         Rfc2898DeriveBytes RfcBytes = new Rfc2898DeriveBytes(password, salt, iterations);
         return RfcBytes.GetBytes(derivationLength);
      }
   }
}
