using System;
using System.Windows.Forms;

namespace Vault
{
   public partial class ChangePasswordForm : Form
   {
      private VaultXml.Vault _vault = null;
      private VaultXml.Set _set = null;

      public ChangePasswordForm(VaultXml.Vault vault, VaultXml.Set set)
      {
         _vault = vault;
         _set = set;

         InitializeComponent();
      }

      private void createButton_Click(object sender, EventArgs e)
      {
         // Check password
         if (newPasswordTextBox.Text.Length == 0 || newPasswordTextBox.Text != confirmPasswordTextBox.Text)
         {
            // Tell the user to enter a password
            MessageBox.Show("Your passwords do not match!", "Invalid Entry", MessageBoxButtons.OK);

            return;
         }

         // Check old password
         if (oldPasswordTextBox.Text.Length == 0)
         {
            // Tell the user to enter a password
            MessageBox.Show("You must specify your old password in order to change it.", "Invalid Entry", MessageBoxButtons.OK);

            return;
         }

         if (_set.Crypter.ChangePassword(oldPasswordTextBox.Text, newPasswordTextBox.Text))
         {
            new WaitForm(_vault).ShowDialog();

            base.Close();
         }
         else
         {
            MessageBox.Show("You appear to have entered an invalid password.", "Invalid Entry", MessageBoxButtons.OK);
         }
      }

      private void cancelButton_Click(object sender, EventArgs e)
      {
         base.Close();
      }
   }
}
