using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoughTransform.Views
{
    public partial class MainForm : Form
    {
        // Event to notify when a proper image has been loaded
        public event EventHandler<ImageLoadRequestedEventArgs> ImageLoadRequested;

        // Custom EventArgs class to hold the file path of the loaded image
        public class ImageLoadRequestedEventArgs : EventArgs
        {
            public string filePath;
        }

        public MainForm()
        {
            InitializeComponent();
        }

        // Override the OnFormClosed method to dispose of the image when the form is closed
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            Image image = originalImage.Image;
            originalImage.Image = null; // Remove the image from the PictureBox to avoid disposing it twice
            image?.Dispose(); // Dispose of the image if it exists

            base.OnFormClosed(e);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        // Event handler for the "Load Image" button click
        private void LoadImageButton_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image files|*.jpg;*.jpeg;*.png;*.bmp|All files|*.*"; // Filter for image files
                openFileDialog.Title = "Select Image";
                openFileDialog.CheckFileExists = true; // Ensure the file exists
                openFileDialog.CheckPathExists = true; // Ensure the path exists
                openFileDialog.Multiselect = false; // Allow only one file to be selected
                openFileDialog.RestoreDirectory = true; // Restore the original directory after closing the dialog

                // If the user cancels the dialog, exit the method
                if (openFileDialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                // Validate the selected image
                ImageLoadRequested?.Invoke(sender, new ImageLoadRequestedEventArgs { filePath = openFileDialog.FileName });
            }
        }

        // Method to display an image in the PictureBox
        public void DisplayImage(Bitmap image)
        {
            originalImage.Image = new Bitmap(image); // Display the provided image in the PictureBox
        }

        public void ErrorMessage(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void StartButton_Click(object sender, EventArgs e)
        {

        }

        private void ThreadCountLabel_Click(object sender, EventArgs e)
        {

        }
    }
}

