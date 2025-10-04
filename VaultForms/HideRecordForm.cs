using System;
using System.Windows.Forms;

namespace Vault
{
   public partial class HideRecordForm : Form
   {
      public bool HideRecord = false;

      public HideRecordForm()
      {
         InitializeComponent();
      }

      private void hideButton_Click(object sender, EventArgs e)
      {
         HideRecord = true;

         Close();
      }

      private void cancelButton_Click(object sender, EventArgs e)
      {
         this.Close();
      }
   }
}
