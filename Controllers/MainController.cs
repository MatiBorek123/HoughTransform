using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using HoughTransform.Views;
using HoughTransform.Models;

namespace HoughTransform.Controllers
{
    internal class MainController
    {
        ImageLoader imageLoader = new ImageLoader();

        private readonly MainForm mainForm;

        public MainController(MainForm mainForm)
        {
            this.mainForm = mainForm;
            this.mainForm.ImageLoadRequested += MainForm_ImageLoadRequested;
            imageLoader = new ImageLoader();
        }

        private void MainForm_ImageLoadRequested(object sender, MainForm.ImageLoadRequestedEventArgs e)
        {
            imageLoader.Load(e.FilePath);
        }


    }
}
