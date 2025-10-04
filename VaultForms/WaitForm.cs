using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Vault
{
   public partial class WaitForm : Form
   {
      public VaultXml.Set Set = null;

      private VaultXml.Vault _vault = null;
      private int _index = 0;
      private Crypter _crypter = null;
      private bool _allowClose = false;
      private Random _random = new Random();
      private List<Label> _labels = new List<Label>();

      public WaitForm(VaultXml.Vault vault)
      {
         _vault = vault;

         InitializeComponent();
      }

      public WaitForm(VaultXml.Vault vault, int index, Crypter crypter)
      {
         _vault = vault;
         _index = index;
         _crypter = crypter;

         InitializeComponent();
      }

      private void SavingForm_Load(object sender, EventArgs e)
      {
         Graphics graphics = this.CreateGraphics();
         Font font = new System.Drawing.Font("Segoe UI", 6);
         SizeF fontSizeF = graphics.MeasureString("W", font);
         Size fontSize = new Size((int)fontSizeF.Width, (int)fontSizeF.Height);
         int width = (this.Width - fontSize.Width);
         int height = (this.Height - fontSize.Height);

         for (int x = 0; x < width; x += fontSize.Width)
         {
            for (int y = 0; y < height; y += fontSize.Height)
            {
               Label label = new Label();
               label.Text = "";
               label.Location = new Point(x, y);
               label.Font = font;
               label.Size = fontSize;
               this.Controls.Add(label);

               _labels.Add(label);
            }
         }

         if (_crypter != null)
         {
            this.Text = "Loading";
            largeLabel.Text = "Loading...";
         }

         largeLabel.BringToFront();
         waitLabel.BringToFront();
      }

      private void SavingForm_Shown(object sender, EventArgs e)
      {
         if (_vault == null)
         {
            _allowClose = true;
            Close();
            return;
         }

#region Background awesome
         Timer timer = new Timer();
         timer.Interval = 20;

         timer.Tick += delegate
         {
            Label label = _labels[_random.Next(0, _labels.Count)];
            label.Text = ((char)_random.Next(33, 127)).ToString();
         };

         timer.Start();
#endregion

         BackgroundWorker backgroundWorker = new BackgroundWorker();
         backgroundWorker.DoWork += new DoWorkEventHandler(delegate (object o, DoWorkEventArgs args)
         {
            if (_crypter == null)
            {
               _vault.Save();
            }
            else
            {
               Set = _vault.LoadSetByIndex(_index, _crypter);
            }
         });

         backgroundWorker.RunWorkerCompleted += new RunWorkerCompletedEventHandler(delegate (object o, RunWorkerCompletedEventArgs args)
         {
            timer.Stop();
            _allowClose = true;
            Close();
         });

         backgroundWorker.RunWorkerAsync();
      }

      private void SavingForm_FormClosing(object sender, FormClosingEventArgs e)
      {
         if (!_allowClose)
            e.Cancel = true;
      }
   }
}
