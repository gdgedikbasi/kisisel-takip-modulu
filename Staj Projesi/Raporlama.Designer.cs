namespace Staj_Projesi
{
    partial class Raporlama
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnGeriTusu = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.chartGunlukGorev = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panel3 = new System.Windows.Forms.Panel();
            this.chartGorevYuzde = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblToplamHarcama = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartGunlukGorev)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartGorevYuzde)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.SteelBlue;
            this.panel1.Controls.Add(this.btnGeriTusu);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1547, 138);
            this.panel1.TabIndex = 0;
            // 
            // btnGeriTusu
            // 
            this.btnGeriTusu.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGeriTusu.ForeColor = System.Drawing.Color.SteelBlue;
            this.btnGeriTusu.Location = new System.Drawing.Point(17, 88);
            this.btnGeriTusu.Name = "btnGeriTusu";
            this.btnGeriTusu.Size = new System.Drawing.Size(55, 50);
            this.btnGeriTusu.TabIndex = 1;
            this.btnGeriTusu.Text = "⭠";
            this.btnGeriTusu.UseVisualStyleBackColor = true;
            this.btnGeriTusu.Click += new System.EventHandler(this.btnGeriTusu_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(12, 50);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(218, 28);
            this.label2.TabIndex = 1;
            this.label2.Text = "Özet Paneli/Raporlama";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(3, 2);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(253, 48);
            this.label1.TabIndex = 1;
            this.label1.Text = "Duygu\'s Şirket";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(100, 50);
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.chartGunlukGorev);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.Location = new System.Drawing.Point(0, 138);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(578, 558);
            this.panel2.TabIndex = 1;
            // 
            // chartGunlukGorev
            // 
            chartArea1.Name = "ChartArea1";
            this.chartGunlukGorev.ChartAreas.Add(chartArea1);
            this.chartGunlukGorev.Dock = System.Windows.Forms.DockStyle.Fill;
            legend1.Name = "Legend1";
            this.chartGunlukGorev.Legends.Add(legend1);
            this.chartGunlukGorev.Location = new System.Drawing.Point(0, 0);
            this.chartGunlukGorev.Name = "chartGunlukGorev";
            this.chartGunlukGorev.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Pastel;
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            series1.XValueMember = "Günler";
            series1.YValueMembers = "Görev Sayısı";
            this.chartGunlukGorev.Series.Add(series1);
            this.chartGunlukGorev.Size = new System.Drawing.Size(578, 558);
            this.chartGunlukGorev.TabIndex = 0;
            this.chartGunlukGorev.Text = "chart1";
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.chartGorevYuzde);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel3.Location = new System.Drawing.Point(945, 138);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(602, 558);
            this.panel3.TabIndex = 2;
            // 
            // chartGorevYuzde
            // 
            chartArea2.Name = "ChartArea1";
            this.chartGorevYuzde.ChartAreas.Add(chartArea2);
            this.chartGorevYuzde.Dock = System.Windows.Forms.DockStyle.Fill;
            legend2.Name = "Legend1";
            this.chartGorevYuzde.Legends.Add(legend2);
            this.chartGorevYuzde.Location = new System.Drawing.Point(0, 0);
            this.chartGorevYuzde.Name = "chartGorevYuzde";
            this.chartGorevYuzde.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Pastel;
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chartGorevYuzde.Series.Add(series2);
            this.chartGorevYuzde.Size = new System.Drawing.Size(602, 558);
            this.chartGorevYuzde.TabIndex = 0;
            this.chartGorevYuzde.Text = "chart1";
            // 
            // lblToplamHarcama
            // 
            this.lblToplamHarcama.AutoSize = true;
            this.lblToplamHarcama.BackColor = System.Drawing.Color.Transparent;
            this.lblToplamHarcama.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblToplamHarcama.ForeColor = System.Drawing.Color.White;
            this.lblToplamHarcama.Location = new System.Drawing.Point(584, 141);
            this.lblToplamHarcama.Name = "lblToplamHarcama";
            this.lblToplamHarcama.Size = new System.Drawing.Size(0, 32);
            this.lblToplamHarcama.TabIndex = 3;
            // 
            // Raporlama
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SteelBlue;
            this.ClientSize = new System.Drawing.Size(1547, 696);
            this.Controls.Add(this.lblToplamHarcama);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "Raporlama";
            this.Text = "Raporlama";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Raporlama_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartGunlukGorev)).EndInit();
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartGorevYuzde)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnGeriTusu;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartGunlukGorev;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartGorevYuzde;
        private System.Windows.Forms.Label lblToplamHarcama;
    }
}