using System.Security.Cryptography;

namespace Security
{
   public class RSAParams
   {
      public string Modulus { get; private set; }
      public string Exponent { get; private set; }
      public string P { get; private set; }
      public string Q { get; private set; }
      public string DP { get; private set; }
      public string DQ { get; private set; }
      public string IQ { get; private set; }
      public string D { get; private set; }

      private RSAParams() { }

      public static RSAParams ToPublicKey(RSAParams privateParams)
      {
         return new RSAParams()
         {
            Modulus = privateParams.Modulus,
            Exponent = privateParams.Exponent
         };
      }

      public static RSAParams ToHex(RSAParameters paramerts)
      {
         return new RSAParams()
         {
            Modulus = paramerts.Modulus.ConvertToHex(),
            Exponent = paramerts.Exponent.ConvertToHex(),
            P = paramerts.P.ConvertToHex(),
            Q = paramerts.Q.ConvertToHex(),
            DP = paramerts.DP.ConvertToHex(),
            DQ = paramerts.DQ.ConvertToHex(),
            IQ = paramerts.InverseQ.ConvertToHex(),
            D = paramerts.D.ConvertToHex()
         };
      }

      public static RSAParams ToBase64(RSAParameters paramerts)
      {
         return new RSAParams()
         {
            Modulus = paramerts.Modulus.ConvertToBase64(),
            Exponent = paramerts.Exponent.ConvertToBase64(),
            P = paramerts.P.ConvertToBase64(),
            Q = paramerts.Q.ConvertToBase64(),
            DP = paramerts.DP.ConvertToBase64(),
            DQ = paramerts.DQ.ConvertToBase64(),
            IQ = paramerts.InverseQ.ConvertToBase64(),
            D = paramerts.D.ConvertToBase64()
         };
      }
   }
}
