using Security;
using System;
using System.Windows.Forms;

namespace Vault
{
   public class Program
   {
      [STAThread]
      static void Main()
      {
         new Program();

         Application.EnableVisualStyles();
         Application.SetCompatibleTextRenderingDefault(false);
         Application.Run(new RecordsListForm());
      }
   }
}
