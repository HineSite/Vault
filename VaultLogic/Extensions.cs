using System.Xml.Linq;

namespace Vault
{
   public static class Extensions
   {
      public static string GetValue(this XElement thisElement, string name, string defaultVaule)
      {
         if (thisElement == null || thisElement.Element(name) == null)
            return defaultVaule;

         return thisElement.Element(name).Value;
      }
   }
}
