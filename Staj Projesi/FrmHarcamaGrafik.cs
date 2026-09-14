using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Staj_Projesi
{
    public partial class FrmHarcamaGrafik : Form
    {

        SqlConnection conn=new SqlConnection("Server=DESKTOP-NE6PH93\\SQLEXPRESS;Database=StajProjeDB;Trusted_Connection=True;");
        public FrmHarcamaGrafik()
        {
            InitializeComponent();
        }

        private void FrmHarcamaGrafik_Load(object sender, EventArgs e)
        {
            KategoriGrafik();
            AylikGrafik();
        }

        private void KategoriGrafik()
        {
            chartKategori.Series.Clear();
            chartKategori.Titles.Clear();

            // ChartArea 
            if (chartKategori.ChartAreas.Count == 0)
                chartKategori.ChartAreas.Add(new ChartArea("ChartArea1"));

            // Seri
            Series kategoriSeri = new Series("Harcamalar");
            kategoriSeri.ChartType = SeriesChartType.Pie;
            kategoriSeri.ChartArea = "ChartArea1";
            chartKategori.Series.Add(kategoriSeri);

            // Başlık 
            Title baslik = new Title();
            baslik.Text = "Kategorilere Göre Harcamalar";
            baslik.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            baslik.ForeColor = Color.DarkBlue;
            baslik.Alignment = ContentAlignment.TopCenter;
            chartKategori.Titles.Add(baslik);

            // Verileri çek
            conn.Open();
            SqlCommand komut = new SqlCommand("SELECT kategori, SUM(tutar) FROM Harcamalar GROUP BY kategori", conn);
            SqlDataReader dr = komut.ExecuteReader();

            while (dr.Read())
            {
                kategoriSeri.Points.AddXY(dr[0].ToString(), dr[1]);
            }
            conn.Close();
        }

        private void AylikGrafik()
        {
            chartAylik.Series.Clear();
            chartAylik.Titles.Clear();

            // ChartArea 
            if (chartAylik.ChartAreas.Count == 0)
                chartAylik.ChartAreas.Add(new ChartArea("ChartArea1"));

            // Seri 
            Series aylikSeri = new Series("Aylık Harcamalar");
            aylikSeri.ChartType = SeriesChartType.Column;
            aylikSeri.ChartArea = "ChartArea1";
            chartAylik.Series.Add(aylikSeri);

            // Başlık 
            Title baslik = new Title();
            baslik.Text = "Aylık Toplam Harcamalar";
            baslik.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            baslik.ForeColor = Color.DarkGreen;
            baslik.Alignment = ContentAlignment.TopCenter;
            chartAylik.Titles.Add(baslik);

            // Verileri çek
            conn.Open();
            SqlCommand komut = new SqlCommand(
                "SELECT FORMAT(tarih, 'yyyy-MM') AS Ay, SUM(tutar) " +
                "FROM Harcamalar " +
                "GROUP BY FORMAT(tarih, 'yyyy-MM') " +
                "ORDER BY Ay", conn);

            SqlDataReader dr = komut.ExecuteReader();

            while (dr.Read())
            {
                aylikSeri.Points.AddXY(dr[0].ToString(), dr[1]);
            }
            conn.Close();
        }

        private void btnGeriTusu_Click(object sender, EventArgs e)
        {
            HarcamaTakipModulu frm = new HarcamaTakipModulu();
            frm.ShowDialog();
            this.Hide();
        }
    }
}
