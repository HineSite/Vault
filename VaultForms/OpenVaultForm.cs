using System;
using System.Windows.Forms;

namespace Vault
{
   public partial class OpenVaultForm : Form
   {
      public VaultXml.Vault Vault { get; private set; }
      public VaultXml.Set Set { get; private set; }

      public OpenVaultForm()
      {
         InitializeComponent();
      }

      private void selectFileButton_Click(object sender, EventArgs e)
      {
         OpenFileDialog openDialog = new OpenFileDialog();

         openDialog.FileName = fileTextBox.Text + ".xml";
         openDialog.DefaultExt = ".xml";
         openDialog.Filter = "xml files (*.xml)|*.xml|All files (*.*)|*.*";
         openDialog.FilterIndex = 1;
         openDialog.RestoreDirectory = true;

         if (openDialog.ShowDialog() != DialogResult.OK)
            return;

         fileTextBox.Text = openDialog.FileName;
      }

      private void cancelButton_Click(object sender, EventArgs e)
      {
         this.Close();
      }

      private void openButton_Click(object sender, EventArgs e)
      {
         Vault = VaultXml.Vault.Load(fileTextBox.Text);
         if (Vault == null || string.IsNullOrWhiteSpace(passwordTextBox.Text))
            return;

         Crypter crypter = Crypter.CreateSettable(passwordTextBox.Text);
         WaitForm waitForm = new WaitForm(Vault, 0, crypter);
         waitForm.ShowDialog();
         Set = waitForm.Set;

         if (Set == null)
         {
            var confirmResult = MessageBox.Show("It appears as though you have entered an incorrect password.\n\nTry Again", "Invalid Password", MessageBoxButtons.OK);
            return;
         }

         this.DialogResult = System.Windows.Forms.DialogResult.OK;
         this.Close();
      }
   }
}
