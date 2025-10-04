using System;
using System.Windows.Forms;

namespace Vault
{
   public partial class NewVaultForm : Form
   {
      public VaultXml.Vault Vault { get; private set; }
      public VaultXml.Set Set { get; private set; }

      public NewVaultForm()
      {
         InitializeComponent();
      }

      private void cancelButton_Click(object sender, EventArgs e)
      {
         this.Close();
      }

      private void createButton_Click(object sender, EventArgs e)
      {
         // Check password
         if (password1TextBox.Text.Length == 0 || password1TextBox.Text != password2TextBox.Text)
         {
            // Tell the user to enter a password
            var confirmResult = MessageBox.Show("Your passwords do not match!", "Invalid Entry", MessageBoxButtons.OK);
            return;
         }

         SaveFileDialog saveDialog = new SaveFileDialog();

         saveDialog.FileName = nameTextBox.Text + ".xml";
         saveDialog.DefaultExt = ".xml";
         saveDialog.Filter = "xml files (*.xml)|*.xml|All files (*.*)|*.*";
         saveDialog.FilterIndex = 1;
         saveDialog.RestoreDirectory = true;

         if (saveDialog.ShowDialog() != DialogResult.OK)
            return;

         Vault = new VaultXml.Vault(saveDialog.FileName);
         if (Vault == null)
            return;

         Crypter crypter = Crypter.Create(EncType.AES, password1TextBox.Text);
         Set = new VaultXml.Set(nameTextBox.Text, crypter);
         Vault.Sets.Add(Set);
         new WaitForm(Vault).ShowDialog();

         this.DialogResult = System.Windows.Forms.DialogResult.OK;
         this.Close();
      }
   }
}
