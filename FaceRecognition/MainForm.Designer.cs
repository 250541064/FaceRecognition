namespace FaceRecognition
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pictureBox = new System.Windows.Forms.PictureBox();
            this.grpSource = new System.Windows.Forms.GroupBox();
            this.lblCamera = new System.Windows.Forms.Label();
            this.numCamera = new System.Windows.Forms.NumericUpDown();
            this.btnCameraStart = new System.Windows.Forms.Button();
            this.btnCameraStop = new System.Windows.Forms.Button();
            this.btnSelectImage = new System.Windows.Forms.Button();
            this.grpTrain = new System.Windows.Forms.GroupBox();
            this.lblPeople = new System.Windows.Forms.Label();
            this.btnEnroll = new System.Windows.Forms.Button();
            this.btnDeleteAll = new System.Windows.Forms.Button();
            this.btnTrain = new System.Windows.Forms.Button();
            this.lstLabels = new System.Windows.Forms.ListBox();
            this.btnDeleteLabel = new System.Windows.Forms.Button();
            this.btnOpenFolder = new System.Windows.Forms.Button();
            this.grpOptions = new System.Windows.Forms.GroupBox();
            this.chkRecognize = new System.Windows.Forms.CheckBox();
            this.chkSaveDetected = new System.Windows.Forms.CheckBox();
            this.lblThreshold = new System.Windows.Forms.Label();
            this.numThreshold = new System.Windows.Forms.NumericUpDown();
            this.grpResults = new System.Windows.Forms.GroupBox();
            this.lstResults = new System.Windows.Forms.ListBox();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.frameTimer = new System.Windows.Forms.Timer(this.components);
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
            this.grpSource.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCamera)).BeginInit();
            this.grpTrain.SuspendLayout();
            this.grpOptions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numThreshold)).BeginInit();
            this.grpResults.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            //
            // pictureBox
            //
            this.pictureBox.BackColor = System.Drawing.Color.Black;
            this.pictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox.Location = new System.Drawing.Point(8, 8);
            this.pictureBox.Name = "pictureBox";
            this.pictureBox.Size = new System.Drawing.Size(640, 480);
            this.pictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox.TabStop = false;
            //
            // grpSource
            //
            this.grpSource.Controls.Add(this.lblCamera);
            this.grpSource.Controls.Add(this.numCamera);
            this.grpSource.Controls.Add(this.btnCameraStart);
            this.grpSource.Controls.Add(this.btnCameraStop);
            this.grpSource.Controls.Add(this.btnSelectImage);
            this.grpSource.Location = new System.Drawing.Point(656, 8);
            this.grpSource.Name = "grpSource";
            this.grpSource.Size = new System.Drawing.Size(336, 98);
            this.grpSource.TabIndex = 0;
            this.grpSource.TabStop = false;
            this.grpSource.Text = "Görüntü Kaynağı";
            //
            // lblCamera
            //
            this.lblCamera.AutoSize = true;
            this.lblCamera.Location = new System.Drawing.Point(12, 28);
            this.lblCamera.Name = "lblCamera";
            this.lblCamera.Text = "Kamera:";
            //
            // numCamera
            //
            this.numCamera.Location = new System.Drawing.Point(70, 24);
            this.numCamera.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            this.numCamera.Name = "numCamera";
            this.numCamera.Size = new System.Drawing.Size(50, 23);
            this.numCamera.TabIndex = 0;
            //
            // btnCameraStart
            //
            this.btnCameraStart.Location = new System.Drawing.Point(130, 20);
            this.btnCameraStart.Name = "btnCameraStart";
            this.btnCameraStart.Size = new System.Drawing.Size(96, 30);
            this.btnCameraStart.TabIndex = 1;
            this.btnCameraStart.Text = "Kamera Başlat";
            this.btnCameraStart.UseVisualStyleBackColor = true;
            this.btnCameraStart.Click += new System.EventHandler(this.btnCameraStart_Click);
            //
            // btnCameraStop
            //
            this.btnCameraStop.Enabled = false;
            this.btnCameraStop.Location = new System.Drawing.Point(232, 20);
            this.btnCameraStop.Name = "btnCameraStop";
            this.btnCameraStop.Size = new System.Drawing.Size(96, 30);
            this.btnCameraStop.TabIndex = 2;
            this.btnCameraStop.Text = "Kamera Durdur";
            this.btnCameraStop.UseVisualStyleBackColor = true;
            this.btnCameraStop.Click += new System.EventHandler(this.btnCameraStop_Click);
            //
            // btnSelectImage
            //
            this.btnSelectImage.Location = new System.Drawing.Point(12, 58);
            this.btnSelectImage.Name = "btnSelectImage";
            this.btnSelectImage.Size = new System.Drawing.Size(316, 30);
            this.btnSelectImage.TabIndex = 3;
            this.btnSelectImage.Text = "Görüntü Seç (dosyadan)";
            this.btnSelectImage.UseVisualStyleBackColor = true;
            this.btnSelectImage.Click += new System.EventHandler(this.btnSelectImage_Click);
            //
            // grpTrain
            //
            this.grpTrain.Controls.Add(this.lblPeople);
            this.grpTrain.Controls.Add(this.lstLabels);
            this.grpTrain.Controls.Add(this.btnEnroll);
            this.grpTrain.Controls.Add(this.btnDeleteAll);
            this.grpTrain.Controls.Add(this.btnDeleteLabel);
            this.grpTrain.Controls.Add(this.btnTrain);
            this.grpTrain.Controls.Add(this.btnOpenFolder);
            this.grpTrain.Location = new System.Drawing.Point(656, 112);
            this.grpTrain.Name = "grpTrain";
            this.grpTrain.Size = new System.Drawing.Size(336, 222);
            this.grpTrain.TabIndex = 1;
            this.grpTrain.TabStop = false;
            this.grpTrain.Text = "Kişi Kaydı (10 açıdan fotoğraf)";
            //
            // lblPeople
            //
            this.lblPeople.AutoSize = true;
            this.lblPeople.Location = new System.Drawing.Point(12, 22);
            this.lblPeople.Name = "lblPeople";
            this.lblPeople.Text = "Kayıtlı kişiler (veritabanı):";
            //
            // lstLabels
            //
            this.lstLabels.IntegralHeight = false;
            this.lstLabels.Location = new System.Drawing.Point(12, 42);
            this.lstLabels.Name = "lstLabels";
            this.lstLabels.Size = new System.Drawing.Size(316, 96);
            this.lstLabels.TabIndex = 0;
            //
            // btnEnroll
            //
            this.btnEnroll.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEnroll.Location = new System.Drawing.Point(12, 144);
            this.btnEnroll.Name = "btnEnroll";
            this.btnEnroll.Size = new System.Drawing.Size(154, 32);
            this.btnEnroll.TabIndex = 1;
            this.btnEnroll.Text = "+ Yeni Kişi Kaydet";
            this.btnEnroll.UseVisualStyleBackColor = true;
            this.btnEnroll.Click += new System.EventHandler(this.btnEnroll_Click);
            //
            // btnDeleteAll
            //
            this.btnDeleteAll.ForeColor = System.Drawing.Color.Firebrick;
            this.btnDeleteAll.Location = new System.Drawing.Point(174, 144);
            this.btnDeleteAll.Name = "btnDeleteAll";
            this.btnDeleteAll.Size = new System.Drawing.Size(154, 32);
            this.btnDeleteAll.TabIndex = 2;
            this.btnDeleteAll.Text = "Tüm Kayıtları Sil";
            this.btnDeleteAll.UseVisualStyleBackColor = true;
            this.btnDeleteAll.Click += new System.EventHandler(this.btnDeleteAll_Click);
            //
            // btnDeleteLabel
            //
            this.btnDeleteLabel.Location = new System.Drawing.Point(12, 182);
            this.btnDeleteLabel.Name = "btnDeleteLabel";
            this.btnDeleteLabel.Size = new System.Drawing.Size(100, 30);
            this.btnDeleteLabel.TabIndex = 3;
            this.btnDeleteLabel.Text = "Seçili Kişiyi Sil";
            this.btnDeleteLabel.UseVisualStyleBackColor = true;
            this.btnDeleteLabel.Click += new System.EventHandler(this.btnDeleteLabel_Click);
            //
            // btnTrain
            //
            this.btnTrain.Location = new System.Drawing.Point(118, 182);
            this.btnTrain.Name = "btnTrain";
            this.btnTrain.Size = new System.Drawing.Size(100, 30);
            this.btnTrain.TabIndex = 4;
            this.btnTrain.Text = "Veriyi Yenile";
            this.btnTrain.UseVisualStyleBackColor = true;
            this.btnTrain.Click += new System.EventHandler(this.btnTrain_Click);
            //
            // btnOpenFolder
            //
            this.btnOpenFolder.Location = new System.Drawing.Point(224, 182);
            this.btnOpenFolder.Name = "btnOpenFolder";
            this.btnOpenFolder.Size = new System.Drawing.Size(104, 30);
            this.btnOpenFolder.TabIndex = 5;
            this.btnOpenFolder.Text = "Klasörü Aç";
            this.btnOpenFolder.UseVisualStyleBackColor = true;
            this.btnOpenFolder.Click += new System.EventHandler(this.btnOpenFolder_Click);
            //
            // grpOptions
            //
            this.grpOptions.Controls.Add(this.chkRecognize);
            this.grpOptions.Controls.Add(this.chkSaveDetected);
            this.grpOptions.Controls.Add(this.lblThreshold);
            this.grpOptions.Controls.Add(this.numThreshold);
            this.grpOptions.Location = new System.Drawing.Point(656, 340);
            this.grpOptions.Name = "grpOptions";
            this.grpOptions.Size = new System.Drawing.Size(336, 96);
            this.grpOptions.TabIndex = 2;
            this.grpOptions.TabStop = false;
            this.grpOptions.Text = "Seçenekler";
            //
            // chkRecognize
            //
            this.chkRecognize.AutoSize = true;
            this.chkRecognize.Checked = true;
            this.chkRecognize.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkRecognize.Location = new System.Drawing.Point(12, 22);
            this.chkRecognize.Name = "chkRecognize";
            this.chkRecognize.TabIndex = 0;
            this.chkRecognize.Text = "Tanıma yap (SFace derin öğrenme)";
            //
            // chkSaveDetected
            //
            this.chkSaveDetected.AutoSize = true;
            this.chkSaveDetected.Location = new System.Drawing.Point(12, 44);
            this.chkSaveDetected.Name = "chkSaveDetected";
            this.chkSaveDetected.TabIndex = 1;
            this.chkSaveDetected.Text = "Algılanan yüzleri klasöre kaydet (saniyede 1)";
            //
            // lblThreshold
            //
            this.lblThreshold.AutoSize = true;
            this.lblThreshold.Location = new System.Drawing.Point(12, 68);
            this.lblThreshold.Name = "lblThreshold";
            this.lblThreshold.Text = "Benzerlik eşiği (0-1):";
            //
            // numThreshold
            //
            this.numThreshold.DecimalPlaces = 2;
            this.numThreshold.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            this.numThreshold.Location = new System.Drawing.Point(150, 64);
            this.numThreshold.Maximum = new decimal(new int[] { 90, 0, 0, 131072 });
            this.numThreshold.Minimum = new decimal(new int[] { 20, 0, 0, 131072 });
            this.numThreshold.Name = "numThreshold";
            this.numThreshold.Size = new System.Drawing.Size(70, 23);
            this.numThreshold.TabIndex = 2;
            this.numThreshold.Value = new decimal(new int[] { 40, 0, 0, 131072 });
            this.numThreshold.ValueChanged += new System.EventHandler(this.numThreshold_ValueChanged);
            //
            // grpResults
            //
            this.grpResults.Controls.Add(this.lstResults);
            this.grpResults.Location = new System.Drawing.Point(656, 442);
            this.grpResults.Name = "grpResults";
            this.grpResults.Size = new System.Drawing.Size(336, 110);
            this.grpResults.TabIndex = 3;
            this.grpResults.TabStop = false;
            this.grpResults.Text = "Algılanan / Tahmin Edilen";
            //
            // lstResults
            //
            this.lstResults.IntegralHeight = false;
            this.lstResults.Location = new System.Drawing.Point(12, 22);
            this.lstResults.Name = "lstResults";
            this.lstResults.Size = new System.Drawing.Size(316, 80);
            this.lstResults.TabIndex = 0;
            //
            // statusStrip
            //
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.lblStatus });
            this.statusStrip.Location = new System.Drawing.Point(0, 558);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1000, 22);
            //
            // lblStatus
            //
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Text = "Hazır";
            //
            // frameTimer
            //
            this.frameTimer.Interval = 33;
            this.frameTimer.Tick += new System.EventHandler(this.frameTimer_Tick);
            //
            // openFileDialog
            //
            this.openFileDialog.Filter = "Resim dosyaları (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
            this.openFileDialog.Title = "Görüntü Seç";
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 580);
            this.Controls.Add(this.pictureBox);
            this.Controls.Add(this.grpSource);
            this.Controls.Add(this.grpTrain);
            this.Controls.Add(this.grpOptions);
            this.Controls.Add(this.grpResults);
            this.Controls.Add(this.statusStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "YMH219 - OpenCV ile Yüz Algılama ve Tanıma (YuNet + SFace)";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
            this.grpSource.ResumeLayout(false);
            this.grpSource.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCamera)).EndInit();
            this.grpTrain.ResumeLayout(false);
            this.grpTrain.PerformLayout();
            this.grpOptions.ResumeLayout(false);
            this.grpOptions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numThreshold)).EndInit();
            this.grpResults.ResumeLayout(false);
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox;
        private System.Windows.Forms.GroupBox grpSource;
        private System.Windows.Forms.Label lblCamera;
        private System.Windows.Forms.NumericUpDown numCamera;
        private System.Windows.Forms.Button btnCameraStart;
        private System.Windows.Forms.Button btnCameraStop;
        private System.Windows.Forms.Button btnSelectImage;
        private System.Windows.Forms.GroupBox grpTrain;
        private System.Windows.Forms.Label lblPeople;
        private System.Windows.Forms.Button btnEnroll;
        private System.Windows.Forms.Button btnDeleteAll;
        private System.Windows.Forms.Button btnTrain;
        private System.Windows.Forms.ListBox lstLabels;
        private System.Windows.Forms.Button btnDeleteLabel;
        private System.Windows.Forms.Button btnOpenFolder;
        private System.Windows.Forms.GroupBox grpOptions;
        private System.Windows.Forms.CheckBox chkRecognize;
        private System.Windows.Forms.CheckBox chkSaveDetected;
        private System.Windows.Forms.Label lblThreshold;
        private System.Windows.Forms.NumericUpDown numThreshold;
        private System.Windows.Forms.GroupBox grpResults;
        private System.Windows.Forms.ListBox lstResults;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.Timer frameTimer;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
    }
}
