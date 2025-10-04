using System.Collections.Generic;
using System.Xml.Linq;

namespace Vault.VaultXml
{
   public class SecurityQuestion : EqualityComparer<SecurityQuestion>
   {
      public string Question { get; private set; }
      public string Answer { get; private set; }

      private SecurityQuestion() { }

      public SecurityQuestion(string question, string answer)
      {
         Question = question;
         Answer = answer;
      }

      public XElement ToXml()
      {
         XElement xRecord = new XElement("securityQuestion");
         xRecord.Add(new XElement("question", Question));
         xRecord.Add(new XElement("answer", Answer));

         return xRecord;
      }

      public static SecurityQuestion Load(XElement xRecord)
      {
         SecurityQuestion sq = new SecurityQuestion();

         sq.Question = xRecord.Element("question").Value;
         sq.Answer = xRecord.Element("answer").Value;

         return sq;
      }

      public override bool Equals(object obj)
      {
         if (obj == null)
            return false;

         return this.Equals(obj as SecurityQuestion);
      }

      public bool Equals(SecurityQuestion securityQuestion)
      {
         if (securityQuestion == null)
            return false;

         if (System.Object.ReferenceEquals(this, securityQuestion))
            return true;

         if (this.Question != securityQuestion.Question ||
            this.Answer != securityQuestion.Answer)
         {
            return false;
         }

         return true;
      }

      public static bool operator ==(SecurityQuestion a, SecurityQuestion b)
      {
         if (System.Object.ReferenceEquals(a, b))
            return true;

         if (a == null || b == null)
            return false;

         return a.Equals(b);
      }

      public static bool operator !=(SecurityQuestion a, SecurityQuestion b)
      {
         return !(a == b);
      }

      public override bool Equals(SecurityQuestion x, SecurityQuestion y)
      {
         if (System.Object.ReferenceEquals(x, y))
            return true;

         if (x == null || y == null)
            return false;

         return x.Equals(y);
      }

      public override int GetHashCode(SecurityQuestion obj)
      {
         if (obj == null)
            return 0;

         return obj.GetHashCode();
      }

      public override int GetHashCode()
      {
         return (this.Question.GetHashCode() ^ this.Answer.GetHashCode());
      }
   }
}
