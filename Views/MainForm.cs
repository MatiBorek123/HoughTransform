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
            public string FilePath;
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
        private void loadImageButton_Click(object sender, EventArgs e)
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
                try
                {
                    ImageLoadRequested?.Invoke(sender, new ImageLoadRequestedEventArgs { FilePath = openFileDialog.FileName });
                    using (var image = Image.FromFile(openFileDialog.FileName))
                    {
                        originalImage.Image = new Bitmap(image); // Display the loaded image in the PictureBox
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred while validating the image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
        }

        private void startButton_Click(object sender, EventArgs e)
        {

        }

        private void threadCountLabel_Click(object sender, EventArgs e)
        {

        }
    }
}

