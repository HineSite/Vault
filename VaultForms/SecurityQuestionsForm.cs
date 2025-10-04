using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Vault.VaultXml;

namespace Vault
{
   public partial class SecurityQuestionsForm : Form
   {
      private VaultXml.Vault _vault = null;
      private VaultXml.Record _record = null;

      public SecurityQuestionsForm(VaultXml.Vault vault, VaultXml.Record record)
      {
         InitializeComponent();

         _vault = vault;
         _record = record;
      }

      public List<SecurityQuestion> GetSecurityQuestions()
      {
         List<SecurityQuestion> questions = new List<SecurityQuestion>();
         Control groupBox = null;
         Control questionBox = null;
         Control answerBox = null;

         for (int i = 0; i <= 4; i++)
         {
            groupBox = this.Controls["security" + i + "GroupBox"];
            questionBox = groupBox.Controls["security" + i + "QuestionTextBox"];
            answerBox = groupBox.Controls["security" + i + "AnswerTextBox"];

            if (questionBox.Text.Length > 0 || answerBox.Text.Length > 0)
               questions.Add(new SecurityQuestion(questionBox.Text, answerBox.Text));
         }

         return questions;
      }

      private void SecurityQuestionsForm_Load(object sender, EventArgs e)
      {
         Control groupBox = null;
         Control questionBox = null;
         Control answerBox = null;

         if (_record != null && _record.SecurityQuestions != null)
         {
            for (int i = Math.Min(5, _record.SecurityQuestions.Count) - 1; i >= 0; i--)
            {
               groupBox = this.Controls["security" + i + "GroupBox"];
               questionBox = groupBox.Controls["security" + i + "QuestionTextBox"];
               answerBox = groupBox.Controls["security" + i + "AnswerTextBox"];

               questionBox.Text = _record.SecurityQuestions[i].Question;
               answerBox.Text = _record.SecurityQuestions[i].Answer;
            }
         }
      }

      private void Save()
      {
         if (_record == null)
            return;

         _record.UpdateSecurityQuestions(GetSecurityQuestions());
         new WaitForm(_vault).ShowDialog();
      }

      private void saveButton_Click(object sender, EventArgs e)
      {
         Save();
         this.Close();
      }

      private void cancelButton_Click(object sender, EventArgs e)
      {
         // Check for changes
         this.Close();
      }
   }
}
