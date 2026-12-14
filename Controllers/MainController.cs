using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using HoughTransform.Views;
using HoughTransform.Models;
using System.Net;

namespace HoughTransform.Controllers
{
    internal class MainController
    {
        private readonly ImageLoader imageLoader;
        private readonly MainForm mainForm;

        public MainController(MainForm Form)
        {
            imageLoader = new ImageLoader();
            mainForm = Form;
            mainForm.ImageLoadRequested += MainForm_ImageLoadRequested;
        }

        private void MainForm_ImageLoadRequested(object sender, MainForm.ImageLoadRequestedEventArgs e)
        {
            if(!imageLoader.TryLoad(e.filePath, out string errorMessage))
            {
                mainForm.ErrorMessage(errorMessage);
                return;
            }
            mainForm.DisplayImage(imageLoader.ImageLoaded);
        }
    }
}
