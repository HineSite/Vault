namespace Vault
{
   partial class OpenVaultForm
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
         this.passwordTextBox = new System.Windows.Forms.TextBox();
         this.passwordLabel = new System.Windows.Forms.Label();
         this.cancelButton = new System.Windows.Forms.Button();
         this.openButton = new System.Windows.Forms.Button();
         this.fileTextBox = new System.Windows.Forms.TextBox();
         this.fileLabel = new System.Windows.Forms.Label();
         this.selectFileButton = new System.Windows.Forms.Button();
         this.SuspendLayout();
         // 
         // passwordTextBox
         // 
         this.passwordTextBox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
         this.passwordTextBox.Location = new System.Drawing.Point(71, 41);
         this.passwordTextBox.Name = "passwordTextBox";
         this.passwordTextBox.Size = new System.Drawing.Size(381, 23);
         this.passwordTextBox.TabIndex = 30;
         this.passwordTextBox.UseSystemPasswordChar = true;
         // 
         // passwordLabel
         // 
         this.passwordLabel.AutoSize = true;
         this.passwordLabel.Location = new System.Drawing.Point(12, 45);
         this.passwordLabel.Name = "passwordLabel";
         this.passwordLabel.Size = new System.Drawing.Size(53, 13);
         this.passwordLabel.TabIndex = 31;
         this.passwordLabel.Text = "Password";
         // 
         // cancelButton
         // 
         this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
         this.cancelButton.Location = new System.Drawing.Point(218, 75);
         this.cancelButton.Name = "cancelButton";
         this.cancelButton.Size = new System.Drawing.Size(75, 23);
         this.cancelButton.TabIndex = 50;
         this.cancelButton.Text = "Cancel";
         this.cancelButton.UseVisualStyleBackColor = true;
         this.cancelButton.Click += new System.EventHandler(this.cancelButton_Click);
         // 
         // openButton
         // 
         this.openButton.Location = new System.Drawing.Point(377, 75);
         this.openButton.Name = "openButton";
         this.openButton.Size = new System.Drawing.Size(75, 23);
         this.openButton.TabIndex = 40;
         this.openButton.Text = "Open";
         this.openButton.UseVisualStyleBackColor = true;
         this.openButton.Click += new System.EventHandler(this.openButton_Click);
         // 
         // fileTextBox
         // 
         this.fileTextBox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
         this.fileTextBox.Location = new System.Drawing.Point(71, 12);
         this.fileTextBox.Name = "fileTextBox";
         this.fileTextBox.Size = new System.Drawing.Size(298, 23);
         this.fileTextBox.TabIndex = 10;
         // 
         // fileLabel
         // 
         this.fileLabel.AutoSize = true;
         this.fileLabel.Location = new System.Drawing.Point(42, 16);
         this.fileLabel.Name = "fileLabel";
         this.fileLabel.Size = new System.Drawing.Size(23, 13);
         this.fileLabel.TabIndex = 37;
         this.fileLabel.Text = "File";
         // 
         // selectFileButton
         // 
         this.selectFileButton.Location = new System.Drawing.Point(375, 11);
         this.selectFileButton.Name = "selectFileButton";
         this.selectFileButton.Size = new System.Drawing.Size(75, 23);
         this.selectFileButton.TabIndex = 20;
         this.selectFileButton.Text = "Select File";
         this.selectFileButton.UseVisualStyleBackColor = true;
         this.selectFileButton.Click += new System.EventHandler(this.selectFileButton_Click);
         // 
         // OpenVaultForm
         // 
         this.AcceptButton = this.openButton;
         this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
         this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
         this.CancelButton = this.cancelButton;
         this.ClientSize = new System.Drawing.Size(462, 107);
         this.Controls.Add(this.selectFileButton);
         this.Controls.Add(this.fileTextBox);
         this.Controls.Add(this.fileLabel);
         this.Controls.Add(this.openButton);
         this.Controls.Add(this.cancelButton);
         this.Controls.Add(this.passwordTextBox);
         this.Controls.Add(this.passwordLabel);
         this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
         this.MaximizeBox = false;
         this.Name = "OpenVaultForm";
         this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
         this.Text = "Open Vault";
         this.ResumeLayout(false);
         this.PerformLayout();

      }

      #endregion

      private System.Windows.Forms.TextBox passwordTextBox;
      private System.Windows.Forms.Label passwordLabel;
      private System.Windows.Forms.Button cancelButton;
      private System.Windows.Forms.Button openButton;
      private System.Windows.Forms.TextBox fileTextBox;
      private System.Windows.Forms.Label fileLabel;
      private System.Windows.Forms.Button selectFileButton;
   }
}