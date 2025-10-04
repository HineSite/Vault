namespace Vault
{
   partial class WaitForm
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
         this.largeLabel = new System.Windows.Forms.Label();
         this.waitLabel = new System.Windows.Forms.Label();
         this.SuspendLayout();
         // 
         // largeLabel
         // 
         this.largeLabel.AutoSize = true;
         this.largeLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
         this.largeLabel.Location = new System.Drawing.Point(91, 25);
         this.largeLabel.Name = "largeLabel";
         this.largeLabel.Size = new System.Drawing.Size(70, 21);
         this.largeLabel.TabIndex = 1;
         this.largeLabel.Text = "Saving...";
         // 
         // waitLabel
         // 
         this.waitLabel.AutoSize = true;
         this.waitLabel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
         this.waitLabel.Location = new System.Drawing.Point(105, 46);
         this.waitLabel.Name = "waitLabel";
         this.waitLabel.Size = new System.Drawing.Size(72, 17);
         this.waitLabel.TabIndex = 3;
         this.waitLabel.Text = "Please wait";
         // 
         // SavingForm
         // 
         this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
         this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
         this.ClientSize = new System.Drawing.Size(282, 88);
         this.Controls.Add(this.waitLabel);
         this.Controls.Add(this.largeLabel);
         this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
         this.MaximizeBox = false;
         this.MinimizeBox = false;
         this.Name = "SavingForm";
         this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
         this.Text = "Saving";
         this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SavingForm_FormClosing);
         this.Load += new System.EventHandler(this.SavingForm_Load);
         this.Shown += new System.EventHandler(this.SavingForm_Shown);
         this.ResumeLayout(false);
         this.PerformLayout();

      }

      #endregion

      private System.Windows.Forms.Label largeLabel;
      private System.Windows.Forms.Label waitLabel;
   }
}