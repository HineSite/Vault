using System;
using System.Windows.Forms;

namespace Vault
{
   public partial class PasswordRecordControl : UserControl
   {
      public event EventHandler OnBubbleClick = null;

      public VaultXml.Record Record { get; private set; }

      public PasswordRecordControl(VaultXml.Record record)
      {
         InitializeComponent();

         Record = record;
      }

      private void PasswordRecordControl_Load(object sender, EventArgs e)
      {
         UpdateLabels();

         this.Click += new EventHandler(control_Click);
         foreach (Control control in this.Controls)
            control.Click += new EventHandler(control_Click);
      }

      private void UpdateLabels()
      {
         descriptionLabel.Text = Record.Description;
         usernameLabel.Text = string.Empty;
         passwordLabel.Text = string.Empty;

         for (int i = 0; i < Record.Username.Length; i++)
            usernameLabel.Text += "•";

         for (int i = 0; i < Record.Password.Length; i++)
            passwordLabel.Text += "•";
      }

      public void UpdateRecord(VaultXml.Record record)
      {
         Record = record;
         UpdateLabels();
      }

      private void control_Click(object sender, EventArgs e)
      {
         if (OnBubbleClick == null)
            return;

         OnBubbleClick(this, e);
      }

      public string GetUsername()
      {
         return Record.Username;
      }

      public void ShowUsername()
      {
         usernameLabel.Text = Record.Username;
      }

      public void HideUsername()
      {
         usernameLabel.Text = string.Empty;
         for (int i = 0; i < Record.Username.Length; i++)
            usernameLabel.Text += "•";
      }

      public string GetPassword()
      {
         return Record.Password;
      }

      public void ShowPassword()
      {
         passwordLabel.Text = Record.Password;
      }

      public void HidePassword()
      {
         passwordLabel.Text = string.Empty;
         for (int i = 0; i < Record.Password.Length; i++)
            passwordLabel.Text += "•";
      }
   }
}
