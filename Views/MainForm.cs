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

        // Event to notify when the user requests to start processing the image
        public event EventHandler<StartProcessingRequestedEventArgs> StartProcessingRequested;

        // Custom EventArgs class to hold the file path of the loaded image
        public class ImageLoadRequestedEventArgs : EventArgs
        {
            public string FilePath { get; set; }
        }

        // Custom EventArgs class to hold the processing parameters
        public class StartProcessingRequestedEventArgs : EventArgs
        {
            public int LibraryT { get; set; } // 0 for C++, 1 for Assembly, 2 for Both
            public int ThreadCount { get; set; }
            public int SobelThreshold { get; set; }
            public int HoughThreshold { get; set; }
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
                ImageLoadRequested?.Invoke(sender, new ImageLoadRequestedEventArgs { FilePath = openFileDialog.FileName });
            }
        }

        // Method to display an image in the PictureBox
        public void DisplayOriginalImage(Bitmap image)
        {
            originalImage.Image = new Bitmap(image); // Display the provided image in the PictureBox
        }

        public void DisplayResultImage(Bitmap image)
        {
            ResultImage.Image = new Bitmap(image); // Display the provided image in the PictureBox
        }

        public void ErrorMessage(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Event handler for the "Start" button click
        private void StartButton_Click(object sender, EventArgs e)
        {
            int tCount = Int32.Parse(threadCount.SelectedItem.ToString()); // Get the selected thread count (1-based index)
            int sThreshold = 100; // Default Sobel threshold TODO: Add a way to set this value in the UI
            int hThreshold = 100; // Default Hough threshold TODO: Add a way to set this value in the UI
            int library = libraryPick.SelectedItems.Count;
            switch (library)
            {
                case 0:
                    ErrorMessage("Please select a library to use for processing.");
                    break;
                case 1:
                    if(libraryPick.SelectedIndex==0)
                    { library = 0; } // C++
                    else
                    { library = 1; } // Assembly
                    break;
                case 2:
                    library = 2; // Both
                    break;
            }

            // Raise the StartProcessingRequested event with the selected parameters
            StartProcessingRequested?.Invoke(sender, new StartProcessingRequestedEventArgs
            {
                LibraryT = library,
                ThreadCount = tCount,
                SobelThreshold = sThreshold,
                HoughThreshold = hThreshold
            });
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}

