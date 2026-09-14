using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Staj_Projesi
{
    public partial class HarcamaTakipModulu : Form
    {
        string connectionString = "Server=DESKTOP-NE6PH93\\SQLEXPRESS;Database=StajProjeDB;Trusted_Connection=True;";

        public HarcamaTakipModulu()
        {
            InitializeComponent();
            Listele();
            AylikToplamlariGoster();
            Temizle();
        }

        
        private void btnGeriTusu_Click(object sender, EventArgs e)
        {
            AnaSayfa ana = new AnaSayfa();
            ana.Show();
            this.Hide();
        }

        private void Listele()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "select id,kategori,tutar,aciklama,tarih from Harcamalar order by id" +
                        "";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridViewHarcamalar.DataSource = dt;//harcamaları gösteren datagridview

                    if (dataGridViewHarcamalar.Columns["id"] != null)
                    {
                        dataGridViewHarcamalar.Columns["id"].Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme hatası: " + ex.Message);
            }
        }

        private void AylikToplamlariGoster()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT FORMAT(tarih, 'MM/yyyy', 'tr-TR') AS Ay, 
                                    SUM(tutar) AS Toplam 
                                    FROM Harcamalar 
                                    GROUP BY FORMAT(tarih, 'MM/yyyy', 'tr-TR') 
                                    ORDER BY MIN(tarih) DESC";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridViewAylikToplam.DataSource = dt; //aylık toplamları gösteren datagridview
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Aylık toplam hatası: " + ex.Message);
            }
        }

        private void Temizle()
        {
            txtAciklama.Clear();
            txtTutar.Clear();
            cmbKategori.SelectedIndex = -1;
            dtpTarih.Value = DateTime.Now;

        }
        private void dataGridViewHarcamalar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridViewHarcamalar.CurrentRow != null)
            {
                cmbKategori.SelectedItem = dataGridViewHarcamalar.CurrentRow.Cells["kategori"].Value.ToString();
                txtTutar.Text = dataGridViewHarcamalar.CurrentRow.Cells["tutar"].Value.ToString();
                txtAciklama.Text = dataGridViewHarcamalar.CurrentRow.Cells["aciklama"].Value.ToString();
                dtpTarih.Value = Convert.ToDateTime(dataGridViewHarcamalar.CurrentRow.Cells["tarih"].Value);
            }
        }
        private void HarcamaTakipModulu_Load(object sender, EventArgs e)
        {
            cmbKategori.Items.AddRange(new string[]
            {
                "Yemek & Kafe", "Ulaşım & Servis", "Ofis & Malzeme",
                "Eğitim & Seminer", "Etkinlik & Sosyal", "Diğer"
            });

            Listele();
            AylikToplamlariGoster();
        }

        //ekleme butonu
        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "insert into Harcamalar (kategori,tutar,aciklama,tarih)" +
                        "values (@kategori,@tutar,@aciklama,@tarih)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@kategori", cmbKategori.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@tutar", Convert.ToDecimal(txtTutar.Text));
                    cmd.Parameters.AddWithValue("@aciklama", txtAciklama.Text);
                    cmd.Parameters.AddWithValue("@tarih", dtpTarih.Value);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Harcama başarıyla eklendi!");
                    conn.Close();

                    Listele();
                    AylikToplamlariGoster();
                    Temizle();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: "+ ex.Message);
            }
        }

        //sil butonu
        private void btnSil_Click(object sender, EventArgs e)
        {
            if(dataGridViewHarcamalar.CurrentRow!=null)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        int id = Convert.ToInt32(dataGridViewHarcamalar.CurrentRow.Cells[0].Value);
                        conn.Open();
                        string query = "delete from Harcamalar where id=@id";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                        conn.Close();

                        MessageBox.Show("Harcama silindi!");
                        Listele();
                        AylikToplamlariGoster();
                        Temizle();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Silinecek harcamayı seçiniz!");
            }
        }

        //listele butonu
        private void btnListele_Click(object sender, EventArgs e)
        {
            Listele();
            AylikToplamlariGoster();
        }

        //güncelle butonu
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dataGridViewHarcamalar.CurrentRow != null)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        int id = Convert.ToInt32(dataGridViewHarcamalar.CurrentRow.Cells[0].Value);
                        conn.Open();
                        string query = "update Harcamalar set kategori=@kategori, tutar=@tutar, aciklama=@aciklama, tarih=@tarih where id=@id";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@kategori", cmbKategori.Text);
                        cmd.Parameters.AddWithValue("@tutar", Convert.ToDecimal(txtTutar.Text));
                        cmd.Parameters.AddWithValue("@aciklama", txtAciklama.Text);
                        cmd.Parameters.AddWithValue("@tarih", dtpTarih.Value);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                        conn.Close();
                    }

                    MessageBox.Show("Harcamalar başarıyla güncellendi!");
                    Listele();
                    AylikToplamlariGoster();
                    Temizle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: "+ ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Güncellenecek kaydı seçiniz!");
            }
        }

        //grafikleri göster butonu
        private void btnGrafik_Click(object sender, EventArgs e)
        {
            FrmHarcamaGrafik frm = new FrmHarcamaGrafik();
            frm.ShowDialog();
        }
    }
}
