namespace Vault
{
   partial class NewVaultForm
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
         this.password2TextBox = new System.Windows.Forms.TextBox();
         this.password1TextBox = new System.Windows.Forms.TextBox();
         this.password2Label = new System.Windows.Forms.Label();
         this.password1Label = new System.Windows.Forms.Label();
         this.cancelButton = new System.Windows.Forms.Button();
         this.createButton = new System.Windows.Forms.Button();
         this.nameTextBox = new System.Windows.Forms.TextBox();
         this.nameLabel = new System.Windows.Forms.Label();
         this.SuspendLayout();
         // 
         // password2TextBox
         // 
         this.password2TextBox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
         this.password2TextBox.Location = new System.Drawing.Point(114, 71);
         this.password2TextBox.Name = "password2TextBox";
         this.password2TextBox.Size = new System.Drawing.Size(381, 23);
         this.password2TextBox.TabIndex = 20;
         this.password2TextBox.UseSystemPasswordChar = true;
         // 
         // password1TextBox
         // 
         this.password1TextBox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
         this.password1TextBox.Location = new System.Drawing.Point(114, 42);
         this.password1TextBox.Name = "password1TextBox";
         this.password1TextBox.Size = new System.Drawing.Size(381, 23);
         this.password1TextBox.TabIndex = 10;
         this.password1TextBox.UseSystemPasswordChar = true;
         // 
         // password2Label
         // 
         this.password2Label.AutoSize = true;
         this.password2Label.Location = new System.Drawing.Point(17, 75);
         this.password2Label.Name = "password2Label";
         this.password2Label.Size = new System.Drawing.Size(91, 13);
         this.password2Label.TabIndex = 32;
         this.password2Label.Text = "Confirm Password";
         // 
         // password1Label
         // 
         this.password1Label.AutoSize = true;
         this.password1Label.Location = new System.Drawing.Point(55, 46);
         this.password1Label.Name = "password1Label";
         this.password1Label.Size = new System.Drawing.Size(53, 13);
         this.password1Label.TabIndex = 31;
         this.password1Label.Text = "Password";
         // 
         // cancelButton
         // 
         this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
         this.cancelButton.Location = new System.Drawing.Point(218, 105);
         this.cancelButton.Name = "cancelButton";
         this.cancelButton.Size = new System.Drawing.Size(75, 23);
         this.cancelButton.TabIndex = 40;
         this.cancelButton.Text = "Cancel";
         this.cancelButton.UseVisualStyleBackColor = true;
         this.cancelButton.Click += new System.EventHandler(this.cancelButton_Click);
         // 
         // createButton
         // 
         this.createButton.Location = new System.Drawing.Point(420, 105);
         this.createButton.Name = "createButton";
         this.createButton.Size = new System.Drawing.Size(75, 23);
         this.createButton.TabIndex = 30;
         this.createButton.Text = "Create";
         this.createButton.UseVisualStyleBackColor = true;
         this.createButton.Click += new System.EventHandler(this.createButton_Click);
         // 
         // nameTextBox
         // 
         this.nameTextBox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
         this.nameTextBox.Location = new System.Drawing.Point(114, 13);
         this.nameTextBox.Name = "nameTextBox";
         this.nameTextBox.Size = new System.Drawing.Size(196, 23);
         this.nameTextBox.TabIndex = 0;
         // 
         // nameLabel
         // 
         this.nameLabel.AutoSize = true;
         this.nameLabel.Location = new System.Drawing.Point(73, 17);
         this.nameLabel.Name = "nameLabel";
         this.nameLabel.Size = new System.Drawing.Size(35, 13);
         this.nameLabel.TabIndex = 37;
         this.nameLabel.Text = "Name";
         // 
         // NewVaultForm
         // 
         this.AcceptButton = this.createButton;
         this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
         this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
         this.CancelButton = this.cancelButton;
         this.ClientSize = new System.Drawing.Size(511, 138);
         this.Controls.Add(this.nameTextBox);
         this.Controls.Add(this.nameLabel);
         this.Controls.Add(this.createButton);
         this.Controls.Add(this.cancelButton);
         this.Controls.Add(this.password2TextBox);
         this.Controls.Add(this.password1TextBox);
         this.Controls.Add(this.password2Label);
         this.Controls.Add(this.password1Label);
         this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
         this.MaximizeBox = false;
         this.Name = "NewVaultForm";
         this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
         this.Text = "Create Vault";
         this.ResumeLayout(false);
         this.PerformLayout();

      }

      #endregion

      private System.Windows.Forms.TextBox password2TextBox;
      private System.Windows.Forms.TextBox password1TextBox;
      private System.Windows.Forms.Label password2Label;
      private System.Windows.Forms.Label password1Label;
      private System.Windows.Forms.Button cancelButton;
      private System.Windows.Forms.Button createButton;
      private System.Windows.Forms.TextBox nameTextBox;
      private System.Windows.Forms.Label nameLabel;
   }
}