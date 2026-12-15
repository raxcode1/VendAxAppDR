using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PS07C3
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ConfigurarCultura();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmLogin());
        }

        /// <summary>
        /// Fija el formato dominicano (1,234.56 y dd/MM/yyyy) sin depender de Windows:
        /// con una cultura que use coma decimal, "20.00" se leeria como 2000.
        /// </summary>
        internal static void ConfigurarCultura()
        {
            var cultura = (CultureInfo)CultureInfo.GetCultureInfo("es-DO").Clone();
            cultura.NumberFormat.NumberDecimalSeparator = ".";
            cultura.NumberFormat.NumberGroupSeparator = ",";
            cultura.NumberFormat.CurrencyDecimalSeparator = ".";
            cultura.NumberFormat.CurrencyGroupSeparator = ",";
            cultura.NumberFormat.CurrencySymbol = "RD$";
            CultureInfo.DefaultThreadCurrentCulture = cultura;
            System.Threading.Thread.CurrentThread.CurrentCulture = cultura;
        }
    }
}
