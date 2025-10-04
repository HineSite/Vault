namespace Vault
{
   partial class RecordForm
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
         this.descriptionLabel = new System.Windows.Forms.Label();
         this.passwordLabel = new System.Windows.Forms.Label();
         this.descriptionTextBox = new MyTextBox();
         this.passwordTextBox = new MyTextBox();
         this.notesLabel = new System.Windows.Forms.Label();
         this.notesTextBox = new System.Windows.Forms.RichTextBox();
         this.cancelButton = new System.Windows.Forms.Button();
         this.saveButton = new System.Windows.Forms.Button();
         this.usernameTextBox = new MyTextBox();
         this.userNameLabel = new System.Windows.Forms.Label();
         this.emailTextBox = new MyTextBox();
         this.emailLabel = new System.Windows.Forms.Label();
         this.urlTextBox = new MyTextBox();
         this.urlLabel = new System.Windows.Forms.Label();
         this.hideButton = new System.Windows.Forms.Button();
         this.securityQuestionsDescLabel = new System.Windows.Forms.Label();
         this.securityQuestionsLinkLabel = new System.Windows.Forms.Label();
         this.copyPasswordButton = new System.Windows.Forms.Button();
         this.peekButton = new System.Windows.Forms.Button();
         this.SuspendLayout();
         // 
         // descriptionLabel
         // 
         this.descriptionLabel.AutoSize = true;
         this.descriptionLabel.Location = new System.Drawing.Point(43, 16);
         this.descriptionLabel.Name = "descriptionLabel";
         this.descriptionLabel.Size = new System.Drawing.Size(60, 13);
         this.descriptionLabel.TabIndex = 0;
         this.descriptionLabel.Text = "Description";
         // 
         // passwordLabel
         // 
         this.passwordLabel.AutoSize = true;
         this.passwordLabel.Location = new System.Drawing.Point(50, 132);
         this.passwordLabel.Name = "passwordLabel";
         this.passwordLabel.Size = new System.Drawing.Size(53, 13);
         this.passwordLabel.TabIndex = 1;
         this.passwordLabel.Text = "Password";
         // 
         // descriptionTextBox
         // 
         this.descriptionTextBox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
         this.descriptionTextBox.Location = new System.Drawing.Point(109, 12);
         this.descriptionTextBox.MaxLength = 50;
         this.descriptionTextBox.Name = "descriptionTextBox";
         this.descriptionTextBox.Size = new System.Drawing.Size(381, 23);
         this.descriptionTextBox.TabIndex = 10;
         // 
         // passwordTextBox
         // 
         this.passwordTextBox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
         this.passwordTextBox.Location = new System.Drawing.Point(109, 128);
         this.passwordTextBox.Name = "passwordTextBox";
         this.passwordTextBox.Size = new System.Drawing.Size(281, 23);
         this.passwordTextBox.TabIndex = 40;
         this.passwordTextBox.UseSystemPasswordChar = true;
         // 
         // notesLabel
         // 
         this.notesLabel.AutoSize = true;
         this.notesLabel.Location = new System.Drawing.Point(68, 161);
         this.notesLabel.Name = "notesLabel";
         this.notesLabel.Size = new System.Drawing.Size(35, 13);
         this.notesLabel.TabIndex = 36;
         this.notesLabel.Text = "Notes";
         // 
         // notesTextBox
         // 
         this.notesTextBox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
         this.notesTextBox.Location = new System.Drawing.Point(109, 157);
         this.notesTextBox.Name = "notesTextBox";
         this.notesTextBox.Size = new System.Drawing.Size(381, 68);
         this.notesTextBox.TabIndex = 50;
         this.notesTextBox.Text = "";
         // 
         // cancelButton
         // 
         this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
         this.cancelButton.Location = new System.Drawing.Point(215, 266);
         this.cancelButton.Name = "cancelButton";
         this.cancelButton.Size = new System.Drawing.Size(79, 23);
         this.cancelButton.TabIndex = 80;
         this.cancelButton.Text = "Cancel";
         this.cancelButton.UseVisualStyleBackColor = true;
         this.cancelButton.Click += new System.EventHandler(this.cancelButton_Click);
         // 
         // saveButton
         // 
         this.saveButton.Location = new System.Drawing.Point(418, 266);
         this.saveButton.Name = "saveButton";
         this.saveButton.Size = new System.Drawing.Size(79, 23);
         this.saveButton.TabIndex = 70;
         this.saveButton.Text = "Save && Close";
         this.saveButton.UseVisualStyleBackColor = true;
         this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
         // 
         // usernameTextBox
         // 
         this.usernameTextBox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
         this.usernameTextBox.Location = new System.Drawing.Point(109, 99);
         this.usernameTextBox.Name = "usernameTextBox";
         this.usernameTextBox.Size = new System.Drawing.Size(381, 23);
         this.usernameTextBox.TabIndex = 30;
         // 
         // userNameLabel
         // 
         this.userNameLabel.AutoSize = true;
         this.userNameLabel.Location = new System.Drawing.Point(48, 103);
         this.userNameLabel.Name = "userNameLabel";
         this.userNameLabel.Size = new System.Drawing.Size(55, 13);
         this.userNameLabel.TabIndex = 93;
         this.userNameLabel.Text = "Username";
         // 
         // emailTextBox
         // 
         this.emailTextBox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
         this.emailTextBox.Location = new System.Drawing.Point(109, 70);
         this.emailTextBox.Name = "emailTextBox";
         this.emailTextBox.Size = new System.Drawing.Size(381, 23);
         this.emailTextBox.TabIndex = 20;
         // 
         // emailLabel
         // 
         this.emailLabel.AutoSize = true;
         this.emailLabel.Location = new System.Drawing.Point(71, 74);
         this.emailLabel.Name = "emailLabel";
         this.emailLabel.Size = new System.Drawing.Size(32, 13);
         this.emailLabel.TabIndex = 95;
         this.emailLabel.Text = "Email";
         // 
         // urlTextBox
         // 
         this.urlTextBox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
         this.urlTextBox.Location = new System.Drawing.Point(109, 41);
         this.urlTextBox.Name = "urlTextBox";
         this.urlTextBox.Size = new System.Drawing.Size(381, 23);
         this.urlTextBox.TabIndex = 20;
         // 
         // urlLabel
         // 
         this.urlLabel.AutoSize = true;
         this.urlLabel.Location = new System.Drawing.Point(78, 45);
         this.urlLabel.Name = "urlLabel";
         this.urlLabel.Size = new System.Drawing.Size(25, 13);
         this.urlLabel.TabIndex = 97;
         this.urlLabel.Text = "Site";
         // 
         // hideButton
         // 
         this.hideButton.Enabled = false;
         this.hideButton.Location = new System.Drawing.Point(12, 266);
         this.hideButton.Name = "hideButton";
         this.hideButton.Size = new System.Drawing.Size(79, 23);
         this.hideButton.TabIndex = 99;
         this.hideButton.TabStop = false;
         this.hideButton.Text = "Hide";
         this.hideButton.UseVisualStyleBackColor = true;
         this.hideButton.Click += new System.EventHandler(this.hideButton_Click);
         // 
         // securityQuestionsDescLabel
         // 
         this.securityQuestionsDescLabel.AutoSize = true;
         this.securityQuestionsDescLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
         this.securityQuestionsDescLabel.Location = new System.Drawing.Point(8, 236);
         this.securityQuestionsDescLabel.Name = "securityQuestionsDescLabel";
         this.securityQuestionsDescLabel.Size = new System.Drawing.Size(224, 15);
         this.securityQuestionsDescLabel.TabIndex = 100;
         this.securityQuestionsDescLabel.Text = "You have no security questions defined";
         // 
         // securityQuestionsLinkLabel
         // 
         this.securityQuestionsLinkLabel.AutoSize = true;
         this.securityQuestionsLinkLabel.Cursor = System.Windows.Forms.Cursors.Hand;
         this.securityQuestionsLinkLabel.Font = new System.Drawing.Font("Segoe UI", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Italic | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
         this.securityQuestionsLinkLabel.ForeColor = System.Drawing.SystemColors.HotTrack;
         this.securityQuestionsLinkLabel.Location = new System.Drawing.Point(235, 237);
         this.securityQuestionsLinkLabel.Name = "securityQuestionsLinkLabel";
         this.securityQuestionsLinkLabel.Size = new System.Drawing.Size(183, 13);
         this.securityQuestionsLinkLabel.TabIndex = 60;
         this.securityQuestionsLinkLabel.Text = "Click here to set up security questions";
         this.securityQuestionsLinkLabel.Click += new System.EventHandler(this.securityQuestionsLinkLabel_Click);
         // 
         // copyPasswordButton
         // 
         this.copyPasswordButton.Location = new System.Drawing.Point(396, 127);
         this.copyPasswordButton.Name = "copyPasswordButton";
         this.copyPasswordButton.Size = new System.Drawing.Size(44, 23);
         this.copyPasswordButton.TabIndex = 101;
         this.copyPasswordButton.Text = "Copy";
         this.copyPasswordButton.UseVisualStyleBackColor = true;
         this.copyPasswordButton.Click += new System.EventHandler(this.copyPasswordButton_Click);
         // 
         // peekButton
         // 
         this.peekButton.Location = new System.Drawing.Point(446, 128);
         this.peekButton.Name = "peekButton";
         this.peekButton.Size = new System.Drawing.Size(44, 23);
         this.peekButton.TabIndex = 102;
         this.peekButton.Text = "Peek";
         this.peekButton.UseVisualStyleBackColor = true;
         this.peekButton.MouseCaptureChanged += new System.EventHandler(this.peekButton_MouseCaptureChanged);
         this.peekButton.MouseDown += new System.Windows.Forms.MouseEventHandler(this.peekButton_MouseDown);
         this.peekButton.MouseUp += new System.Windows.Forms.MouseEventHandler(this.peekButton_MouseUp);
         // 
         // RecordForm
         // 
         this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
         this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
         this.CancelButton = this.cancelButton;
         this.ClientSize = new System.Drawing.Size(509, 299);
         this.Controls.Add(this.peekButton);
         this.Controls.Add(this.copyPasswordButton);
         this.Controls.Add(this.securityQuestionsLinkLabel);
         this.Controls.Add(this.securityQuestionsDescLabel);
         this.Controls.Add(this.hideButton);
         this.Controls.Add(this.urlTextBox);
         this.Controls.Add(this.urlLabel);
         this.Controls.Add(this.emailTextBox);
         this.Controls.Add(this.emailLabel);
         this.Controls.Add(this.usernameTextBox);
         this.Controls.Add(this.userNameLabel);
         this.Controls.Add(this.saveButton);
         this.Controls.Add(this.cancelButton);
         this.Controls.Add(this.notesTextBox);
         this.Controls.Add(this.notesLabel);
         this.Controls.Add(this.passwordTextBox);
         this.Controls.Add(this.descriptionTextBox);
         this.Controls.Add(this.passwordLabel);
         this.Controls.Add(this.descriptionLabel);
         this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
         this.MaximizeBox = false;
         this.Name = "RecordForm";
         this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
         this.Text = "Record";
         this.Load += new System.EventHandler(this.PasswordDataForm_Load);
         this.ResumeLayout(false);
         this.PerformLayout();

      }

      #endregion

      private System.Windows.Forms.Label descriptionLabel;
      private System.Windows.Forms.Label passwordLabel;
      private MyTextBox descriptionTextBox;
      private MyTextBox passwordTextBox;
      private System.Windows.Forms.Label notesLabel;
      private System.Windows.Forms.RichTextBox notesTextBox;
      private System.Windows.Forms.Button cancelButton;
      private System.Windows.Forms.Button saveButton;
      private MyTextBox usernameTextBox;
      private System.Windows.Forms.Label userNameLabel;
      private MyTextBox emailTextBox;
      private System.Windows.Forms.Label emailLabel;
      private MyTextBox urlTextBox;
      private System.Windows.Forms.Label urlLabel;
      private System.Windows.Forms.Button hideButton;
      private System.Windows.Forms.Label securityQuestionsDescLabel;
      private System.Windows.Forms.Label securityQuestionsLinkLabel;
      private System.Windows.Forms.Button copyPasswordButton;
      private System.Windows.Forms.Button peekButton;
   }
}