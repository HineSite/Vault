using System.Linq;
using Security;

namespace Vault
{
   public sealed class Crypter
   {
      private string _password = string.Empty;
      private byte[] _derivationOnce = null;
      private int _keyLength { get; set; }
      private int _iterations { get; set; }
      private byte[] _iv { get; set; }
      private byte[] _derivationSalt { get; set; }
      private bool _set { get; set; }
      private bool _settable { get; set; }

      private byte[] _derivation
      {
         get
         {
            if (_derivationOnce == null)
               _derivationOnce = Derivation.DeriveFrom(_password, KeyLength, DerivationSalt, Iterations);

            return _derivationOnce;
         }
      }

      public EncType EncType { get; private set; }

      public int KeyLength
      {
         get
         {
            if (!IsValidLength(_keyLength))
               _keyLength = GetMaxKeyLength();

            return _keyLength;
         }

         private set
         {
            _keyLength = value;
         }
      }
      public int Iterations
      {
         get
         {
            if (_iterations < 1000)
               _iterations = 100000;

            return _iterations;
         }

         private set
         {
            _iterations = value;
         }
      }
      public byte[] IV
      {
         get
         {
            if (_iv == null)
               _iv = GenerateNewIv();

            return _iv;
         }

         private set
         {
            _iv = value;
         }
      }
      public byte[] DerivationSalt
      {
         get
         {
            if (_derivationSalt == null)
               _derivationSalt = Crypto.CreateByteSalt(16);

            return _derivationSalt;
         }

         private set
         {
            _derivationSalt = value;
         }
      }

      private Crypter(string password)
      {
         _password = password;
         _settable = true;
      }

      private Crypter(EncType encType, string password)
      {
         _set = true;
         EncType = encType;
         _password = password;
      }

      private int GetMaxKeyLength()
      {
         int length = 0;

         switch (EncType)
         {
            case EncType.AES:
               length = AES.LegalKeySizes.Last();
               break;
         }

         return length;
      }

      private bool IsValidLength(int length)
      {
         bool valid = false;

         switch (EncType)
         {
            case EncType.AES:
               valid = AES.LegalKeySizes.Contains(length);
               break;
         }

         return valid;
      }

      public bool ChangePassword(string oldPassword, string newPassword)
      {
         if (oldPassword != _password)
            return false;

         if (string.IsNullOrWhiteSpace(newPassword))
            return false;

         _password = newPassword;
         Regenerate();

         return true;
      }

      private byte[] GenerateNewIv()
      {
         byte[] iv = null;

         switch (EncType)
         {
            case EncType.AES:
            iv = AES.GenerateNewIV();
            break;
         }

         return iv;
      }

      public void Regenerate()
      {
         _derivationOnce = null;
         _iv = null;
         _derivationSalt = null;
      }

      public string Encrypt(string data)
      {
         byte[] encrypted = null;

         switch (EncType)
         {
            case EncType.AES:
            encrypted = AES.Encrypt(data, IV, _derivation);
            break;
         }

         if (encrypted == null)
            return null;

         return encrypted.ConvertToBase64();
      }

      public string Decrypt(string base64Data)
      {
         string decrypted = null;

         switch (EncType)
         {
            case EncType.AES:
               decrypted = AES.Decrypt(base64Data.ConvertFromBase64(), IV, _derivation);
               break;
         }

         return decrypted;
      }

      public bool Set(EncType encType, int keyLength, int iterations, byte[] iv, byte[] derivationSalt)
      {
         if (keyLength <= 0 || iterations < 1000 || iv == null || derivationSalt == null)
            return false;

         EncType = encType;
         KeyLength = keyLength;
         Iterations = iterations;
         IV = iv;
         DerivationSalt = derivationSalt;
         _set = true;

         return true;
      }

      public static Crypter CreateSettable(string password)
      {
         if (string.IsNullOrWhiteSpace(password))
            return null;

         return new Crypter(password);
      }

      public static Crypter Create(EncType encType, string password)
      {
         if (string.IsNullOrWhiteSpace(password))
            return null;
         
         return new Crypter(encType, password);
      }

      public static Crypter Create(string password, EncType encType, int keyLength, int iterations, byte[] iv, byte[] derivationSalt)
      {
         if (string.IsNullOrWhiteSpace(password) || keyLength <= 0 || iterations < 1000 || iv == null || derivationSalt == null)
            return null;

         return new Crypter(encType, password)
         {
            KeyLength = keyLength,
            Iterations = iterations,
            IV = iv,
            DerivationSalt = derivationSalt
         };
      }
   }
}
