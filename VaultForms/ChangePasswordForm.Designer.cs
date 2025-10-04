namespace Vault
{
   partial class ChangePasswordForm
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
         this.oldPasswordTextBox = new System.Windows.Forms.TextBox();
         this.oldPasswordLabel = new System.Windows.Forms.Label();
         this.confirmPasswordTextBox = new System.Windows.Forms.TextBox();
         this.newPasswordTextBox = new System.Windows.Forms.TextBox();
         this.password2Label = new System.Windows.Forms.Label();
         this.password1Label = new System.Windows.Forms.Label();
         this.createButton = new System.Windows.Forms.Button();
         this.cancelButton = new System.Windows.Forms.Button();
         this.SuspendLayout();
         // 
         // oldPasswordTextBox
         // 
         this.oldPasswordTextBox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
         this.oldPasswordTextBox.Location = new System.Drawing.Point(114, 12);
         this.oldPasswordTextBox.Name = "oldPasswordTextBox";
         this.oldPasswordTextBox.Size = new System.Drawing.Size(381, 23);
         this.oldPasswordTextBox.TabIndex = 0;
         this.oldPasswordTextBox.UseSystemPasswordChar = true;
         // 
         // oldPasswordLabel
         // 
         this.oldPasswordLabel.AutoSize = true;
         this.oldPasswordLabel.Location = new System.Drawing.Point(36, 16);
         this.oldPasswordLabel.Name = "oldPasswordLabel";
         this.oldPasswordLabel.Size = new System.Drawing.Size(72, 13);
         this.oldPasswordLabel.TabIndex = 33;
         this.oldPasswordLabel.Text = "Old Password";
         // 
         // confirmPasswordTextBox
         // 
         this.confirmPasswordTextBox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
         this.confirmPasswordTextBox.Location = new System.Drawing.Point(114, 70);
         this.confirmPasswordTextBox.Name = "confirmPasswordTextBox";
         this.confirmPasswordTextBox.Size = new System.Drawing.Size(381, 23);
         this.confirmPasswordTextBox.TabIndex = 20;
         this.confirmPasswordTextBox.UseSystemPasswordChar = true;
         // 
         // newPasswordTextBox
         // 
         this.newPasswordTextBox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
         this.newPasswordTextBox.Location = new System.Drawing.Point(114, 41);
         this.newPasswordTextBox.Name = "newPasswordTextBox";
         this.newPasswordTextBox.Size = new System.Drawing.Size(381, 23);
         this.newPasswordTextBox.TabIndex = 10;
         this.newPasswordTextBox.UseSystemPasswordChar = true;
         // 
         // password2Label
         // 
         this.password2Label.AutoSize = true;
         this.password2Label.Location = new System.Drawing.Point(17, 74);
         this.password2Label.Name = "password2Label";
         this.password2Label.Size = new System.Drawing.Size(91, 13);
         this.password2Label.TabIndex = 37;
         this.password2Label.Text = "Confirm Password";
         // 
         // password1Label
         // 
         this.password1Label.AutoSize = true;
         this.password1Label.Location = new System.Drawing.Point(30, 45);
         this.password1Label.Name = "password1Label";
         this.password1Label.Size = new System.Drawing.Size(78, 13);
         this.password1Label.TabIndex = 36;
         this.password1Label.Text = "New Password";
         // 
         // createButton
         // 
         this.createButton.Location = new System.Drawing.Point(420, 99);
         this.createButton.Name = "createButton";
         this.createButton.Size = new System.Drawing.Size(75, 23);
         this.createButton.TabIndex = 40;
         this.createButton.Text = "Create";
         this.createButton.UseVisualStyleBackColor = true;
         this.createButton.Click += new System.EventHandler(this.createButton_Click);
         // 
         // cancelButton
         // 
         this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
         this.cancelButton.Location = new System.Drawing.Point(218, 99);
         this.cancelButton.Name = "cancelButton";
         this.cancelButton.Size = new System.Drawing.Size(75, 23);
         this.cancelButton.TabIndex = 30;
         this.cancelButton.Text = "Cancel";
         this.cancelButton.UseVisualStyleBackColor = true;
         this.cancelButton.Click += new System.EventHandler(this.cancelButton_Click);
         // 
         // ChangePasswordForm
         // 
         this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
         this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
         this.ClientSize = new System.Drawing.Size(505, 132);
         this.Controls.Add(this.createButton);
         this.Controls.Add(this.cancelButton);
         this.Controls.Add(this.confirmPasswordTextBox);
         this.Controls.Add(this.newPasswordTextBox);
         this.Controls.Add(this.password2Label);
         this.Controls.Add(this.password1Label);
         this.Controls.Add(this.oldPasswordTextBox);
         this.Controls.Add(this.oldPasswordLabel);
         this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
         this.MaximizeBox = false;
         this.Name = "ChangePasswordForm";
         this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
         this.Text = "Change Password";
         this.ResumeLayout(false);
         this.PerformLayout();

      }

      #endregion

      private System.Windows.Forms.TextBox oldPasswordTextBox;
      private System.Windows.Forms.Label oldPasswordLabel;
      private System.Windows.Forms.TextBox confirmPasswordTextBox;
      private System.Windows.Forms.TextBox newPasswordTextBox;
      private System.Windows.Forms.Label password2Label;
      private System.Windows.Forms.Label password1Label;
      private System.Windows.Forms.Button createButton;
      private System.Windows.Forms.Button cancelButton;
   }
}