using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using HoughTransform.Views;
using HoughTransform.Models;
using HoughTransform.Controllers;

namespace HoughTransform
{
    internal static class Program
    {
        /// <summary>
        /// Główny punkt wejścia dla aplikacji.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            var mainForm = new MainForm();
            var controller = new MainController(mainForm);
            Application.Run(mainForm);
        }
    }
}
