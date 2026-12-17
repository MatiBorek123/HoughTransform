namespace HoughTransform.Views
{
    partial class MainForm
    {
        /// <summary>
        /// Wymagana zmienna projektanta.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Wyczyść wszystkie używane zasoby.
        /// </summary>
        /// <param name="disposing">prawda, jeżeli zarządzane zasoby powinny zostać zlikwidowane; Fałsz w przeciwnym wypadku.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Kod generowany przez Projektanta formularzy systemu Windows

        /// <summary>
        /// Metoda wymagana do obsługi projektanta — nie należy modyfikować
        /// jej zawartości w edytorze kodu.
        /// </summary>
        private void InitializeComponent()
        {
            this.loadImageButton = new System.Windows.Forms.Button();
            this.startButton = new System.Windows.Forms.Button();
            this.libraryPick = new System.Windows.Forms.CheckedListBox();
            this.librariesLabel = new System.Windows.Forms.Label();
            this.timeLabel = new System.Windows.Forms.Label();
            this.threadCount = new System.Windows.Forms.ComboBox();
            this.threadCountLabel = new System.Windows.Forms.Label();
            this.originalImage = new System.Windows.Forms.PictureBox();
            this.ResultImage = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.originalImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ResultImage)).BeginInit();
            this.SuspendLayout();
            // 
            // loadImageButton
            // 
            this.loadImageButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.loadImageButton.Location = new System.Drawing.Point(136, 79);
            this.loadImageButton.Name = "loadImageButton";
            this.loadImageButton.Size = new System.Drawing.Size(109, 23);
            this.loadImageButton.TabIndex = 0;
            this.loadImageButton.Text = "Load Image";
            this.loadImageButton.UseVisualStyleBackColor = true;
            this.loadImageButton.Click += new System.EventHandler(this.LoadImageButton_Click);
            // 
            // startButton
            // 
            this.startButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.startButton.Location = new System.Drawing.Point(601, 79);
            this.startButton.Name = "startButton";
            this.startButton.Size = new System.Drawing.Size(75, 23);
            this.startButton.TabIndex = 1;
            this.startButton.Text = "Start";
            this.startButton.UseVisualStyleBackColor = true;
            this.startButton.Click += new System.EventHandler(this.StartButton_Click);
            // 
            // libraryPick
            // 
            this.libraryPick.FormattingEnabled = true;
            this.libraryPick.Items.AddRange(new object[] {
            "C++",
            "ASM"});
            this.libraryPick.Location = new System.Drawing.Point(278, 79);
            this.libraryPick.Name = "libraryPick";
            this.libraryPick.Size = new System.Drawing.Size(120, 34);
            this.libraryPick.TabIndex = 2;
            // 
            // librariesLabel
            // 
            this.librariesLabel.AutoSize = true;
            this.librariesLabel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.librariesLabel.Location = new System.Drawing.Point(275, 60);
            this.librariesLabel.Name = "librariesLabel";
            this.librariesLabel.Size = new System.Drawing.Size(71, 13);
            this.librariesLabel.TabIndex = 3;
            this.librariesLabel.Text = "Select Library";
            // 
            // timeLabel
            // 
            this.timeLabel.AutoSize = true;
            this.timeLabel.Location = new System.Drawing.Point(144, 177);
            this.timeLabel.Name = "timeLabel";
            this.timeLabel.Size = new System.Drawing.Size(33, 13);
            this.timeLabel.TabIndex = 4;
            this.timeLabel.Text = "Time:";
            // 
            // threadCount
            // 
            this.threadCount.FormattingEnabled = true;
            this.threadCount.Items.AddRange(new object[] {
            "1",
            "2",
            "4",
            "8",
            "16",
            "32",
            "64"});
            this.threadCount.Location = new System.Drawing.Point(434, 79);
            this.threadCount.Name = "threadCount";
            this.threadCount.Size = new System.Drawing.Size(121, 21);
            this.threadCount.TabIndex = 5;
            // 
            // threadCountLabel
            // 
            this.threadCountLabel.AutoSize = true;
            this.threadCountLabel.Location = new System.Drawing.Point(434, 60);
            this.threadCountLabel.Name = "threadCountLabel";
            this.threadCountLabel.Size = new System.Drawing.Size(72, 13);
            this.threadCountLabel.TabIndex = 6;
            this.threadCountLabel.Text = "Thread Count";
            // 
            // originalImage
            // 
            this.originalImage.Location = new System.Drawing.Point(127, 239);
            this.originalImage.Name = "originalImage";
            this.originalImage.Size = new System.Drawing.Size(194, 157);
            this.originalImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.originalImage.TabIndex = 7;
            this.originalImage.TabStop = false;
            // 
            // ResultImage
            // 
            this.ResultImage.Location = new System.Drawing.Point(511, 239);
            this.ResultImage.Name = "ResultImage";
            this.ResultImage.Size = new System.Drawing.Size(194, 157);
            this.ResultImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.ResultImage.TabIndex = 8;
            this.ResultImage.TabStop = false;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ResultImage);
            this.Controls.Add(this.originalImage);
            this.Controls.Add(this.threadCountLabel);
            this.Controls.Add(this.threadCount);
            this.Controls.Add(this.timeLabel);
            this.Controls.Add(this.librariesLabel);
            this.Controls.Add(this.libraryPick);
            this.Controls.Add(this.startButton);
            this.Controls.Add(this.loadImageButton);
            this.Name = "MainForm";
            this.Text = "GUI";
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.originalImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ResultImage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button loadImageButton;
        private System.Windows.Forms.Button startButton;
        private System.Windows.Forms.CheckedListBox libraryPick;
        private System.Windows.Forms.Label librariesLabel;
        private System.Windows.Forms.Label timeLabel;
        private System.Windows.Forms.ComboBox threadCount;
        private System.Windows.Forms.Label threadCountLabel;
        private System.Windows.Forms.PictureBox originalImage;
        private System.Windows.Forms.PictureBox ResultImage;
    }
}
