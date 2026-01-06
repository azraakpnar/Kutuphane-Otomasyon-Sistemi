namespace KutuphaneOtomasyonu
{
    partial class FormEmanet
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormEmanet));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dtpVerilis = new System.Windows.Forms.DateTimePicker();
            this.dtpIade = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbKitapSec = new System.Windows.Forms.ComboBox();
            this.cmbUyeSec = new System.Windows.Forms.ComboBox();
            this.btnEmanetVer = new System.Windows.Forms.Button();
            this.lstEmanetler = new System.Windows.Forms.ListBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btnEmanetYenile = new System.Windows.Forms.Button();
            this.btnKapatEkrani = new System.Windows.Forms.Button();
            this.btnEmanetSil = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(27)))), ((int)(((byte)(50)))));
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.dtpVerilis);
            this.groupBox1.Controls.Add(this.dtpIade);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.cmbKitapSec);
            this.groupBox1.Controls.Add(this.cmbUyeSec);
            this.groupBox1.Font = new System.Drawing.Font("Georgia", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(180)))), ((int)(((byte)(0)))));
            this.groupBox1.Location = new System.Drawing.Point(23, 94);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(397, 242);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Emanet Kitap Verme İşlemi";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(211, 138);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(102, 18);
            this.label4.TabIndex = 7;
            this.label4.Text = "İade Tarihi:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 138);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(115, 18);
            this.label3.TabIndex = 6;
            this.label3.Text = "Veriliş Tarihi:";
            // 
            // dtpVerilis
            // 
            this.dtpVerilis.CalendarMonthBackground = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(215)))), ((int)(((byte)(177)))));
            this.dtpVerilis.Location = new System.Drawing.Point(18, 154);
            this.dtpVerilis.Name = "dtpVerilis";
            this.dtpVerilis.Size = new System.Drawing.Size(141, 25);
            this.dtpVerilis.TabIndex = 5;
            // 
            // dtpIade
            // 
            this.dtpIade.CalendarMonthBackground = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(215)))), ((int)(((byte)(177)))));
            this.dtpIade.Location = new System.Drawing.Point(214, 154);
            this.dtpIade.Name = "dtpIade";
            this.dtpIade.Size = new System.Drawing.Size(143, 25);
            this.dtpIade.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(211, 67);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(87, 18);
            this.label2.TabIndex = 3;
            this.label2.Text = "Kitap Seç:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 67);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(74, 18);
            this.label1.TabIndex = 2;
            this.label1.Text = "Üye Seç:";
            // 
            // cmbKitapSec
            // 
            this.cmbKitapSec.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(215)))), ((int)(((byte)(177)))));
            this.cmbKitapSec.FormattingEnabled = true;
            this.cmbKitapSec.Location = new System.Drawing.Point(214, 92);
            this.cmbKitapSec.Name = "cmbKitapSec";
            this.cmbKitapSec.Size = new System.Drawing.Size(143, 26);
            this.cmbKitapSec.TabIndex = 1;
            // 
            // cmbUyeSec
            // 
            this.cmbUyeSec.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(215)))), ((int)(((byte)(177)))));
            this.cmbUyeSec.FormattingEnabled = true;
            this.cmbUyeSec.Location = new System.Drawing.Point(18, 92);
            this.cmbUyeSec.Name = "cmbUyeSec";
            this.cmbUyeSec.Size = new System.Drawing.Size(141, 26);
            this.cmbUyeSec.TabIndex = 0;
            // 
            // btnEmanetVer
            // 
            this.btnEmanetVer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(180)))), ((int)(((byte)(0)))));
            this.btnEmanetVer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEmanetVer.Font = new System.Drawing.Font("Georgia", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnEmanetVer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(27)))), ((int)(((byte)(50)))));
            this.btnEmanetVer.Location = new System.Drawing.Point(140, 342);
            this.btnEmanetVer.Name = "btnEmanetVer";
            this.btnEmanetVer.Size = new System.Drawing.Size(136, 42);
            this.btnEmanetVer.TabIndex = 8;
            this.btnEmanetVer.Text = "Ödünç Ver";
            this.btnEmanetVer.UseVisualStyleBackColor = false;
            this.btnEmanetVer.Click += new System.EventHandler(this.btnEmanetVer_Click);
            // 
            // lstEmanetler
            // 
            this.lstEmanetler.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(215)))), ((int)(((byte)(177)))));
            this.lstEmanetler.Font = new System.Drawing.Font("Georgia", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lstEmanetler.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(27)))), ((int)(((byte)(50)))));
            this.lstEmanetler.FormattingEnabled = true;
            this.lstEmanetler.ItemHeight = 18;
            this.lstEmanetler.Location = new System.Drawing.Point(442, 94);
            this.lstEmanetler.Name = "lstEmanetler";
            this.lstEmanetler.Size = new System.Drawing.Size(328, 364);
            this.lstEmanetler.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(215)))), ((int)(((byte)(177)))));
            this.label5.Font = new System.Drawing.Font("Georgia", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(518, 73);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(169, 18);
            this.label5.TabIndex = 2;
            this.label5.Text = "Emanet Takip Listesi";
            // 
            // btnEmanetYenile
            // 
            this.btnEmanetYenile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(180)))), ((int)(((byte)(0)))));
            this.btnEmanetYenile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEmanetYenile.Font = new System.Drawing.Font("Georgia", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnEmanetYenile.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(27)))), ((int)(((byte)(50)))));
            this.btnEmanetYenile.Location = new System.Drawing.Point(505, 464);
            this.btnEmanetYenile.Name = "btnEmanetYenile";
            this.btnEmanetYenile.Size = new System.Drawing.Size(198, 37);
            this.btnEmanetYenile.TabIndex = 3;
            this.btnEmanetYenile.Text = "Emanet Listesini Yenile";
            this.btnEmanetYenile.UseVisualStyleBackColor = false;
            this.btnEmanetYenile.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnKapatEkrani
            // 
            this.btnKapatEkrani.BackColor = System.Drawing.Color.Firebrick;
            this.btnKapatEkrani.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKapatEkrani.FlatAppearance.BorderSize = 0;
            this.btnKapatEkrani.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnKapatEkrani.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKapatEkrani.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnKapatEkrani.Location = new System.Drawing.Point(771, -1);
            this.btnKapatEkrani.Name = "btnKapatEkrani";
            this.btnKapatEkrani.Size = new System.Drawing.Size(30, 30);
            this.btnKapatEkrani.TabIndex = 4;
            this.btnKapatEkrani.Text = "X";
            this.btnKapatEkrani.UseVisualStyleBackColor = false;
            this.btnKapatEkrani.Click += new System.EventHandler(this.btnKapatEkrani_Click);
            // 
            // btnEmanetSil
            // 
            this.btnEmanetSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(180)))), ((int)(((byte)(0)))));
            this.btnEmanetSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEmanetSil.Font = new System.Drawing.Font("Georgia", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnEmanetSil.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(27)))), ((int)(((byte)(50)))));
            this.btnEmanetSil.Location = new System.Drawing.Point(536, 507);
            this.btnEmanetSil.Name = "btnEmanetSil";
            this.btnEmanetSil.Size = new System.Drawing.Size(144, 37);
            this.btnEmanetSil.TabIndex = 9;
            this.btnEmanetSil.Text = "Emanet Sil";
            this.btnEmanetSil.UseVisualStyleBackColor = false;
            this.btnEmanetSil.Click += new System.EventHandler(this.btnEmanetSil_Click);
            // 
            // FormEmanet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.btnEmanetSil);
            this.Controls.Add(this.btnEmanetVer);
            this.Controls.Add(this.btnKapatEkrani);
            this.Controls.Add(this.btnEmanetYenile);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lstEmanetler);
            this.Controls.Add(this.groupBox1);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(27)))), ((int)(((byte)(50)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormEmanet";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormEmanet";
            this.Load += new System.EventHandler(this.FormEmanet_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbKitapSec;
        private System.Windows.Forms.ComboBox cmbUyeSec;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpVerilis;
        private System.Windows.Forms.Button btnEmanetVer;
        private System.Windows.Forms.ListBox lstEmanetler;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnEmanetYenile;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtpIade;
        private System.Windows.Forms.Button btnKapatEkrani;
        private System.Windows.Forms.Button btnEmanetSil;
    }
}