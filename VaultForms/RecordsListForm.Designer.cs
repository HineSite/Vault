namespace Vault
{
   partial class RecordsListForm
   {
      /// <summary>
      /// Required designer variable.
      /// </summary>
      private System.ComponentModel.IContainer components = null;

      /// <summary>
      /// Clean up any resources being used.
      /// </summary>
      /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
      protected override void Dispose(bool disposing)
      {
         if (disposing && (components != null))
         {
            components.Dispose();
         }
         base.Dispose(disposing);
      }

      #region Windows Form Designer generated code

      /// <summary>
      /// Required method for Designer support - do not modify
      /// the contents of this method with the code editor.
      /// </summary>
      private void InitializeComponent()
      {
         this.panel1 = new System.Windows.Forms.Panel();
         this.passwordPanel = new System.Windows.Forms.Panel();
         this.panel2 = new System.Windows.Forms.Panel();
         this.passwordLabel = new System.Windows.Forms.Label();
         this.usernameLabel = new System.Windows.Forms.Label();
         this.descriptionLabel = new System.Windows.Forms.Label();
         this.peekPasswordButton = new System.Windows.Forms.Button();
         this.peekUsernameButton = new System.Windows.Forms.Button();
         this.editRecordButton = new System.Windows.Forms.Button();
         this.copyUsernameButton = new System.Windows.Forms.Button();
         this.copyPasswordButton = new System.Windows.Forms.Button();
         this.exitButton = new System.Windows.Forms.Button();
         this.menuStrip = new System.Windows.Forms.MenuStrip();
         this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
         this.openVaultMenuStripItem = new System.Windows.Forms.ToolStripMenuItem();
         this.closeVaultMenuStripItem = new System.Windows.Forms.ToolStripMenuItem();
         this.newVaultMenuStripItem = new System.Windows.Forms.ToolStripMenuItem();
         this.exitMenuStripItem = new System.Windows.Forms.ToolStripMenuItem();
         this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
         this.changePasswordMenuStripItem = new System.Windows.Forms.ToolStripMenuItem();
         this.addRecordButton = new System.Windows.Forms.Button();
         this.panel1.SuspendLayout();
         this.panel2.SuspendLayout();
         this.menuStrip.SuspendLayout();
         this.SuspendLayout();
         // 
         // panel1
         // 
         this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
         this.panel1.Controls.Add(this.passwordPanel);
         this.panel1.Controls.Add(this.panel2);
         this.panel1.Location = new System.Drawing.Point(12, 28);
         this.panel1.Name = "panel1";
         this.panel1.Size = new System.Drawing.Size(802, 341);
         this.panel1.TabIndex = 0;
         // 
         // passwordPanel
         // 
         this.passwordPanel.AutoScroll = true;
         this.passwordPanel.BackColor = System.Drawing.SystemColors.Window;
         this.passwordPanel.Location = new System.Drawing.Point(3, 23);
         this.passwordPanel.Name = "passwordPanel";
         this.passwordPanel.Size = new System.Drawing.Size(794, 314);
         this.passwordPanel.TabIndex = 1;
         // 
         // panel2
         // 
         this.panel2.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
         this.panel2.Controls.Add(this.passwordLabel);
         this.panel2.Controls.Add(this.usernameLabel);
         this.panel2.Controls.Add(this.descriptionLabel);
         this.panel2.Location = new System.Drawing.Point(3, 3);
         this.panel2.Name = "panel2";
         this.panel2.Size = new System.Drawing.Size(794, 20);
         this.panel2.TabIndex = 1;
         // 
         // passwordLabel
         // 
         this.passwordLabel.AutoSize = true;
         this.passwordLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
         this.passwordLabel.Location = new System.Drawing.Point(464, 0);
         this.passwordLabel.Name = "passwordLabel";
         this.passwordLabel.Size = new System.Drawing.Size(66, 17);
         this.passwordLabel.TabIndex = 2;
         this.passwordLabel.Text = "Password";
         // 
         // usernameLabel
         // 
         this.usernameLabel.AutoSize = true;
         this.usernameLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
         this.usernameLabel.Location = new System.Drawing.Point(242, 0);
         this.usernameLabel.Name = "usernameLabel";
         this.usernameLabel.Size = new System.Drawing.Size(69, 17);
         this.usernameLabel.TabIndex = 1;
         this.usernameLabel.Text = "Username";
         // 
         // descriptionLabel
         // 
         this.descriptionLabel.AutoSize = true;
         this.descriptionLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
         this.descriptionLabel.Location = new System.Drawing.Point(3, 0);
         this.descriptionLabel.Name = "descriptionLabel";
         this.descriptionLabel.Size = new System.Drawing.Size(76, 17);
         this.descriptionLabel.TabIndex = 0;
         this.descriptionLabel.Text = "Description";
         // 
         // peekPasswordButton
         // 
         this.peekPasswordButton.Enabled = false;
         this.peekPasswordButton.Location = new System.Drawing.Point(597, 376);
         this.peekPasswordButton.Name = "peekPasswordButton";
         this.peekPasswordButton.Size = new System.Drawing.Size(95, 22);
         this.peekPasswordButton.TabIndex = 1;
         this.peekPasswordButton.TabStop = false;
         this.peekPasswordButton.Text = "Peek Password";
         this.peekPasswordButton.UseVisualStyleBackColor = true;
         this.peekPasswordButton.MouseCaptureChanged += new System.EventHandler(this.peekPasswordButton_MouseCaptureChanged);
         this.peekPasswordButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.peekPasswordButton_MouseDown);
         this.peekPasswordButton.MouseUp += new System.Windows.Forms.MouseEventHandler(this.peekPasswordButton_MouseUp);
         // 
         // peekUsernameButton
         // 
         this.peekUsernameButton.Enabled = false;
         this.peekUsernameButton.Location = new System.Drawing.Point(358, 376);
         this.peekUsernameButton.Name = "peekUsernameButton";
         this.peekUsernameButton.Size = new System.Drawing.Size(95, 22);
         this.peekUsernameButton.TabIndex = 2;
         this.peekUsernameButton.TabStop = false;
         this.peekUsernameButton.Text = "Peek Username";
         this.peekUsernameButton.UseVisualStyleBackColor = true;
         this.peekUsernameButton.MouseCaptureChanged += new System.EventHandler(this.peekUsernameButton_MouseCaptureChanged);
         this.peekUsernameButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.peekUsernameButton_MouseDown);
         this.peekUsernameButton.MouseUp += new System.Windows.Forms.MouseEventHandler(this.peekUsernameButton_MouseUp);
         // 
         // editRecordButton
         // 
         this.editRecordButton.Enabled = false;
         this.editRecordButton.Location = new System.Drawing.Point(16, 376);
         this.editRecordButton.Name = "editRecordButton";
         this.editRecordButton.Size = new System.Drawing.Size(95, 22);
         this.editRecordButton.TabIndex = 3;
         this.editRecordButton.Text = "Edit Record";
         this.editRecordButton.UseVisualStyleBackColor = true;
         this.editRecordButton.Click += new System.EventHandler(this.editRecordButton_Click);
         // 
         // copyUsernameButton
         // 
         this.copyUsernameButton.Enabled = false;
         this.copyUsernameButton.Location = new System.Drawing.Point(257, 376);
         this.copyUsernameButton.Name = "copyUsernameButton";
         this.copyUsernameButton.Size = new System.Drawing.Size(95, 22);
         this.copyUsernameButton.TabIndex = 4;
         this.copyUsernameButton.Text = "Copy Username";
         this.copyUsernameButton.UseVisualStyleBackColor = true;
         this.copyUsernameButton.Click += new System.EventHandler(this.copyUsernameButton_Click);
         // 
         // copyPasswordButton
         // 
         this.copyPasswordButton.Enabled = false;
         this.copyPasswordButton.Location = new System.Drawing.Point(496, 376);
         this.copyPasswordButton.Name = "copyPasswordButton";
         this.copyPasswordButton.Size = new System.Drawing.Size(95, 22);
         this.copyPasswordButton.TabIndex = 5;
         this.copyPasswordButton.Text = "Copy Password";
         this.copyPasswordButton.UseVisualStyleBackColor = true;
         this.copyPasswordButton.Click += new System.EventHandler(this.copyPasswordButton_Click);
         // 
         // exitButton
         // 
         this.exitButton.Location = new System.Drawing.Point(735, 376);
         this.exitButton.Name = "exitButton";
         this.exitButton.Size = new System.Drawing.Size(75, 22);
         this.exitButton.TabIndex = 6;
         this.exitButton.Text = "Close";
         this.exitButton.UseVisualStyleBackColor = true;
         this.exitButton.Click += new System.EventHandler(this.exitButton_Click);
         // 
         // menuStrip
         // 
         this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.editToolStripMenuItem});
         this.menuStrip.Location = new System.Drawing.Point(0, 0);
         this.menuStrip.Name = "menuStrip";
         this.menuStrip.Size = new System.Drawing.Size(826, 24);
         this.menuStrip.TabIndex = 7;
         // 
         // fileToolStripMenuItem
         // 
         this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openVaultMenuStripItem,
            this.closeVaultMenuStripItem,
            this.newVaultMenuStripItem,
            this.exitMenuStripItem});
         this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
         this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
         this.fileToolStripMenuItem.Text = "File";
         // 
         // openVaultMenuStripItem
         // 
         this.openVaultMenuStripItem.Name = "openVaultMenuStripItem";
         this.openVaultMenuStripItem.Size = new System.Drawing.Size(133, 22);
         this.openVaultMenuStripItem.Text = "Open Vault";
         this.openVaultMenuStripItem.Click += new System.EventHandler(this.openVaultMenuStripItem_Click);
         // 
         // closeVaultMenuStripItem
         // 
         this.closeVaultMenuStripItem.Enabled = false;
         this.closeVaultMenuStripItem.Name = "closeVaultMenuStripItem";
         this.closeVaultMenuStripItem.Size = new System.Drawing.Size(133, 22);
         this.closeVaultMenuStripItem.Text = "Close Vault";
         this.closeVaultMenuStripItem.Click += new System.EventHandler(this.closeVaultMenuStripItem_Click);
         // 
         // newVaultMenuStripItem
         // 
         this.newVaultMenuStripItem.Name = "newVaultMenuStripItem";
         this.newVaultMenuStripItem.Size = new System.Drawing.Size(133, 22);
         this.newVaultMenuStripItem.Text = "New Vault";
         this.newVaultMenuStripItem.Click += new System.EventHandler(this.newVaultMenuStripItem_Click);
         // 
         // exitMenuStripItem
         // 
         this.exitMenuStripItem.Name = "exitMenuStripItem";
         this.exitMenuStripItem.Size = new System.Drawing.Size(133, 22);
         this.exitMenuStripItem.Text = "Exit";
         this.exitMenuStripItem.Click += new System.EventHandler(this.exitMenuStripItem_Click);
         // 
         // editToolStripMenuItem
         // 
         this.editToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.changePasswordMenuStripItem});
         this.editToolStripMenuItem.Name = "editToolStripMenuItem";
         this.editToolStripMenuItem.Size = new System.Drawing.Size(39, 20);
         this.editToolStripMenuItem.Text = "Edit";
         // 
         // changePasswordMenuStripItem
         // 
         this.changePasswordMenuStripItem.Enabled = false;
         this.changePasswordMenuStripItem.Name = "changePasswordMenuStripItem";
         this.changePasswordMenuStripItem.Size = new System.Drawing.Size(168, 22);
         this.changePasswordMenuStripItem.Text = "Change Password";
         this.changePasswordMenuStripItem.Click += new System.EventHandler(this.changePasswordMenuStripItem_Click);
         // 
         // addRecordButton
         // 
         this.addRecordButton.Enabled = false;
         this.addRecordButton.Location = new System.Drawing.Point(117, 376);
         this.addRecordButton.Name = "addRecordButton";
         this.addRecordButton.Size = new System.Drawing.Size(95, 22);
         this.addRecordButton.TabIndex = 8;
         this.addRecordButton.Text = "Add Record";
         this.addRecordButton.UseVisualStyleBackColor = true;
         this.addRecordButton.Click += new System.EventHandler(this.addRecordButton_Click);
         // 
         // RecordsListForm
         // 
         this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
         this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
         this.ClientSize = new System.Drawing.Size(826, 408);
         this.Controls.Add(this.addRecordButton);
         this.Controls.Add(this.exitButton);
         this.Controls.Add(this.copyPasswordButton);
         this.Controls.Add(this.copyUsernameButton);
         this.Controls.Add(this.editRecordButton);
         this.Controls.Add(this.peekUsernameButton);
         this.Controls.Add(this.peekPasswordButton);
         this.Controls.Add(this.panel1);
         this.Controls.Add(this.menuStrip);
         this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
         this.MainMenuStrip = this.menuStrip;
         this.MaximizeBox = false;
         this.Name = "RecordsListForm";
         this.Text = "Password Vault";
         this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
         this.panel1.ResumeLayout(false);
         this.panel2.ResumeLayout(false);
         this.panel2.PerformLayout();
         this.menuStrip.ResumeLayout(false);
         this.menuStrip.PerformLayout();
         this.ResumeLayout(false);
         this.PerformLayout();

      }

      #endregion

      private System.Windows.Forms.Panel panel1;
      private System.Windows.Forms.Panel passwordPanel;
      private System.Windows.Forms.Panel panel2;
      private System.Windows.Forms.Label passwordLabel;
      private System.Windows.Forms.Label usernameLabel;
      private System.Windows.Forms.Label descriptionLabel;
      private System.Windows.Forms.Button peekPasswordButton;
      private System.Windows.Forms.Button peekUsernameButton;
      private System.Windows.Forms.Button editRecordButton;
      private System.Windows.Forms.Button copyUsernameButton;
      private System.Windows.Forms.Button copyPasswordButton;
      private System.Windows.Forms.Button exitButton;
      private System.Windows.Forms.MenuStrip menuStrip;
      private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
      private System.Windows.Forms.ToolStripMenuItem openVaultMenuStripItem;
      private System.Windows.Forms.ToolStripMenuItem closeVaultMenuStripItem;
      private System.Windows.Forms.ToolStripMenuItem newVaultMenuStripItem;
      private System.Windows.Forms.ToolStripMenuItem exitMenuStripItem;
      private System.Windows.Forms.Button addRecordButton;
      private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
      private System.Windows.Forms.ToolStripMenuItem changePasswordMenuStripItem;
   }
}