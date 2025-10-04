using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Vault
{
   public partial class RecordsListForm : Form
   {
      private VaultXml.Vault _openedVault = null;
      private VaultXml.Set _openedSet = null;
      private PasswordRecordControl _selectedControl = null;
      private Timer _showUsernameTimer = null;
      private Timer _showPasswordTimer = null;
      private int _lastRecordY = 0;

      public RecordsListForm()
      {
         InitializeComponent();
      }

      private void OpenVault(VaultXml.Vault vault, VaultXml.Set set)
      {
         CloseVault();
         _openedVault = vault;
         _openedSet = set;

         DrawRecords();
      }

      private void AddRecord(VaultXml.Record record)
      {
         PasswordRecordControl con = new PasswordRecordControl(record);
         con.Location = new Point(0, _lastRecordY);
         con.Cursor = Cursors.Hand;
         if (_lastRecordY == 0)
            con.Focus();

         con.OnBubbleClick += new EventHandler(PasswordRecordControl_Click);
         passwordPanel.Controls.Add(con);
         _lastRecordY += 23;
      }

      private void DrawRecords()
      {
         if (_openedVault != null && _openedSet != null)
         {
            addRecordButton.Enabled = true;
            closeVaultMenuStripItem.Enabled = true;
            changePasswordMenuStripItem.Enabled = true;

            if (_openedSet.Records.Count > 0)
            {
               //Add records to form
               foreach (VaultXml.Record record in _openedSet.Records)
                  AddRecord(record);
            }
         }
      }

      private void RedrawRecords()
      {
         ClearForm();
         DrawRecords();
      }

      private void ClearForm()
      {
         _showUsernameTimer = null;
         _showPasswordTimer = null;
         _selectedControl = null;
         passwordPanel.Controls.Clear();
         _lastRecordY = 0;

         editRecordButton.Enabled = false;
         addRecordButton.Enabled = false;
         copyUsernameButton.Enabled = false;
         peekUsernameButton.Enabled = false;
         copyPasswordButton.Enabled = false;
         peekPasswordButton.Enabled = false;

         closeVaultMenuStripItem.Enabled = false;
         changePasswordMenuStripItem.Enabled = false;

      }

      private void CloseVault()
      {
         _openedVault = null;
         _openedSet = null;

         ClearForm();
      }

      private void PasswordRecordControl_Click(object sender, EventArgs e)
      {
         foreach (PasswordRecordControl con in passwordPanel.Controls.Cast<PasswordRecordControl>())
         {
            con.BackColor = SystemColors.InactiveBorder;
            con.ForeColor = SystemColors.ControlText;
         }

         PasswordRecordControl senderCon = (PasswordRecordControl)sender;
         senderCon.BackColor = Color.MediumBlue;
         senderCon.ForeColor = Color.White;
         _selectedControl = senderCon;

         editRecordButton.Enabled = true;
         copyUsernameButton.Enabled = true;
         peekUsernameButton.Enabled = true;
         copyPasswordButton.Enabled = true;
         peekPasswordButton.Enabled = true;
      }

      private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
      {
         Clipboard.Clear();
      }

      #region Main Buttons
      private void editRecordButton_Click(object sender, EventArgs e)
      {
         RecordForm dataForm = RecordForm.EditPasswordForm(_openedVault, _selectedControl.Record);
         if (dataForm.ShowDialog() == System.Windows.Forms.DialogResult.OK)
         {
            if (dataForm.Record.Hidden)
            {
               RedrawRecords();
            }
            else
            {
               _selectedControl.UpdateRecord(dataForm.Record);
            }
         }
      }

      private void addRecordButton_Click(object sender, EventArgs e)
      {
         RecordForm dataForm = RecordForm.NewPasswordForm(_openedVault, _openedSet);
         if (dataForm.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            AddRecord(dataForm.Record);
      }

      #region Username Button Events
      private void copyUsernameButton_Click(object sender, EventArgs e)
      {
         if (string.IsNullOrEmpty(_selectedControl.GetUsername()))
         {
            Clipboard.Clear();
            return;
         }

         Clipboard.SetText(_selectedControl.GetUsername());
      }

      private void peekUsernameButton_MouseDown(object sender, MouseEventArgs e)
      {
         _showUsernameTimer = new Timer();
         _showUsernameTimer.Interval = 500;
         _showUsernameTimer.Tick += ShowUsernameEventFire;
         _showUsernameTimer.Start();
      }

      private void peekUsernameButton_MouseUp(object sender, MouseEventArgs e)
      {
         _showUsernameTimer.Stop();
         _selectedControl.HideUsername();
      }

      private void peekUsernameButton_MouseCaptureChanged(object sender, EventArgs e)
      {
         _showUsernameTimer.Stop();
         _selectedControl.HideUsername();
      }

      private void ShowUsernameEventFire(Object source, EventArgs e)
      {
         Timer timer = (Timer)source;
         timer.Stop();

         _selectedControl.ShowUsername();
      }
      #endregion

      #region Password Button Events
      private void copyPasswordButton_Click(object sender, EventArgs e)
      {
         if (string.IsNullOrEmpty(_selectedControl.GetPassword()))
         {
            Clipboard.Clear();
            return;
         }

         Clipboard.SetText(_selectedControl.GetPassword());
      }

      private void peekPasswordButton_MouseDown(object sender, MouseEventArgs e)
      {
         _showPasswordTimer = new Timer();
         _showPasswordTimer.Interval = 500;
         _showPasswordTimer.Tick += ShowPasswordEventFire;
         _showPasswordTimer.Start();
      }

      private void peekPasswordButton_MouseUp(object sender, MouseEventArgs e)
      {
         _showPasswordTimer.Stop();
         _selectedControl.HidePassword();
      }

      private void peekPasswordButton_MouseCaptureChanged(object sender, EventArgs e)
      {
         _showPasswordTimer.Stop();
         _selectedControl.HidePassword();
      }

      private void ShowPasswordEventFire(Object source, EventArgs e)
      {
         Timer timer = (Timer)source;
         timer.Stop();

         _selectedControl.ShowPassword();
      }
      #endregion

      private void exitButton_Click(object sender, EventArgs e)
      {
         this.Close();
      }
      #endregion

      #region Menu Strip
      #region File
      private void openVaultMenuStripItem_Click(object sender, EventArgs e)
      {
         OpenVaultForm form = new OpenVaultForm();
         if (form.ShowDialog() == DialogResult.OK)
            OpenVault(form.Vault, form.Set);
      }

      private void newVaultMenuStripItem_Click(object sender, EventArgs e)
      {
         NewVaultForm form = new NewVaultForm();
         if (form.ShowDialog() == DialogResult.OK)
            OpenVault(form.Vault, form.Set);
      }

      private void closeVaultMenuStripItem_Click(object sender, EventArgs e)
      {
         CloseVault();
      }

      private void exitMenuStripItem_Click(object sender, EventArgs e)
      {
         CloseVault();
         this.Close();
      }
      #endregion

      #region Edit
      private void changePasswordMenuStripItem_Click(object sender, EventArgs e)
      {
         new ChangePasswordForm(_openedVault, _openedSet).ShowDialog();
      }
      #endregion
      #endregion
   }
}
