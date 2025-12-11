using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Assignment_10._3
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            
            Database.SetInitializer(new CreateDatabaseIfNotExists<CarContext>());

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());   
        }
    }
}
