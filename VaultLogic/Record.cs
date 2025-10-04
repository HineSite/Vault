using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Xml.Linq;

namespace Vault.VaultXml
{
   public class Record : EqualityComparer<Record>
   {
      private List<SecurityQuestion> _securityQuestions = new List<SecurityQuestion>();

      public string Description { get; private set; }
      public string Site { get; private set; }
      public string Email { get; private set; }
      public string Username { get; private set; }
      public string Password { get; private set; }
      public string Notes { get; private set; }
      public bool Hidden { get; private set; }

      public ReadOnlyCollection<SecurityQuestion> SecurityQuestions
      {
         get
         {
            return _securityQuestions.AsReadOnly();
         }
      }

      private Record() { }

      public Record(string description, string site, string email, string username, string password, string notes)
      {
         Description = description;
         Site = site;
         Email = email;
         Username = username;
         Password = password;
         Notes = notes;
      }

      public void Update(string description, string site, string email, string username, string password, string notes)
      {
         Description = description;
         Site = site;
         Email = email;
         Username = username;
         Password = password;
         Notes = notes;
      }

      public void Hide()
      {
         Hidden = true;
      }

      public void UpdateSecurityQuestions(List<SecurityQuestion> questions)
      {
         _securityQuestions.Clear();
         _securityQuestions.AddRange(questions);
      }

      public XElement ToXml()
      {
         XElement xRecord = new XElement("record");
         xRecord.Add(new XElement("description", Description));
         xRecord.Add(new XElement("site", Site));
         xRecord.Add(new XElement("email", Email));
         xRecord.Add(new XElement("username", Username));
         xRecord.Add(new XElement("password", Password));
         xRecord.Add(new XElement("notes", Notes));
         xRecord.Add(new XElement("hidden", Hidden));

         XElement xSecurityQuestions = new XElement("securityQuestions");
         foreach (XElement xSecurityQuestion in SecurityQuestions.Select(o => o.ToXml()))
            xSecurityQuestions.Add(xSecurityQuestion);

         xRecord.Add(xSecurityQuestions);

         return xRecord;
      }

      public static Record Load(XElement xRecord)
      {
         Record record = new Record();
         record._securityQuestions = new List<SecurityQuestion>();

         record.Description = xRecord.Element("description").Value;
         record.Site = xRecord.Element("site").Value;
         record.Email = xRecord.Element("email").Value;
         record.Username = xRecord.Element("username").Value;
         record.Password = xRecord.Element("password").Value;
         record.Notes = xRecord.Element("notes").Value;
         record.Hidden = bool.Parse(xRecord.GetValue("hidden", Boolean.FalseString));

         XElement xSecurityQuestions = xRecord.Element("securityQuestions");
         foreach (XElement xSecurityQuestion in xSecurityQuestions.Elements("securityQuestion"))
            record._securityQuestions.Add(SecurityQuestion.Load(xSecurityQuestion));

         return record;
      }

      public override bool Equals(object obj)
      {
         if (obj == null)
            return false;

         return this.Equals(obj as Record);
      }

      public bool Equals(Record record)
      {
         if (record == null)
            return false;

         if (System.Object.ReferenceEquals(this, record))
            return true;

         if (this.Description != record.Description ||
            this.Site != record.Site ||
            this.Email != record.Email ||
            this.Username != record.Username ||
            this.Password != record.Password ||
            this.Notes != record.Notes ||
            this.Hidden != record.Hidden ||
            this.SecurityQuestions != record.SecurityQuestions)
         {
            return false;
         }

         return true;
      }

      public static bool operator == (Record a, Record b)
      {
         if (System.Object.ReferenceEquals(a, b))
            return true;

         if (System.Object.ReferenceEquals(a, null) || System.Object.ReferenceEquals(b, null))
            return false;

         return a.Equals(b);
      }

      public static bool operator != (Record a, Record b)
      {
         return !(a == b);
      }

      public override bool Equals(Record x, Record y)
      {
         if (System.Object.ReferenceEquals(x, y))
            return true;

         if (x == null || y == null)
            return false;

         return x.Equals(y);
      }

      public override int GetHashCode(Record obj)
      {
         if (obj == null)
            return 0;

         return obj.GetHashCode();
      }

      public override int GetHashCode()
      {
         int hash = this.Description.GetHashCode() ^
         this.Site.GetHashCode() ^
         this.Email.GetHashCode() ^
         this.Username.GetHashCode() ^
         this.Password.GetHashCode() ^
         this.Notes.GetHashCode() ^
         this.Hidden.GetHashCode();

         foreach (SecurityQuestion question in this.SecurityQuestions)
            hash ^= question.GetHashCode();

         return hash;
      }
   }
}
