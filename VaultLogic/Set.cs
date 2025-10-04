using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using Security;
using System.Reflection;

namespace Vault.VaultXml
{
   public class Set
   {
      private XElement _xSet = null;
      private List<Record> _records = new List<Record>();

      public string Version { get; private set; }
      public string Name { get; private set; }
      public Crypter Crypter = null;

      public List<Record> Records
      {
         get
         {
            return _records.Where(o => !o.Hidden).ToList();
         }
      }

      private Set() { }
      
      public Set(string name, Crypter crypter)
      {
         Name = name;
         Crypter = crypter;
         _records = new List<Record>();
      }

      public bool Decrypt(Crypter crypter)
      {
         Crypter = crypter;

         EncType encType = (EncType)Enum.Parse(typeof(EncType), _xSet.Element("encType").Value);
         int keyLength = int.Parse(_xSet.Element("keyLength").Value);
         int iterations = int.Parse(_xSet.Element("iterations").Value);
         byte[] iv = Convert.FromBase64String(_xSet.Element("iv").Value);
         byte[] salt = Convert.FromBase64String(_xSet.Element("salt").Value);

         crypter.Set(encType, keyLength, iterations, iv, salt);

         string records = crypter.Decrypt(_xSet.Element("records").Value);
         if (records == null)
         {
            // Invalid password
            return false;
         }

         XElement xRecords = XElement.Parse("<records>" + records + "</records>");

         foreach (XElement xRecord in xRecords.Elements("record"))
            _records.Add(Record.Load(xRecord));

         return true;
      }

      public XElement ToXml()
      {
         XElement xSet = new XElement("set");
         xSet.Add(new XElement("version", Assembly.GetEntryAssembly().GetName().Version));
         xSet.Add(new XElement("name", Name));

         if (Crypter == null)
         {
            if (_xSet == null)
            {
               xSet.Add(new XElement("records", ""));
            }
            else
            {
               xSet.Add(_xSet.Element("records"));
               xSet.Add(_xSet.Element("encType"));
               xSet.Add(_xSet.Element("keyLength"));
               xSet.Add(_xSet.Element("salt"));
               xSet.Add(_xSet.Element("iv"));
               xSet.Add(_xSet.Element("iterations"));
            }
         }
         else
         {
            Crypter.Regenerate();
            xSet.Add(new XElement("encType", Crypter.EncType.ToString()));
            xSet.Add(new XElement("keyLength", Crypter.KeyLength.ToString()));
            xSet.Add(new XElement("salt", Crypter.DerivationSalt.ConvertToBase64()));
            xSet.Add(new XElement("iv", Crypter.IV.ConvertToBase64()));
            xSet.Add(new XElement("iterations", Crypter.Iterations.ToString()));

            StringBuilder records = new StringBuilder();
            foreach (XElement xRecord in _records.Select(o => o.ToXml()))
               records.Append(xRecord.ToString());

            if (records.Length > 0)
            {
               xSet.Add(new XElement("records", Crypter.Encrypt(records.ToString())));
            }
            else
            {
               xSet.Add(new XElement("records", ""));
            }
         }

         return xSet;
      }

      public void AddRecord(Record record)
      {
         if (record == null)
            return;

         _records.Add(record);
      }

      public static Set Load(XElement xSet)
      {
         Set set = new Set();
         set._xSet = xSet;
         set._records = new List<Record>();
         set.Name = xSet.Element("name").Value;

         return set;
      }
   }
}
