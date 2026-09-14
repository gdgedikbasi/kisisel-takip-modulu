namespace Staj_Projesi
{
    partial class GorevTakipModulu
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
            this.components = new System.ComponentModel.Container();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label9 = new System.Windows.Forms.Label();
            this.btnGeriTusu = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.stajProjeDBDataSet = new Staj_Projesi.StajProjeDBDataSet();
            this.stajProjeDBDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.stajProjeDBDataSet1 = new Staj_Projesi.StajProjeDBDataSet1();
            this.gorevlerBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.gorevlerTableAdapter = new Staj_Projesi.StajProjeDBDataSet1TableAdapters.GorevlerTableAdapter();
            this.btnGrafik = new System.Windows.Forms.Button();
            this.cmbDurumDegistir = new System.Windows.Forms.ComboBox();
            this.btnDurumGuncelle = new System.Windows.Forms.Button();
            this.dtpBitis = new System.Windows.Forms.DateTimePicker();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnEkle = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.dtpBaslangic = new System.Windows.Forms.DateTimePicker();
            this.txtAtananKisi = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtAciklama = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtGorevAdi = new System.Windows.Forms.TextBox();
            this.btnFiltrele = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.dtpSonTarih = new System.Windows.Forms.DateTimePicker();
            this.gorevlerBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.stajProjeDBDataSet2 = new Staj_Projesi.StajProjeDBDataSet2();
            this.gorevlerTableAdapter1 = new Staj_Projesi.StajProjeDBDataSet2TableAdapters.GorevlerTableAdapter();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label10 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.dgvGorevler = new System.Windows.Forms.DataGridView();
            this.gorevIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gorevAdiDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.aciklamaDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.atananKisiDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sonTarihDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.durumDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gorevlerBindingSource2 = new System.Windows.Forms.BindingSource(this.components);
            this.gorevlerTableAdapter2 = new Staj_Projesi.StajProjeDBDataSetTableAdapters.GorevlerTableAdapter();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.stajProjeDBDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stajProjeDBDataSetBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stajProjeDBDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gorevlerBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gorevlerBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stajProjeDBDataSet2)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGorevler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gorevlerBindingSource2)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.SteelBlue;
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.btnGeriTusu);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1549, 130);
            this.panel1.TabIndex = 0;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.SteelBlue;
            this.label9.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(12, 45);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(196, 28);
            this.label9.TabIndex = 4;
            this.label9.Text = "Görev Takip Modülü";
            // 
            // btnGeriTusu
            // 
            this.btnGeriTusu.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGeriTusu.ForeColor = System.Drawing.Color.SteelBlue;
            this.btnGeriTusu.Location = new System.Drawing.Point(11, 81);
            this.btnGeriTusu.Name = "btnGeriTusu";
            this.btnGeriTusu.Size = new System.Drawing.Size(51, 46);
            this.btnGeriTusu.TabIndex = 4;
            this.btnGeriTusu.Text = "⭠";
            this.btnGeriTusu.UseVisualStyleBackColor = true;
            this.btnGeriTusu.Click += new System.EventHandler(this.btnGeriTusu_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.SteelBlue;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(227, 45);
            this.label1.TabIndex = 1;
            this.label1.Text = "Duygu\'s Şirket";
            // 
            // stajProjeDBDataSet
            // 
            this.stajProjeDBDataSet.DataSetName = "StajProjeDBDataSet";
            this.stajProjeDBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // stajProjeDBDataSetBindingSource
            // 
            this.stajProjeDBDataSetBindingSource.DataSource = this.stajProjeDBDataSet;
            this.stajProjeDBDataSetBindingSource.Position = 0;
            // 
            // stajProjeDBDataSet1
            // 
            this.stajProjeDBDataSet1.DataSetName = "StajProjeDBDataSet1";
            this.stajProjeDBDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // gorevlerBindingSource
            // 
            this.gorevlerBindingSource.DataMember = "Gorevler";
            this.gorevlerBindingSource.DataSource = this.stajProjeDBDataSet1;
            // 
            // gorevlerTableAdapter
            // 
            this.gorevlerTableAdapter.ClearBeforeFill = true;
            // 
            // btnGrafik
            // 
            this.btnGrafik.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGrafik.ForeColor = System.Drawing.Color.SteelBlue;
            this.btnGrafik.Location = new System.Drawing.Point(513, 470);
            this.btnGrafik.Name = "btnGrafik";
            this.btnGrafik.Size = new System.Drawing.Size(129, 119);
            this.btnGrafik.TabIndex = 4;
            this.btnGrafik.Text = "Grafikleri Göster";
            this.btnGrafik.UseVisualStyleBackColor = true;
            this.btnGrafik.Click += new System.EventHandler(this.btnGrafik_Click);
            // 
            // cmbDurumDegistir
            // 
            this.cmbDurumDegistir.BackColor = System.Drawing.Color.White;
            this.cmbDurumDegistir.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDurumDegistir.ForeColor = System.Drawing.Color.SteelBlue;
            this.cmbDurumDegistir.FormattingEnabled = true;
            this.cmbDurumDegistir.Items.AddRange(new object[] {
            "Yapılacak",
            "Devam Ediyor",
            "Tamamlandı"});
            this.cmbDurumDegistir.Location = new System.Drawing.Point(210, 302);
            this.cmbDurumDegistir.Name = "cmbDurumDegistir";
            this.cmbDurumDegistir.Size = new System.Drawing.Size(297, 36);
            this.cmbDurumDegistir.TabIndex = 4;
            // 
            // btnDurumGuncelle
            // 
            this.btnDurumGuncelle.BackColor = System.Drawing.Color.White;
            this.btnDurumGuncelle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDurumGuncelle.ForeColor = System.Drawing.Color.SteelBlue;
            this.btnDurumGuncelle.Location = new System.Drawing.Point(514, 266);
            this.btnDurumGuncelle.Name = "btnDurumGuncelle";
            this.btnDurumGuncelle.Size = new System.Drawing.Size(129, 72);
            this.btnDurumGuncelle.TabIndex = 4;
            this.btnDurumGuncelle.Text = "Durum Güncelle";
            this.btnDurumGuncelle.UseVisualStyleBackColor = false;
            this.btnDurumGuncelle.Click += new System.EventHandler(this.btnDurumGuncelle_Click);
            // 
            // dtpBitis
            // 
            this.dtpBitis.Location = new System.Drawing.Point(267, 415);
            this.dtpBitis.Name = "dtpBitis";
            this.dtpBitis.Size = new System.Drawing.Size(200, 26);
            this.dtpBitis.TabIndex = 5;
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.White;
            this.btnSil.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSil.ForeColor = System.Drawing.Color.SteelBlue;
            this.btnSil.Location = new System.Drawing.Point(514, 154);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(130, 72);
            this.btnSil.TabIndex = 3;
            this.btnSil.Text = "Seçili Görevi Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnEkle
            // 
            this.btnEkle.BackColor = System.Drawing.Color.White;
            this.btnEkle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEkle.ForeColor = System.Drawing.Color.SteelBlue;
            this.btnEkle.Location = new System.Drawing.Point(513, 56);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(130, 72);
            this.btnEkle.TabIndex = 4;
            this.btnEkle.Text = "Görev Ekle";
            this.btnEkle.UseVisualStyleBackColor = false;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.SteelBlue;
            this.label6.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(8, 100);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(196, 28);
            this.label6.TabIndex = 4;
            this.label6.Text = "Atanan Kişiyi Giriniz:";
            // 
            // dtpBaslangic
            // 
            this.dtpBaslangic.Location = new System.Drawing.Point(40, 415);
            this.dtpBaslangic.Name = "dtpBaslangic";
            this.dtpBaslangic.Size = new System.Drawing.Size(200, 26);
            this.dtpBaslangic.TabIndex = 4;
            // 
            // txtAtananKisi
            // 
            this.txtAtananKisi.Location = new System.Drawing.Point(210, 104);
            this.txtAtananKisi.Name = "txtAtananKisi";
            this.txtAtananKisi.Size = new System.Drawing.Size(297, 26);
            this.txtAtananKisi.TabIndex = 4;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.SteelBlue;
            this.label5.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(93, 156);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(111, 28);
            this.label5.TabIndex = 4;
            this.label5.Text = "Açıklayınız:";
            // 
            // txtAciklama
            // 
            this.txtAciklama.Location = new System.Drawing.Point(210, 156);
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.Size = new System.Drawing.Size(297, 26);
            this.txtAciklama.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.SteelBlue;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(0, 58);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(204, 28);
            this.label4.TabIndex = 4;
            this.label4.Text = "Görevin adını yazınız:";
            // 
            // txtGorevAdi
            // 
            this.txtGorevAdi.Location = new System.Drawing.Point(210, 58);
            this.txtGorevAdi.Name = "txtGorevAdi";
            this.txtGorevAdi.Size = new System.Drawing.Size(297, 26);
            this.txtGorevAdi.TabIndex = 4;
            // 
            // btnFiltrele
            // 
            this.btnFiltrele.BackColor = System.Drawing.Color.White;
            this.btnFiltrele.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFiltrele.ForeColor = System.Drawing.Color.SteelBlue;
            this.btnFiltrele.Location = new System.Drawing.Point(514, 369);
            this.btnFiltrele.Name = "btnFiltrele";
            this.btnFiltrele.Size = new System.Drawing.Size(129, 72);
            this.btnFiltrele.TabIndex = 4;
            this.btnFiltrele.Text = "Filtrele";
            this.btnFiltrele.UseVisualStyleBackColor = false;
            this.btnFiltrele.Click += new System.EventHandler(this.btnFiltrele_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.SteelBlue;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(35, 198);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(169, 28);
            this.label3.TabIndex = 5;
            this.label3.Text = "Son Tarihi Giriniz:";
            // 
            // dtpSonTarih
            // 
            this.dtpSonTarih.CalendarTitleBackColor = System.Drawing.Color.SteelBlue;
            this.dtpSonTarih.Location = new System.Drawing.Point(210, 200);
            this.dtpSonTarih.Name = "dtpSonTarih";
            this.dtpSonTarih.Size = new System.Drawing.Size(297, 26);
            this.dtpSonTarih.TabIndex = 4;
            // 
            // gorevlerBindingSource1
            // 
            this.gorevlerBindingSource1.DataMember = "Gorevler";
            this.gorevlerBindingSource1.DataSource = this.stajProjeDBDataSet2;
            // 
            // stajProjeDBDataSet2
            // 
            this.stajProjeDBDataSet2.DataSetName = "StajProjeDBDataSet2";
            this.stajProjeDBDataSet2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // gorevlerTableAdapter1
            // 
            this.gorevlerTableAdapter1.ClearBeforeFill = true;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.SteelBlue;
            this.panel2.Controls.Add(this.label10);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.btnGrafik);
            this.panel2.Controls.Add(this.dtpBitis);
            this.panel2.Controls.Add(this.btnFiltrele);
            this.panel2.Controls.Add(this.btnDurumGuncelle);
            this.panel2.Controls.Add(this.dtpBaslangic);
            this.panel2.Controls.Add(this.btnEkle);
            this.panel2.Controls.Add(this.cmbDurumDegistir);
            this.panel2.Controls.Add(this.btnSil);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.dtpSonTarih);
            this.panel2.Controls.Add(this.txtGorevAdi);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.txtAtananKisi);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.txtAciklama);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.Location = new System.Drawing.Point(0, 130);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(642, 589);
            this.panel2.TabIndex = 1;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label10.ForeColor = System.Drawing.Color.White;
            this.label10.Location = new System.Drawing.Point(75, 369);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(344, 28);
            this.label10.TabIndex = 6;
            this.label10.Text = "Başlangıç Tarihi                 Bitiş Tarihi";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.SteelBlue;
            this.label7.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(3, 308);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(201, 25);
            this.label7.TabIndex = 2;
            this.label7.Text = "Durumu Güncelleyiniz:";
            // 
            // dgvGorevler
            // 
            this.dgvGorevler.AutoGenerateColumns = false;
            this.dgvGorevler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGorevler.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.gorevIDDataGridViewTextBoxColumn,
            this.gorevAdiDataGridViewTextBoxColumn,
            this.aciklamaDataGridViewTextBoxColumn,
            this.atananKisiDataGridViewTextBoxColumn,
            this.sonTarihDataGridViewTextBoxColumn,
            this.durumDataGridViewTextBoxColumn});
            this.dgvGorevler.DataSource = this.gorevlerBindingSource2;
            this.dgvGorevler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvGorevler.Location = new System.Drawing.Point(642, 130);
            this.dgvGorevler.Name = "dgvGorevler";
            this.dgvGorevler.RowHeadersWidth = 62;
            this.dgvGorevler.RowTemplate.Height = 28;
            this.dgvGorevler.Size = new System.Drawing.Size(907, 589);
            this.dgvGorevler.TabIndex = 2;
            // 
            // gorevIDDataGridViewTextBoxColumn
            // 
            this.gorevIDDataGridViewTextBoxColumn.DataPropertyName = "gorevID";
            this.gorevIDDataGridViewTextBoxColumn.HeaderText = "gorevID";
            this.gorevIDDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.gorevIDDataGridViewTextBoxColumn.Name = "gorevIDDataGridViewTextBoxColumn";
            this.gorevIDDataGridViewTextBoxColumn.ReadOnly = true;
            this.gorevIDDataGridViewTextBoxColumn.Width = 150;
            // 
            // gorevAdiDataGridViewTextBoxColumn
            // 
            this.gorevAdiDataGridViewTextBoxColumn.DataPropertyName = "gorevAdi";
            this.gorevAdiDataGridViewTextBoxColumn.HeaderText = "gorevAdi";
            this.gorevAdiDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.gorevAdiDataGridViewTextBoxColumn.Name = "gorevAdiDataGridViewTextBoxColumn";
            this.gorevAdiDataGridViewTextBoxColumn.Width = 150;
            // 
            // aciklamaDataGridViewTextBoxColumn
            // 
            this.aciklamaDataGridViewTextBoxColumn.DataPropertyName = "aciklama";
            this.aciklamaDataGridViewTextBoxColumn.HeaderText = "aciklama";
            this.aciklamaDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.aciklamaDataGridViewTextBoxColumn.Name = "aciklamaDataGridViewTextBoxColumn";
            this.aciklamaDataGridViewTextBoxColumn.Width = 150;
            // 
            // atananKisiDataGridViewTextBoxColumn
            // 
            this.atananKisiDataGridViewTextBoxColumn.DataPropertyName = "atananKisi";
            this.atananKisiDataGridViewTextBoxColumn.HeaderText = "atananKisi";
            this.atananKisiDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.atananKisiDataGridViewTextBoxColumn.Name = "atananKisiDataGridViewTextBoxColumn";
            this.atananKisiDataGridViewTextBoxColumn.Width = 150;
            // 
            // sonTarihDataGridViewTextBoxColumn
            // 
            this.sonTarihDataGridViewTextBoxColumn.DataPropertyName = "sonTarih";
            this.sonTarihDataGridViewTextBoxColumn.HeaderText = "sonTarih";
            this.sonTarihDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.sonTarihDataGridViewTextBoxColumn.Name = "sonTarihDataGridViewTextBoxColumn";
            this.sonTarihDataGridViewTextBoxColumn.Width = 150;
            // 
            // durumDataGridViewTextBoxColumn
            // 
            this.durumDataGridViewTextBoxColumn.DataPropertyName = "durum";
            this.durumDataGridViewTextBoxColumn.HeaderText = "durum";
            this.durumDataGridViewTextBoxColumn.MinimumWidth = 8;
            this.durumDataGridViewTextBoxColumn.Name = "durumDataGridViewTextBoxColumn";
            this.durumDataGridViewTextBoxColumn.Width = 150;
            // 
            // gorevlerBindingSource2
            // 
            this.gorevlerBindingSource2.DataMember = "Gorevler";
            this.gorevlerBindingSource2.DataSource = this.stajProjeDBDataSetBindingSource;
            // 
            // gorevlerTableAdapter2
            // 
            this.gorevlerTableAdapter2.ClearBeforeFill = true;
            // 
            // GorevTakipModulu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1549, 719);
            this.Controls.Add(this.dgvGorevler);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "GorevTakipModulu";
            this.Text = "GorevTakipModulu";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.GorevTakipModulu_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.stajProjeDBDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stajProjeDBDataSetBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stajProjeDBDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gorevlerBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gorevlerBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stajProjeDBDataSet2)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGorevler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gorevlerBindingSource2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private StajProjeDBDataSet stajProjeDBDataSet;
        private System.Windows.Forms.BindingSource stajProjeDBDataSetBindingSource;
        private StajProjeDBDataSet1 stajProjeDBDataSet1;
        private System.Windows.Forms.BindingSource gorevlerBindingSource;
        private StajProjeDBDataSet1TableAdapters.GorevlerTableAdapter gorevlerTableAdapter;
        private System.Windows.Forms.Button btnSil;
        private StajProjeDBDataSet2 stajProjeDBDataSet2;
        private System.Windows.Forms.BindingSource gorevlerBindingSource1;
        private StajProjeDBDataSet2TableAdapters.GorevlerTableAdapter gorevlerTableAdapter1;
        private System.Windows.Forms.DateTimePicker dtpSonTarih;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnFiltrele;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.TextBox txtGorevAdi;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtAciklama;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtAtananKisi;
        private System.Windows.Forms.DateTimePicker dtpBaslangic;
        private System.Windows.Forms.DateTimePicker dtpBitis;
        private System.Windows.Forms.Button btnDurumGuncelle;
        private System.Windows.Forms.ComboBox cmbDurumDegistir;
        private System.Windows.Forms.Button btnGrafik;
        private System.Windows.Forms.Button btnGeriTusu;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DataGridView dgvGorevler;
        private System.Windows.Forms.BindingSource gorevlerBindingSource2;
        private StajProjeDBDataSetTableAdapters.GorevlerTableAdapter gorevlerTableAdapter2;
        private System.Windows.Forms.DataGridViewTextBoxColumn gorevIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn gorevAdiDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn aciklamaDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn atananKisiDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn sonTarihDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn durumDataGridViewTextBoxColumn;
    }
}