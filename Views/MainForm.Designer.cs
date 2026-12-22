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
            this.label1 = new System.Windows.Forms.Label();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown2 = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.originalImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ResultImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown2)).BeginInit();
            this.SuspendLayout();
            // 
            // loadImageButton
            // 
            this.loadImageButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.loadImageButton.Location = new System.Drawing.Point(267, 167);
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
            this.startButton.Location = new System.Drawing.Point(455, 167);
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
            this.libraryPick.Location = new System.Drawing.Point(147, 81);
            this.libraryPick.Name = "libraryPick";
            this.libraryPick.Size = new System.Drawing.Size(120, 34);
            this.libraryPick.TabIndex = 2;
            // 
            // librariesLabel
            // 
            this.librariesLabel.AutoSize = true;
            this.librariesLabel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.librariesLabel.Location = new System.Drawing.Point(144, 62);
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
            this.threadCount.Location = new System.Drawing.Point(303, 81);
            this.threadCount.Name = "threadCount";
            this.threadCount.Size = new System.Drawing.Size(121, 21);
            this.threadCount.TabIndex = 5;
            // 
            // threadCountLabel
            // 
            this.threadCountLabel.AutoSize = true;
            this.threadCountLabel.Location = new System.Drawing.Point(303, 62);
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
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(452, 62);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 13);
            this.label1.TabIndex = 9;
            this.label1.Text = "Sobel threshold";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Location = new System.Drawing.Point(455, 81);
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(75, 20);
            this.numericUpDown1.TabIndex = 10;
            // 
            // numericUpDown2
            // 
            this.numericUpDown2.Location = new System.Drawing.Point(559, 81);
            this.numericUpDown2.Name = "numericUpDown2";
            this.numericUpDown2.Size = new System.Drawing.Size(75, 20);
            this.numericUpDown2.TabIndex = 12;
            this.numericUpDown2.ValueChanged += new System.EventHandler(this.numericUpDown2_ValueChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(556, 62);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 13);
            this.label2.TabIndex = 11;
            this.label2.Text = "Hough threshold";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.numericUpDown2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.numericUpDown1);
            this.Controls.Add(this.label1);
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
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown2)).EndInit();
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
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.NumericUpDown numericUpDown2;
        private System.Windows.Forms.Label label2;
    }
}
