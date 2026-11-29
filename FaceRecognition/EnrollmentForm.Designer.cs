namespace FaceRecognition
{
    partial class EnrollmentForm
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
            this.pictureLive = new System.Windows.Forms.PictureBox();
            this.lblStepTitle = new System.Windows.Forms.Label();
            this.lblPoseHint = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.lblPhase = new System.Windows.Forms.Label();
            this.grpLabel = new System.Windows.Forms.GroupBox();
            this.btnAnalyze = new System.Windows.Forms.Button();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.btnCapture = new System.Windows.Forms.Button();
            this.btnDeletePhoto = new System.Windows.Forms.Button();
            this.lvPhotos = new System.Windows.Forms.ListView();
            this.imgPhotos = new System.Windows.Forms.ImageList(this.components);
            this.lblCount = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.frameTimer = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pictureLive)).BeginInit();
            this.grpLabel.SuspendLayout();
            this.SuspendLayout();
            //
            // pictureLive
            //
            this.pictureLive.BackColor = System.Drawing.Color.Black;
            this.pictureLive.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureLive.Location = new System.Drawing.Point(8, 8);
            this.pictureLive.Name = "pictureLive";
            this.pictureLive.Size = new System.Drawing.Size(640, 480);
            this.pictureLive.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureLive.TabStop = false;
            //
            // lblStepTitle
            //
            this.lblStepTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblStepTitle.Location = new System.Drawing.Point(8, 494);
            this.lblStepTitle.Name = "lblStepTitle";
            this.lblStepTitle.Size = new System.Drawing.Size(640, 30);
            this.lblStepTitle.Text = "Adım 1/10: Kameraya DÜZ bakın";
            //
            // lblPoseHint
            //
            this.lblPoseHint.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPoseHint.Location = new System.Drawing.Point(8, 526);
            this.lblPoseHint.Name = "lblPoseHint";
            this.lblPoseHint.Size = new System.Drawing.Size(640, 22);
            this.lblPoseHint.Text = "Yüz bekleniyor...";
            //
            // lblInfo
            //
            this.lblInfo.AutoEllipsis = true;
            this.lblInfo.ForeColor = System.Drawing.Color.DimGray;
            this.lblInfo.Location = new System.Drawing.Point(8, 552);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(640, 36);
            this.lblInfo.Text = "";
            //
            // lblPhase
            //
            this.lblPhase.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPhase.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblPhase.Location = new System.Drawing.Point(656, 8);
            this.lblPhase.Name = "lblPhase";
            this.lblPhase.Size = new System.Drawing.Size(336, 40);
            this.lblPhase.Text = "1. Aşama: 10 farklı açıdan fotoğraf çekin";
            //
            // grpLabel
            //
            this.grpLabel.Controls.Add(this.lblName);
            this.grpLabel.Controls.Add(this.txtName);
            this.grpLabel.Enabled = false;
            this.grpLabel.Location = new System.Drawing.Point(656, 456);
            this.grpLabel.Name = "grpLabel";
            this.grpLabel.Size = new System.Drawing.Size(336, 86);
            this.grpLabel.TabIndex = 6;
            this.grpLabel.TabStop = false;
            this.grpLabel.Text = "3. Aşama: Etiket Atama";
            //
            // lblName
            //
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(10, 24);
            this.lblName.Name = "lblName";
            this.lblName.Text = "Bu yüz verisine atanacak etiket (kişi adı):";
            //
            // txtName
            //
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtName.Location = new System.Drawing.Point(10, 46);
            this.txtName.MaxLength = 30;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(316, 27);
            this.txtName.TabIndex = 0;
            this.txtName.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            //
            // btnCapture
            //
            this.btnCapture.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCapture.Location = new System.Drawing.Point(656, 50);
            this.btnCapture.Name = "btnCapture";
            this.btnCapture.Size = new System.Drawing.Size(166, 42);
            this.btnCapture.TabIndex = 1;
            this.btnCapture.Text = "Fotoğraf Çek (Space)";
            this.btnCapture.UseVisualStyleBackColor = true;
            this.btnCapture.Click += new System.EventHandler(this.btnCapture_Click);
            //
            // btnDeletePhoto
            //
            this.btnDeletePhoto.Location = new System.Drawing.Point(826, 50);
            this.btnDeletePhoto.Name = "btnDeletePhoto";
            this.btnDeletePhoto.Size = new System.Drawing.Size(166, 42);
            this.btnDeletePhoto.TabIndex = 2;
            this.btnDeletePhoto.Text = "Seçili Fotoğrafı Sil (Del)";
            this.btnDeletePhoto.UseVisualStyleBackColor = true;
            this.btnDeletePhoto.Click += new System.EventHandler(this.btnDeletePhoto_Click);
            //
            // imgPhotos
            //
            this.imgPhotos.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
            this.imgPhotos.ImageSize = new System.Drawing.Size(80, 80);
            //
            // lvPhotos
            //
            this.lvPhotos.HideSelection = false;
            this.lvPhotos.LargeImageList = this.imgPhotos;
            this.lvPhotos.Location = new System.Drawing.Point(656, 96);
            this.lvPhotos.MultiSelect = false;
            this.lvPhotos.Name = "lvPhotos";
            this.lvPhotos.Size = new System.Drawing.Size(336, 332);
            this.lvPhotos.TabIndex = 3;
            this.lvPhotos.UseCompatibleStateImageBehavior = false;
            this.lvPhotos.View = System.Windows.Forms.View.LargeIcon;
            this.lvPhotos.SelectedIndexChanged += new System.EventHandler(this.lvPhotos_SelectedIndexChanged);
            //
            // lblCount
            //
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCount.Location = new System.Drawing.Point(656, 432);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(336, 22);
            this.lblCount.Text = "Çekilen fotoğraf: 0/10";
            //
            // btnSave
            //
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.Location = new System.Drawing.Point(770, 550);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(120, 40);
            this.btnSave.TabIndex = 4;
            this.btnSave.Enabled = false;
            this.btnSave.Text = "Etiketi Ata ve Kaydet";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnAnalyze
            //
            this.btnAnalyze.Enabled = false;
            this.btnAnalyze.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAnalyze.Location = new System.Drawing.Point(656, 550);
            this.btnAnalyze.Name = "btnAnalyze";
            this.btnAnalyze.Size = new System.Drawing.Size(110, 40);
            this.btnAnalyze.TabIndex = 7;
            this.btnAnalyze.Text = "2. Analiz Et";
            this.btnAnalyze.UseVisualStyleBackColor = true;
            this.btnAnalyze.Click += new System.EventHandler(this.btnAnalyze_Click);
            //
            // btnCancel
            //
            this.btnCancel.Location = new System.Drawing.Point(894, 550);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(98, 40);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "İptal";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // frameTimer
            //
            this.frameTimer.Interval = 40;
            this.frameTimer.Tick += new System.EventHandler(this.frameTimer_Tick);
            //
            // EnrollmentForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 596);
            this.Controls.Add(this.pictureLive);
            this.Controls.Add(this.lblStepTitle);
            this.Controls.Add(this.lblPoseHint);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.lblPhase);
            this.Controls.Add(this.grpLabel);
            this.Controls.Add(this.btnAnalyze);
            this.Controls.Add(this.btnCapture);
            this.Controls.Add(this.btnDeletePhoto);
            this.Controls.Add(this.lvPhotos);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EnrollmentForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Yeni Yüz Kaydı: Fotoğraf Çek → Analiz → Etiket";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.EnrollmentForm_FormClosing);
            this.Load += new System.EventHandler(this.EnrollmentForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.EnrollmentForm_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.pictureLive)).EndInit();
            this.grpLabel.ResumeLayout(false);
            this.grpLabel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.PictureBox pictureLive;
        private System.Windows.Forms.Label lblStepTitle;
        private System.Windows.Forms.Label lblPoseHint;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label lblPhase;
        private System.Windows.Forms.GroupBox grpLabel;
        private System.Windows.Forms.Button btnAnalyze;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Button btnCapture;
        private System.Windows.Forms.Button btnDeletePhoto;
        private System.Windows.Forms.ListView lvPhotos;
        private System.Windows.Forms.ImageList imgPhotos;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Timer frameTimer;
    }
}
