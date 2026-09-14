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
    public partial class FrmGrafikler : Form
    {
        string connectionString = "Server=DESKTOP-NE6PH93\\SQLEXPRESS;Database=StajProjeDB;Trusted_Connection=True;";
        public FrmGrafikler()
        {
            InitializeComponent();
        }

        private void FrmGrafikler_Load(object sender, EventArgs e)
        {
            //pasta başlık
            Title baslik = new Title();
            baslik.Text = "Görev Durumu (Pasta Grafik)";
            baslik.Font= new Font("Segoe UI",14,FontStyle.Bold);
            baslik.ForeColor= Color.White;
            baslik.Docking = Docking.Top;
            baslik.Alignment = ContentAlignment.MiddleCenter;

            chartPasta.Series.Clear();
            chartPasta.Titles.Clear();
            chartPasta.Titles.Add(baslik);

            //sütun başlık
            Title baslik2 = new Title();
            baslik2.Text = "Görev Durumu (Sütun Grafik)";
            baslik2.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            baslik2.ForeColor = Color.White;
            baslik2.Docking = Docking.Top;
            baslik2.Alignment = ContentAlignment.MiddleCenter;

            chartSutun.Series.Clear();
            chartSutun.Titles.Clear();
            chartSutun.Titles.Add(baslik2);

            //yeni seriler
            Series pasta= new Series();
            pasta.ChartType = SeriesChartType.Pie;

            Series sutun= new Series();
            sutun.Name = "durum";
            sutun.ChartType = SeriesChartType.Column;

            //veritabanından verileri çekmek için
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "select durum, count(*) as Sayisi from Gorevler group by durum";
                SqlCommand cmd= new SqlCommand(query, conn);
                SqlDataReader dr = cmd.ExecuteReader();
                
                while(dr.Read())
                {
                    string durum = dr["durum"].ToString();
                    int sayi = Convert.ToInt32(dr["Sayisi"]);

                    pasta.Points.AddXY(durum, sayi);
                    sutun.Points.AddXY(durum, sayi);
                }
            }

            chartPasta.Series.Add(pasta);
            chartSutun.Series.Add(sutun);

            //sütun grafikte eksen ayarları
            var area = chartSutun.ChartAreas[0];
            area.AxisX.IsMarginVisible = false;
            area.AxisX.Interval = 1;
        }

        private void btnGeriTusu_Click(object sender, EventArgs e)
        {
            GorevTakipModulu frm = new GorevTakipModulu();
            frm.ShowDialog();
            this.Hide();
        }
    }
}
