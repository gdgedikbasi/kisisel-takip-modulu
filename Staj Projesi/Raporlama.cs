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
    public partial class Raporlama : Form
    {
        string connectionString = "Server=DESKTOP-NE6PH93\\SQLEXPRESS;Database=StajProjeDB;Trusted_Connection=True;";
        public Raporlama()
        {
            InitializeComponent();
        }

        private void btnGeriTusu_Click(object sender, EventArgs e)
        {
            Raporlama rapor=new Raporlama();
            rapor.Show();
            this.Hide();
        }

        private void Raporlama_Load(object sender, EventArgs e)
        {
            ToplamHarcamaGetir();
            GunlukGorevHarcama();
            GorevTamamlamaGrafik();
            GrafikBaslikEkle();
        }

        //toplam harcama: ₺
        private void ToplamHarcamaGetir()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("select isnull(sum(tutar),0) from Harcamalar",conn);
                decimal toplam = (decimal)cmd.ExecuteScalar();

                lblToplamHarcama.Text = $"Toplam Harcama: {toplam:N2}₺";
                lblToplamHarcama.Font = new Font("Segoe UI",14,FontStyle.Bold);
                lblToplamHarcama.AutoSize = true;

                lblToplamHarcama.Left = (this.ClientSize.Width - lblToplamHarcama.Width) / 2;
                lblToplamHarcama.Top = 80;
                lblToplamHarcama.Anchor= AnchorStyles.Top;
            }
        }

        //günlük görev harcama (sütun grafik)
        private void GunlukGorevHarcama()
        {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Tamamlanan sayısı
                    SqlCommand cmd1 = new SqlCommand("SELECT COUNT(*) FROM Gorevler WHERE durum = 'Tamamlandı'", conn);
                    int tamamlanan = (int)cmd1.ExecuteScalar();

                    // Tamamlanmayan (yapılacak + devam ediyor)
                    SqlCommand cmd2 = new SqlCommand("SELECT COUNT(*) FROM Gorevler WHERE durum <> 'Tamamlandı'", conn);
                    int tamamlanmayan = (int)cmd2.ExecuteScalar();

                    int toplam = tamamlanan + tamamlanmayan;

                    chartGunlukGorev.Series.Clear();
                    Series series = new Series("Görevler");
                    series.ChartType = SeriesChartType.Column;

                    if (toplam > 0)
                    {
                        double yuzdeTamamlanan = (tamamlanan * 100.0) / toplam;
                        double yuzdeTamamlanmayan = (tamamlanmayan * 100.0) / toplam;

                        series.Points.AddXY("Tamamlanan", yuzdeTamamlanan);
                        series.Points.AddXY("Tamamlanmayan", yuzdeTamamlanmayan);
                    }

                    chartGunlukGorev.Series.Add(series);
            }
        }

        //Görev tamamlama oranı (pasta grafik)
        private void GorevTamamlamaGrafik()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand cmd1 = new SqlCommand("SELECT COUNT(*) FROM Gorevler WHERE LTRIM(RTRIM(durum))='Tamamlandı'", conn);
                int tamamlanan = (int)cmd1.ExecuteScalar();

                SqlCommand cmd2 = new SqlCommand("SELECT COUNT(*) FROM Gorevler WHERE LTRIM(RTRIM(durum)) IN ('Yapılacak','Devam Ediyor')", conn);
                int tamamlanmayan = (int)cmd2.ExecuteScalar();

                MessageBox.Show($"Tamamlanan: {tamamlanan}, Tamamlanmayan: {tamamlanmayan}");

                chartGorevYuzde.Series.Clear();
                Series seri = new Series("GörevDurum");
                seri.ChartType = SeriesChartType.Pie;

                if (tamamlanan > 0) seri.Points.AddXY("Tamamlanan", tamamlanan);
                if (tamamlanmayan > 0) seri.Points.AddXY("Tamamlanmayan", tamamlanmayan);

                chartGorevYuzde.Series.Add(seri);
            }
        }

        private void GrafikBaslikEkle()
        {
            //pasta grafik başlığı 
            chartGorevYuzde.Titles.Clear();

            Title baslik = new Title();
            baslik.Text = "Görev Tamamlama Oranları";
            baslik.Font=new Font("Segoe UI",14,FontStyle.Bold);
            baslik.ForeColor = Color.SteelBlue;
            baslik.Alignment= ContentAlignment.MiddleCenter;
            baslik.Docking = Docking.Top;
            chartGorevYuzde.Titles.Add(baslik);

            //sütun grafik başlığı
            chartGunlukGorev.Titles.Clear();

            Title baslik2=new Title();
            baslik2.Text = "Tamamlanan ve Tamamlanmayan Görevlerin Yüzdesel Dağılımı";
            baslik2.Font=new Font("Segoe UI",10,FontStyle.Bold);
            baslik2.ForeColor= Color.SteelBlue;
            baslik2.Alignment= ContentAlignment.MiddleCenter;   
            baslik2.Docking = Docking.Top;
            chartGunlukGorev.Titles.Add(baslik2);
        }
    }
}
