using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace Staj_Projesi
{
    public partial class KisiselBilgiModulu : Form
    {
        string connectionString = "Server=DESKTOP-NE6PH93\\SQLEXPRESS;Database=StajProjeDB;Trusted_Connection=True;";
        public KisiselBilgiModulu()
        {
            InitializeComponent();
            KisileriListele();
            Temizle();
            dataGridView1.CellClick += dataGridView1_CellClick;

        }

        private void Temizle()
        {
            txtAd.Clear();
            txtSoyad.Clear();
            txtEposta.Clear();
            txtTelefon.Clear();
        }
        private void KisileriListele() 
        {
            using(SqlConnection conn=new SqlConnection(connectionString))
            {
                string query = "SELECT*FROM Kisiler";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
                dataGridView1.Columns["id"].Visible = false;
            }
        }

        //dataGridView'den textBoxlara veri aktarma kodu
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                txtAd.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                txtSoyad.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
                txtTelefon.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
                txtEposta.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
            }
        }

        //ekle butonu
        private void btnEkle_Click(object sender, EventArgs e)
        {
            using(SqlConnection conn=new SqlConnection(connectionString)) 
            {
                string query = "insert into Kisiler(ad,soyad,telefon,eposta) values (@ad,@soyad,@telefon,@eposta)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ad", txtAd.Text);
                cmd.Parameters.AddWithValue("@soyad", txtSoyad.Text);
                cmd.Parameters.AddWithValue("@telefon", txtTelefon.Text);
                cmd.Parameters.AddWithValue("@eposta", txtEposta.Text);

                conn.Open();
                cmd.ExecuteNonQuery();  
                conn.Close();
            }

            MessageBox.Show("Kişi eklendi!");
            KisileriListele();
            Temizle();
        }    

        //listele butonu
        private void btnListele_Click(object sender, EventArgs e)
        {
            KisileriListele();
            Temizle();
        }


        //güncelle butonu
        private void btnGuncelle_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Guncellenecek kisiyi seciniz!");
                return;
            }

            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id"].Value);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "update Kisiler set ad=@ad, soyad=@soyad, telefon=@telefon, eposta=@eposta where id=@id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ad", txtAd.Text);
                cmd.Parameters.AddWithValue("@soyad", txtSoyad.Text);
                cmd.Parameters.AddWithValue("@telefon", txtTelefon.Text);
                cmd.Parameters.AddWithValue("@eposta", txtEposta.Text);
                cmd.Parameters.AddWithValue("@id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }

            MessageBox.Show("Kişi güncellendi!");
            KisileriListele();
            Temizle();
        }

        //sil butonu
        private void btnSil_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Silinecek kisiyi seciniz!");
                return;
            }

            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id"].Value);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "delete from Kisiler where id=@id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }

            MessageBox.Show("Kişi silindi!");
            KisileriListele();
            Temizle();
        }

        private void btnGeriTusu_Click(object sender, EventArgs e)
        {
            AnaSayfa ana = new AnaSayfa();
            ana.Show();
            this.Hide();
        }
    }
}
