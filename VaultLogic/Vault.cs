using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace Vault.VaultXml
{
   public class Vault
   {
      public string Path { get; private set; }
      public List<Set> Sets { get; private set; }

      private Vault() { }

      public Vault(string path)
      {
         Path = path;
         Sets = new List<Set>();
      }

      public XElement CreateDefault()
      {
         XElement xValut = new XElement("Vault");
         xValut.Add(new XElement("sets"));

         XDocument xDoc = new XDocument();
         xDoc.Add(xValut);
         xDoc.Save(Path);

         return xValut;
      }

      public XElement ToXml()
      {
         XElement xValut = new XElement("Vault");
         XElement xSets = new XElement("sets");

         foreach (XElement xSet in Sets.Select(o => o.ToXml()))
            xSets.Add(xSet);

         xValut.Add(xSets);

         return xValut;
      }

      public void Save()
      {
         ToXml().Save(Path);
      }

      public Set LoadSetByIndex(int index, Crypter crypter)
      {
         Set set = Sets[index];
         if (set.Decrypt(crypter))
            return set;

         return null;
      }

      public static Vault Load(string path)
      {
         if (!File.Exists(path))
            return null;

         Vault vault = new Vault();
         vault.Path = path;
         vault.Sets = new List<Set>();

         XElement xValut = XElement.Load(path);
         XElement xSets = xValut.Element("sets");
         foreach (XElement xSet in xSets.Elements("set"))
            vault.Sets.Add(Set.Load(xSet));

         return vault;
      }
   }
}
