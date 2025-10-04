using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Vault.VaultXml;

namespace Vault
{
   public partial class RecordForm : Form
   {
      private VaultXml.Vault _vault = null;
      private VaultXml.Set _set = null;
      private List<SecurityQuestion> _securityQuestions = null;
      private Timer _passwordPeekTimer = null;

      public VaultXml.Record Record { get; private set; }

      private RecordForm()
      {
         InitializeComponent();
      }

      private void PasswordDataForm_Load(object sender, EventArgs e)
      {
         if (Record != null)
         {
            descriptionTextBox.Text = Record.Description.Trim();
            urlTextBox.Text = Record.Site.Trim();
            emailTextBox.Text = Record.Email.Trim();
            usernameTextBox.Text = Record.Username.Trim();
            passwordTextBox.Text = Record.Password.Trim();
            notesTextBox.Text = Record.Notes.Trim();
            hideButton.Enabled = true;

            if (Record.SecurityQuestions.Count > 0)
               securityQuestionsDescLabel.Text = "You have " + Record.SecurityQuestions.Count + " security questions defined";

            securityQuestionsLinkLabel.Text = "Click here to edit your security questions";
         }
      }

      public static RecordForm NewPasswordForm(VaultXml.Vault vault, VaultXml.Set set)
      {
         RecordForm form = new RecordForm();
         form._vault = vault;
         form._set = set;

         return form;
      }

      public static RecordForm EditPasswordForm(VaultXml.Vault vault, VaultXml.Record record)
      {
         RecordForm form = new RecordForm();
         form._vault = vault;
         form.Record = record;

         return form;
      }

      #region Main Buttons
      private void securityQuestionsLinkLabel_Click(object sender, EventArgs e)
      {
         // Open security questions dialog
         SecurityQuestionsForm form = new SecurityQuestionsForm(_vault, Record);
         form.ShowDialog();

         if (Record == null) // If record is null, store Q&As until this record is saved
            _securityQuestions = form.GetSecurityQuestions();
      }

      private void hideButton_Click(object sender, EventArgs e)
      {
         // Click okay to perminetttally hide this record

         HideRecordForm form = new HideRecordForm();
         form.ShowDialog();

         if (form.HideRecord)
         {
            // Check if anything was updated before closing

            Record.Hide();
            new WaitForm(_vault).ShowDialog();
            DialogResult = System.Windows.Forms.DialogResult.OK;
            Close();
         }
      }

      private void cancelButton_Click(object sender, EventArgs e)
      {
         // Check if anything was updated before closing

         Close();
      }

      private void copyPasswordButton_Click(object sender, EventArgs e)
      {
         if (string.IsNullOrEmpty(passwordTextBox.Text))
         {
            Clipboard.Clear();
            return;
         }

         Clipboard.SetText(passwordTextBox.Text);
      }

      private void peekButton_MouseDown(object sender, MouseEventArgs e)
      {
         _passwordPeekTimer = new Timer();
         _passwordPeekTimer.Interval = 500;
         _passwordPeekTimer.Tick += delegate
         {
            _passwordPeekTimer.Stop();
            passwordTextBox.UseSystemPasswordChar = false;
         };
         _passwordPeekTimer.Start();
      }

      private void peekButton_MouseUp(object sender, MouseEventArgs e)
      {
         _passwordPeekTimer.Stop();
         passwordTextBox.UseSystemPasswordChar = true;
      }

      private void peekButton_MouseCaptureChanged(object sender, EventArgs e)
      {
         _passwordPeekTimer.Stop();
         passwordTextBox.UseSystemPasswordChar = true;
      }

      private void saveButton_Click(object sender, EventArgs e)
      {
         if (Record != null)
         {
            Record.Update
            (
               descriptionTextBox.Text.Trim(),
               urlTextBox.Text.Trim(),
               emailTextBox.Text.Trim(),
               usernameTextBox.Text.Trim(),
               passwordTextBox.Text.Trim(),
               notesTextBox.Text.Trim()
            );
         }
         else
         {
            VaultXml.Record record = new VaultXml.Record
            (
               descriptionTextBox.Text.Trim(),
               urlTextBox.Text.Trim(),
               emailTextBox.Text.Trim(),
               usernameTextBox.Text.Trim(),
               passwordTextBox.Text.Trim(),
               notesTextBox.Text.Trim()
            );

            if (_securityQuestions != null)
               record.UpdateSecurityQuestions(_securityQuestions);

            _set.AddRecord(record);
            Record = record;
         }

         new WaitForm(_vault).ShowDialog();
         DialogResult = System.Windows.Forms.DialogResult.OK;
         Close();
      }
      #endregion
   }
}
