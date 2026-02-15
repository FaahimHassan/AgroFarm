using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AgroFarm
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormLogin());
           // Application.Run(new FormProductInfo());
          // Application.Run(new FormSellProducts());
            //Application.Run(new FormSalesReport());
           // Application.Run(new FormManageUsers());
            //Application.Run(new FormCustomer());
            //Application.Run(new FormManager());
        }
    }
}
