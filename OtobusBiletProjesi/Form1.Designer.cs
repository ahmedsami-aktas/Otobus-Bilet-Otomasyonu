namespace OtobusBiletProjesi
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.cmbSeferler = new System.Windows.Forms.ComboBox();
            this.listBoxBiletler = new System.Windows.Forms.ListBox();
            this.groupBoxKoltuklar = new System.Windows.Forms.GroupBox();
            this.btnKoltuk12 = new System.Windows.Forms.Button();
            this.btnKoltuk9 = new System.Windows.Forms.Button();
            this.btnKoltuk3 = new System.Windows.Forms.Button();
            this.btnKoltuk6 = new System.Windows.Forms.Button();
            this.btnKoltuk11 = new System.Windows.Forms.Button();
            this.btnKoltuk10 = new System.Windows.Forms.Button();
            this.btnKoltuk8 = new System.Windows.Forms.Button();
            this.btnKoltuk7 = new System.Windows.Forms.Button();
            this.btnKoltuk5 = new System.Windows.Forms.Button();
            this.btnKoltuk4 = new System.Windows.Forms.Button();
            this.btnKoltuk2 = new System.Windows.Forms.Button();
            this.btnKoltuk1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBoxKoltuklar.SuspendLayout();
            this.SuspendLayout();
            // 
            // cmbSeferler
            // 
            this.cmbSeferler.FormattingEnabled = true;
            this.cmbSeferler.Location = new System.Drawing.Point(130, 63);
            this.cmbSeferler.Name = "cmbSeferler";
            this.cmbSeferler.Size = new System.Drawing.Size(268, 24);
            this.cmbSeferler.TabIndex = 0;
            // 
            // listBoxBiletler
            // 
            this.listBoxBiletler.FormattingEnabled = true;
            this.listBoxBiletler.ItemHeight = 16;
            this.listBoxBiletler.Location = new System.Drawing.Point(423, 12);
            this.listBoxBiletler.Name = "listBoxBiletler";
            this.listBoxBiletler.Size = new System.Drawing.Size(365, 148);
            this.listBoxBiletler.TabIndex = 1;
            // 
            // groupBoxKoltuklar
            // 
            this.groupBoxKoltuklar.Controls.Add(this.btnKoltuk12);
            this.groupBoxKoltuklar.Controls.Add(this.btnKoltuk9);
            this.groupBoxKoltuklar.Controls.Add(this.btnKoltuk3);
            this.groupBoxKoltuklar.Controls.Add(this.btnKoltuk6);
            this.groupBoxKoltuklar.Controls.Add(this.btnKoltuk11);
            this.groupBoxKoltuklar.Controls.Add(this.btnKoltuk10);
            this.groupBoxKoltuklar.Controls.Add(this.btnKoltuk8);
            this.groupBoxKoltuklar.Controls.Add(this.btnKoltuk7);
            this.groupBoxKoltuklar.Controls.Add(this.btnKoltuk5);
            this.groupBoxKoltuklar.Controls.Add(this.btnKoltuk4);
            this.groupBoxKoltuklar.Controls.Add(this.btnKoltuk2);
            this.groupBoxKoltuklar.Controls.Add(this.btnKoltuk1);
            this.groupBoxKoltuklar.Location = new System.Drawing.Point(12, 166);
            this.groupBoxKoltuklar.Name = "groupBoxKoltuklar";
            this.groupBoxKoltuklar.Size = new System.Drawing.Size(776, 272);
            this.groupBoxKoltuklar.TabIndex = 2;
            this.groupBoxKoltuklar.TabStop = false;
            this.groupBoxKoltuklar.Text = "Otobüs Koltuk Planı";
            // 
            // btnKoltuk12
            // 
            this.btnKoltuk12.Location = new System.Drawing.Point(595, 179);
            this.btnKoltuk12.Name = "btnKoltuk12";
            this.btnKoltuk12.Size = new System.Drawing.Size(100, 61);
            this.btnKoltuk12.TabIndex = 11;
            this.btnKoltuk12.Text = "12";
            this.btnKoltuk12.UseVisualStyleBackColor = true;
            this.btnKoltuk12.Click += new System.EventHandler(this.Koltuk_Click);
            // 
            // btnKoltuk9
            // 
            this.btnKoltuk9.Location = new System.Drawing.Point(423, 179);
            this.btnKoltuk9.Name = "btnKoltuk9";
            this.btnKoltuk9.Size = new System.Drawing.Size(100, 61);
            this.btnKoltuk9.TabIndex = 10;
            this.btnKoltuk9.Text = "9";
            this.btnKoltuk9.UseVisualStyleBackColor = true;
            this.btnKoltuk9.Click += new System.EventHandler(this.Koltuk_Click);
            // 
            // btnKoltuk3
            // 
            this.btnKoltuk3.Location = new System.Drawing.Point(95, 179);
            this.btnKoltuk3.Name = "btnKoltuk3";
            this.btnKoltuk3.Size = new System.Drawing.Size(100, 61);
            this.btnKoltuk3.TabIndex = 9;
            this.btnKoltuk3.Text = "3";
            this.btnKoltuk3.UseVisualStyleBackColor = true;
            this.btnKoltuk3.Click += new System.EventHandler(this.Koltuk_Click);
            // 
            // btnKoltuk6
            // 
            this.btnKoltuk6.Location = new System.Drawing.Point(250, 179);
            this.btnKoltuk6.Name = "btnKoltuk6";
            this.btnKoltuk6.Size = new System.Drawing.Size(100, 61);
            this.btnKoltuk6.TabIndex = 8;
            this.btnKoltuk6.Text = "6";
            this.btnKoltuk6.UseVisualStyleBackColor = true;
            this.btnKoltuk6.Click += new System.EventHandler(this.Koltuk_Click);
            // 
            // btnKoltuk11
            // 
            this.btnKoltuk11.Location = new System.Drawing.Point(595, 88);
            this.btnKoltuk11.Name = "btnKoltuk11";
            this.btnKoltuk11.Size = new System.Drawing.Size(100, 61);
            this.btnKoltuk11.TabIndex = 7;
            this.btnKoltuk11.Text = "11";
            this.btnKoltuk11.UseVisualStyleBackColor = true;
            this.btnKoltuk11.Click += new System.EventHandler(this.Koltuk_Click);
            // 
            // btnKoltuk10
            // 
            this.btnKoltuk10.Location = new System.Drawing.Point(595, 21);
            this.btnKoltuk10.Name = "btnKoltuk10";
            this.btnKoltuk10.Size = new System.Drawing.Size(100, 61);
            this.btnKoltuk10.TabIndex = 6;
            this.btnKoltuk10.Text = "10";
            this.btnKoltuk10.UseVisualStyleBackColor = true;
            this.btnKoltuk10.Click += new System.EventHandler(this.Koltuk_Click);
            // 
            // btnKoltuk8
            // 
            this.btnKoltuk8.Location = new System.Drawing.Point(423, 88);
            this.btnKoltuk8.Name = "btnKoltuk8";
            this.btnKoltuk8.Size = new System.Drawing.Size(100, 61);
            this.btnKoltuk8.TabIndex = 5;
            this.btnKoltuk8.Text = "8";
            this.btnKoltuk8.UseVisualStyleBackColor = true;
            this.btnKoltuk8.Click += new System.EventHandler(this.Koltuk_Click);
            // 
            // btnKoltuk7
            // 
            this.btnKoltuk7.Location = new System.Drawing.Point(423, 21);
            this.btnKoltuk7.Name = "btnKoltuk7";
            this.btnKoltuk7.Size = new System.Drawing.Size(100, 61);
            this.btnKoltuk7.TabIndex = 4;
            this.btnKoltuk7.Text = "7";
            this.btnKoltuk7.UseVisualStyleBackColor = true;
            this.btnKoltuk7.Click += new System.EventHandler(this.Koltuk_Click);
            // 
            // btnKoltuk5
            // 
            this.btnKoltuk5.Location = new System.Drawing.Point(250, 88);
            this.btnKoltuk5.Name = "btnKoltuk5";
            this.btnKoltuk5.Size = new System.Drawing.Size(100, 61);
            this.btnKoltuk5.TabIndex = 3;
            this.btnKoltuk5.Text = "5";
            this.btnKoltuk5.UseVisualStyleBackColor = true;
            this.btnKoltuk5.Click += new System.EventHandler(this.Koltuk_Click);
            // 
            // btnKoltuk4
            // 
            this.btnKoltuk4.Location = new System.Drawing.Point(250, 21);
            this.btnKoltuk4.Name = "btnKoltuk4";
            this.btnKoltuk4.Size = new System.Drawing.Size(100, 61);
            this.btnKoltuk4.TabIndex = 2;
            this.btnKoltuk4.Text = "4";
            this.btnKoltuk4.UseVisualStyleBackColor = true;
            this.btnKoltuk4.Click += new System.EventHandler(this.Koltuk_Click);
            // 
            // btnKoltuk2
            // 
            this.btnKoltuk2.Location = new System.Drawing.Point(95, 88);
            this.btnKoltuk2.Name = "btnKoltuk2";
            this.btnKoltuk2.Size = new System.Drawing.Size(100, 61);
            this.btnKoltuk2.TabIndex = 1;
            this.btnKoltuk2.Text = "2";
            this.btnKoltuk2.UseVisualStyleBackColor = true;
            this.btnKoltuk2.Click += new System.EventHandler(this.Koltuk_Click);
            // 
            // btnKoltuk1
            // 
            this.btnKoltuk1.Location = new System.Drawing.Point(95, 21);
            this.btnKoltuk1.Name = "btnKoltuk1";
            this.btnKoltuk1.Size = new System.Drawing.Size(100, 61);
            this.btnKoltuk1.TabIndex = 0;
            this.btnKoltuk1.Text = "1";
            this.btnKoltuk1.UseVisualStyleBackColor = true;
            this.btnKoltuk1.Click += new System.EventHandler(this.Koltuk_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(52, 71);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 16);
            this.label1.TabIndex = 3;
            this.label1.Text = "Seferler:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.groupBoxKoltuklar);
            this.Controls.Add(this.listBoxBiletler);
            this.Controls.Add(this.cmbSeferler);
            this.Name = "Form1";
            this.Text = "Ana Ekran";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBoxKoltuklar.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbSeferler;
        private System.Windows.Forms.ListBox listBoxBiletler;
        private System.Windows.Forms.GroupBox groupBoxKoltuklar;
        private System.Windows.Forms.Button btnKoltuk2;
        private System.Windows.Forms.Button btnKoltuk1;
        private System.Windows.Forms.Button btnKoltuk12;
        private System.Windows.Forms.Button btnKoltuk9;
        private System.Windows.Forms.Button btnKoltuk3;
        private System.Windows.Forms.Button btnKoltuk6;
        private System.Windows.Forms.Button btnKoltuk11;
        private System.Windows.Forms.Button btnKoltuk10;
        private System.Windows.Forms.Button btnKoltuk8;
        private System.Windows.Forms.Button btnKoltuk7;
        private System.Windows.Forms.Button btnKoltuk5;
        private System.Windows.Forms.Button btnKoltuk4;
        private System.Windows.Forms.Label label1;
    }
}

