using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace HoughTransform.Views
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }
        // Dispose the image when the form is closing
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (originalImage.Image != null)
            {
                originalImage.Image.Dispose();
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
        // Event handler for the "Load Image" button click
        private void loadImageButton_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Pliki graficzne|*.jpg;*.jpeg;*.png;*.bmp|Wszystkie pliki|*.*"; // Filter for image files
                openFileDialog.Title = "Wybierz obraz";
                openFileDialog.CheckFileExists = true; // Ensure the file exists
                openFileDialog.Multiselect = false; // Allow only one file to be selected
                if (openFileDialog.ShowDialog() != DialogResult.OK) // If the user cancels the dialog, exit the method
                {
                    return;
                }
                try
                {
                    // Load the selected image into a Bitmap and display it in the PictureBox
                    Bitmap newImage;

                    using (Image image = Image.FromFile(openFileDialog.FileName))
                    {
                        newImage = new Bitmap(image);
                    }

                    // Dispose of the old image if it exists to free up resources
                    Image oldImage = originalImage.Image;
                    originalImage.Image = newImage;
                    oldImage?.Dispose();
                }
                catch (Exception ex)
                {
                    // Show an error message if there is an issue loading the image
                    MessageBox.Show($"Wystąpił błąd podczas wczytywania obrazu: {ex.Message}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

