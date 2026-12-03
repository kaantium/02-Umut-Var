namespace umutvar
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.Button_ShowDatabase = new System.Windows.Forms.Button();
            this.LView_MainTable = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader6 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader7 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader8 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Btn_Kaydet = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.TBox_Tc = new System.Windows.Forms.TextBox();
            this.TBox_Malzeme = new System.Windows.Forms.TextBox();
            this.TBox_Adres = new System.Windows.Forms.TextBox();
            this.TBox_Saat = new System.Windows.Forms.TextBox();
            this.TBox_Telefon = new System.Windows.Forms.TextBox();
            this.TBox_Kisi = new System.Windows.Forms.TextBox();
            this.TBox_Ad = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.Btn_Sil = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.TBox_ID_Sil = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.TBox_AraTc = new System.Windows.Forms.TextBox();
            this.TBox_AraAd = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.Timer_Database = new System.Windows.Forms.Timer(this.components);
            this.Lbl_KayitSayisi = new System.Windows.Forms.Label();
            this.Lbl_SilIpucu = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // Button_ShowDatabase
            // 
            this.Button_ShowDatabase.Location = new System.Drawing.Point(12, 9);
            this.Button_ShowDatabase.Name = "Button_ShowDatabase";
            this.Button_ShowDatabase.Size = new System.Drawing.Size(130, 27);
            this.Button_ShowDatabase.TabIndex = 0;
            this.Button_ShowDatabase.Text = "LİSTEYİ YENİLE";
            this.Button_ShowDatabase.UseVisualStyleBackColor = true;
            this.Button_ShowDatabase.Click += new System.EventHandler(this.Button_ShowDatabase_Click);
            // 
            // Lbl_KayitSayisi
            // 
            this.Lbl_KayitSayisi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Lbl_KayitSayisi.ForeColor = System.Drawing.SystemColors.GrayText;
            this.Lbl_KayitSayisi.Location = new System.Drawing.Point(1110, 14);
            this.Lbl_KayitSayisi.Name = "Lbl_KayitSayisi";
            this.Lbl_KayitSayisi.Size = new System.Drawing.Size(200, 18);
            this.Lbl_KayitSayisi.TabIndex = 8;
            this.Lbl_KayitSayisi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // LView_MainTable
            // 
            this.LView_MainTable.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4,
            this.columnHeader5,
            this.columnHeader6,
            this.columnHeader7,
            this.columnHeader8});
            this.LView_MainTable.HideSelection = false;
            this.LView_MainTable.Location = new System.Drawing.Point(12, 44);
            this.LView_MainTable.Name = "LView_MainTable";
            this.LView_MainTable.MultiSelect = false;
            this.LView_MainTable.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.LView_MainTable.FullRowSelect = true;
            this.LView_MainTable.ShowItemToolTips = true;
            this.LView_MainTable.DoubleClick += new System.EventHandler(this.LView_MainTable_DoubleClick);
            this.LView_MainTable.Size = new System.Drawing.Size(1298, 294);
            this.LView_MainTable.TabIndex = 5;
            this.LView_MainTable.UseCompatibleStateImageBehavior = false;
            this.LView_MainTable.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "AD-SOYAD";
            this.columnHeader1.Width = 170;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "TC";
            this.columnHeader2.Width = 100;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "KİŞİ";
            this.columnHeader3.Width = 60;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "TEL";
            this.columnHeader4.Width = 110;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "ADRES";
            this.columnHeader5.Width = 300;
            // 
            // columnHeader6
            // 
            this.columnHeader6.Text = "YARDIM";
            this.columnHeader6.Width = 330;
            // 
            // columnHeader7
            // 
            this.columnHeader7.Text = "SAYFA";
            this.columnHeader7.Width = 70;
            // 
            // columnHeader8
            // 
            this.columnHeader8.Text = "TARİH";
            this.columnHeader8.Width = 130;
            // 
            // Btn_Kaydet
            // 
            this.Btn_Kaydet.Location = new System.Drawing.Point(966, 26);
            this.Btn_Kaydet.Name = "Btn_Kaydet";
            this.Btn_Kaydet.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Btn_Kaydet.Size = new System.Drawing.Size(80, 124);
            this.Btn_Kaydet.TabIndex = 6;
            this.Btn_Kaydet.Text = "KAYDET";
            this.Btn_Kaydet.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.Btn_Kaydet.UseVisualStyleBackColor = true;
            this.Btn_Kaydet.Click += new System.EventHandler(this.Btn_Kaydet_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.TBox_Tc);
            this.groupBox1.Controls.Add(this.TBox_Malzeme);
            this.groupBox1.Controls.Add(this.TBox_Adres);
            this.groupBox1.Controls.Add(this.TBox_Saat);
            this.groupBox1.Controls.Add(this.TBox_Telefon);
            this.groupBox1.Controls.Add(this.TBox_Kisi);
            this.groupBox1.Controls.Add(this.TBox_Ad);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.Btn_Kaydet);
            this.groupBox1.Location = new System.Drawing.Point(12, 346);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Size = new System.Drawing.Size(1056, 162);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "EKLE";
            // 
            // TBox_Tc
            // 
            this.TBox_Tc.Location = new System.Drawing.Point(92, 52);
            this.TBox_Tc.Name = "TBox_Tc";
            this.TBox_Tc.MaxLength = 11;
            this.TBox_Tc.Size = new System.Drawing.Size(200, 20);
            this.TBox_Tc.TabIndex = 1;
            // 
            // TBox_Malzeme
            // 
            this.TBox_Malzeme.Location = new System.Drawing.Point(654, 46);
            this.TBox_Malzeme.Multiline = true;
            this.TBox_Malzeme.Name = "TBox_Malzeme";
            this.TBox_Malzeme.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.TBox_Malzeme.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.TBox_Malzeme.Size = new System.Drawing.Size(300, 104);
            this.TBox_Malzeme.TabIndex = 5;
            // 
            // TBox_Adres
            // 
            this.TBox_Adres.Location = new System.Drawing.Point(308, 46);
            this.TBox_Adres.Multiline = true;
            this.TBox_Adres.Name = "TBox_Adres";
            this.TBox_Adres.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.TBox_Adres.Size = new System.Drawing.Size(330, 104);
            this.TBox_Adres.TabIndex = 4;
            // 
            // TBox_Saat
            // 
            this.TBox_Saat.Location = new System.Drawing.Point(92, 130);
            this.TBox_Saat.Name = "TBox_Saat";
            this.TBox_Saat.ReadOnly = true;
            this.TBox_Saat.TabStop = false;
            this.TBox_Saat.Size = new System.Drawing.Size(200, 20);
            this.TBox_Saat.TabIndex = 7;
            // 
            // TBox_Telefon
            // 
            this.TBox_Telefon.Location = new System.Drawing.Point(92, 104);
            this.TBox_Telefon.Name = "TBox_Telefon";
            this.TBox_Telefon.MaxLength = 15;
            this.TBox_Telefon.Size = new System.Drawing.Size(200, 20);
            this.TBox_Telefon.TabIndex = 3;
            // 
            // TBox_Kisi
            // 
            this.TBox_Kisi.Location = new System.Drawing.Point(92, 78);
            this.TBox_Kisi.Name = "TBox_Kisi";
            this.TBox_Kisi.MaxLength = 3;
            this.TBox_Kisi.Size = new System.Drawing.Size(200, 20);
            this.TBox_Kisi.TabIndex = 2;
            // 
            // TBox_Ad
            // 
            this.TBox_Ad.Location = new System.Drawing.Point(92, 26);
            this.TBox_Ad.Name = "TBox_Ad";
            this.TBox_Ad.Size = new System.Drawing.Size(200, 20);
            this.TBox_Ad.TabIndex = 0;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(652, 26);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(83, 26);
            this.label6.TabIndex = 8;
            this.label6.Text = "VERİLEN MALZEMELER:";
            this.label6.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(306, 26);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(50, 13);
            this.label5.TabIndex = 7;
            this.label5.Text = "ADRES:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(8, 133);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "SAAT:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(8, 55);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(71, 13);
            this.label9.TabIndex = 5;
            this.label9.Text = "T.C. KİMLİK:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(8, 107);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "TELEFON:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(8, 81);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(33, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "KİŞİ SAYISI:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(8, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "AD SOYAD:";
            // 
            // Btn_Sil
            // 
            this.Btn_Sil.Location = new System.Drawing.Point(10, 120);
            this.Btn_Sil.Name = "Btn_Sil";
            this.Btn_Sil.Size = new System.Drawing.Size(214, 30);
            this.Btn_Sil.TabIndex = 1;
            this.Btn_Sil.Text = "SİL";
            this.Btn_Sil.ForeColor = System.Drawing.Color.FromArgb(160, 30, 30);
            this.Btn_Sil.UseVisualStyleBackColor = true;
            this.Btn_Sil.Click += new System.EventHandler(this.Btn_Sil_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.TBox_ID_Sil);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.Lbl_SilIpucu);
            this.groupBox2.Controls.Add(this.Btn_Sil);
            this.groupBox2.Location = new System.Drawing.Point(1076, 346);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox2.Size = new System.Drawing.Size(234, 162);
            this.groupBox2.TabIndex = 7;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "SİL";
            // 
            // TBox_ID_Sil
            // 
            this.TBox_ID_Sil.Location = new System.Drawing.Point(10, 46);
            this.TBox_ID_Sil.Name = "TBox_ID_Sil";
            this.TBox_ID_Sil.MaxLength = 11;
            this.TBox_ID_Sil.Size = new System.Drawing.Size(214, 23);
            this.TBox_ID_Sil.TabIndex = 0;
            // 
            // Lbl_SilIpucu
            // 
            this.Lbl_SilIpucu.ForeColor = System.Drawing.SystemColors.GrayText;
            this.Lbl_SilIpucu.Location = new System.Drawing.Point(8, 74);
            this.Lbl_SilIpucu.Name = "Lbl_SilIpucu";
            this.Lbl_SilIpucu.Size = new System.Drawing.Size(216, 40);
            this.Lbl_SilIpucu.TabIndex = 2;
            this.Lbl_SilIpucu.Text = "Listede bir satıra çift tıklayarak da seçebilirsiniz.";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(8, 26);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(163, 13);
            this.label7.TabIndex = 5;
            this.label7.Text = "T.C. KİMLİK:";
            // 
            // TBox_AraTc
            // 
            this.TBox_AraTc.Location = new System.Drawing.Point(548, 12);
            this.TBox_AraTc.Name = "TBox_AraTc";
            this.TBox_AraTc.MaxLength = 11;
            this.TBox_AraTc.Size = new System.Drawing.Size(150, 23);
            this.TBox_AraTc.TabIndex = 4;
            this.TBox_AraTc.TextChanged += new System.EventHandler(this.TBox_AraTc_TextChanged);
            // 
            // TBox_AraAd
            // 
            this.TBox_AraAd.Location = new System.Drawing.Point(234, 12);
            this.TBox_AraAd.Name = "TBox_AraAd";
            this.TBox_AraAd.Size = new System.Drawing.Size(220, 23);
            this.TBox_AraAd.TabIndex = 2;
            this.TBox_AraAd.TextChanged += new System.EventHandler(this.TBox_AraAd_TextChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(472, 15);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(71, 13);
            this.label10.TabIndex = 3;
            this.label10.Text = "T.C. KİMLİK:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(164, 15);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(28, 13);
            this.label8.TabIndex = 1;
            this.label8.Text = "AD SOYAD:";
            // 
            // Timer_Database
            // 
            this.Timer_Database.Tick += new System.EventHandler(this.Timer_Database_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ClientSize = new System.Drawing.Size(1322, 518);
            this.MinimumSize = new System.Drawing.Size(1100, 520);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.LView_MainTable);
            this.Controls.Add(this.Button_ShowDatabase);
            this.Controls.Add(this.Lbl_KayitSayisi);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.TBox_AraAd);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.TBox_AraTc);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "UMUT VAR!";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button Button_ShowDatabase;
        private System.Windows.Forms.ListView LView_MainTable;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.ColumnHeader columnHeader6;
        private System.Windows.Forms.Button Btn_Kaydet;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox TBox_Malzeme;
        private System.Windows.Forms.TextBox TBox_Adres;
        private System.Windows.Forms.TextBox TBox_Saat;
        private System.Windows.Forms.TextBox TBox_Telefon;
        private System.Windows.Forms.TextBox TBox_Kisi;
        private System.Windows.Forms.TextBox TBox_Ad;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button Btn_Sil;
        private System.Windows.Forms.ColumnHeader columnHeader7;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox TBox_ID_Sil;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox TBox_Tc;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ColumnHeader columnHeader8;
        private System.Windows.Forms.TextBox TBox_AraTc;
        private System.Windows.Forms.TextBox TBox_AraAd;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Timer Timer_Database;
        private System.Windows.Forms.Label Lbl_KayitSayisi;
        private System.Windows.Forms.Label Lbl_SilIpucu;
    }
}

