namespace KeyEventLogger
{
    partial class Form1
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
            btnBaslat = new Button();
            btnDurdur = new Button();
            btnTemizle = new Button();
            btnKaydet = new Button();
            lblDurum = new Label();
            lblDeneme = new Label();
            txtDeneme = new TextBox();
            lstKayitlar = new ListBox();
            chkKeyUp = new CheckBox();
            lblIstatistik = new Label();
            statusStrip1 = new StatusStrip();
            lblBilgi = new ToolStripStatusLabel();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // btnBaslat
            // 
            btnBaslat.Location = new Point(12, 12);
            btnBaslat.Name = "btnBaslat";
            btnBaslat.Size = new Size(100, 32);
            btnBaslat.TabIndex = 0;
            btnBaslat.Text = "▶ Başlat";
            btnBaslat.UseVisualStyleBackColor = true;
            // 
            // btnDurdur
            // 
            btnDurdur.Location = new Point(118, 12);
            btnDurdur.Name = "btnDurdur";
            btnDurdur.Size = new Size(100, 32);
            btnDurdur.TabIndex = 1;
            btnDurdur.Text = "■ Durdur";
            btnDurdur.UseVisualStyleBackColor = true;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(224, 12);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(100, 32);
            btnTemizle.TabIndex = 2;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(330, 12);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(140, 32);
            btnKaydet.TabIndex = 3;
            btnKaydet.Text = ".txt Olarak Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDurum.ForeColor = Color.Gray;
            lblDurum.Location = new Point(490, 17);
            lblDurum.Name = "lblDurum";
            lblDurum.Text = "■ KAYIT KAPALI";
            // 
            // lblDeneme
            // 
            lblDeneme.AutoSize = true;
            lblDeneme.Location = new Point(12, 56);
            lblDeneme.Name = "lblDeneme";
            lblDeneme.Text = "Deneme alanı (kayıt açıkken buraya yazabilirsiniz):";
            // 
            // txtDeneme
            // 
            txtDeneme.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDeneme.Location = new Point(12, 76);
            txtDeneme.Name = "txtDeneme";
            txtDeneme.Size = new Size(736, 23);
            txtDeneme.TabIndex = 4;
            // 
            // lstKayitlar
            // 
            lstKayitlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstKayitlar.Font = new Font("Consolas", 10F);
            lstKayitlar.HorizontalScrollbar = true;
            lstKayitlar.IntegralHeight = false;
            lstKayitlar.Location = new Point(12, 110);
            lstKayitlar.Name = "lstKayitlar";
            lstKayitlar.Size = new Size(736, 340);
            lstKayitlar.TabIndex = 5;
            // 
            // chkKeyUp
            // 
            chkKeyUp.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            chkKeyUp.AutoSize = true;
            chkKeyUp.Location = new Point(12, 460);
            chkKeyUp.Name = "chkKeyUp";
            chkKeyUp.TabIndex = 6;
            chkKeyUp.Text = "KeyUp olaylarını da kaydet";
            chkKeyUp.UseVisualStyleBackColor = true;
            // 
            // lblIstatistik
            // 
            lblIstatistik.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblIstatistik.AutoSize = true;
            lblIstatistik.Location = new Point(12, 490);
            lblIstatistik.Name = "lblIstatistik";
            lblIstatistik.Text = "Toplam tuş basımı: 0";
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblBilgi });
            statusStrip1.Location = new Point(0, 518);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(760, 22);
            statusStrip1.TabIndex = 7;
            // 
            // lblBilgi
            // 
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Text = "Bu uygulama yalnızca kendi penceresi aktifken tuş olaylarını kaydeder.";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 540);
            Controls.Add(btnBaslat);
            Controls.Add(btnDurdur);
            Controls.Add(btnTemizle);
            Controls.Add(btnKaydet);
            Controls.Add(lblDurum);
            Controls.Add(lblDeneme);
            Controls.Add(txtDeneme);
            Controls.Add(lstKayitlar);
            Controls.Add(chkKeyUp);
            Controls.Add(lblIstatistik);
            Controls.Add(statusStrip1);
            KeyPreview = true;
            MinimumSize = new Size(600, 400);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Key Event Logger";
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBaslat;
        private Button btnDurdur;
        private Button btnTemizle;
        private Button btnKaydet;
        private Label lblDurum;
        private Label lblDeneme;
        private TextBox txtDeneme;
        private ListBox lstKayitlar;
        private CheckBox chkKeyUp;
        private Label lblIstatistik;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblBilgi;
    }
}