using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using HoughTransform.Views;
using HoughTransform.Models;
using HoughTransform.Services;
using System.Net;

namespace HoughTransform.Controllers
{
    internal class MainController
    {
        private readonly ImageModel imageModel;
        private readonly MainForm mainForm;

        public MainController(MainForm Form)
        {
            imageModel = new ImageModel();
            mainForm = Form;
            mainForm.ImageLoadRequested += MainForm_ImageLoadRequested;
            mainForm.StartProcessingRequested += MainForm_StartProcessingRequested;
        }

        private void MainForm_ImageLoadRequested(object sender, MainForm.ImageLoadRequestedEventArgs e)
        {
            if (!imageModel.TryLoad(e.FilePath, out string errorMessage))
            {
                mainForm.ErrorMessage(errorMessage);
                return;
            }
            Bitmap originalImage = imageModel.ImageLoaded;
            mainForm.DisplayOriginalImage(originalImage);
        }

        private void MainForm_StartProcessingRequested(object sender, MainForm.StartProcessingRequestedEventArgs e)
        {
            if (e.ThreadCount <= 0)
            {
                mainForm.ErrorMessage("Please select a valid thread count.");
                return;
            }

            if (imageModel.ImageLoaded == null)
            {
                mainForm.ErrorMessage("No image loaded. Please load an image before processing.");
                return;
            }

            new GrayScaleConverter(imageModel.ImageLoaded, e.ThreadCount, imageModel.PixelFormatSize);

            mainForm.DisplayResultImage(imageModel.ImageLoaded);

        }
    }
}
