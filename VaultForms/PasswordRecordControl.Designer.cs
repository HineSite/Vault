namespace Vault
{
   partial class PasswordRecordControl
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

      #region Component Designer generated code

      /// <summary> 
      /// Required method for Designer support - do not modify 
      /// the contents of this method with the code editor.
      /// </summary>
      private void InitializeComponent()
      {
         this.passwordLabel = new System.Windows.Forms.Label();
         this.usernameLabel = new System.Windows.Forms.Label();
         this.descriptionLabel = new System.Windows.Forms.Label();
         this.SuspendLayout();
         // 
         // passwordLabel
         // 
         this.passwordLabel.AutoSize = true;
         this.passwordLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
         this.passwordLabel.Location = new System.Drawing.Point(464, 2);
         this.passwordLabel.Name = "passwordLabel";
         this.passwordLabel.Size = new System.Drawing.Size(57, 15);
         this.passwordLabel.TabIndex = 5;
         this.passwordLabel.Text = "Password";
         // 
         // usernameLabel
         // 
         this.usernameLabel.AutoSize = true;
         this.usernameLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
         this.usernameLabel.Location = new System.Drawing.Point(242, 2);
         this.usernameLabel.Name = "usernameLabel";
         this.usernameLabel.Size = new System.Drawing.Size(60, 15);
         this.usernameLabel.TabIndex = 4;
         this.usernameLabel.Text = "Username";
         // 
         // descriptionLabel
         // 
         this.descriptionLabel.AutoSize = true;
         this.descriptionLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
         this.descriptionLabel.Location = new System.Drawing.Point(3, 2);
         this.descriptionLabel.Name = "descriptionLabel";
         this.descriptionLabel.Size = new System.Drawing.Size(67, 15);
         this.descriptionLabel.TabIndex = 3;
         this.descriptionLabel.Text = "Description";
         // 
         // PasswordRecordControl
         // 
         this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
         this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
         this.BackColor = System.Drawing.SystemColors.InactiveBorder;
         this.Controls.Add(this.passwordLabel);
         this.Controls.Add(this.usernameLabel);
         this.Controls.Add(this.descriptionLabel);
         this.Name = "PasswordRecordControl";
         this.Size = new System.Drawing.Size(764, 19);
         this.Load += new System.EventHandler(this.PasswordRecordControl_Load);
         this.ResumeLayout(false);
         this.PerformLayout();

      }

      #endregion

      private System.Windows.Forms.Label passwordLabel;
      private System.Windows.Forms.Label usernameLabel;
      private System.Windows.Forms.Label descriptionLabel;
   }
}
