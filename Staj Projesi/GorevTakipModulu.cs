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

namespace Staj_Projesi
{
    public partial class GorevTakipModulu : Form
    {
        string connectionString= "Server=DESKTOP-NE6PH93\\SQLEXPRESS;Database=StajProjeDB;Trusted_Connection=True;"; 
        public GorevTakipModulu()
        {
            InitializeComponent();
            VerileriGetir();
            dgvGorevler.RowPrePaint += dgvGorevler_RowPrePaint;
            dgvGorevler.SelectionChanged += dgvGorevler_SelectionChanged;
            dgvGorevler.DataBindingComplete += dgvGorevler_DataBindingComplete;
        }

        //verileri getir
        private void VerileriGetir()
        {
            using(SqlConnection conn= new SqlConnection(connectionString))
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter("select*from Gorevler", conn);
                DataTable dt=new DataTable();
                da.Fill(dt);
                dgvGorevler.DataSource = dt;
            }

            foreach (DataGridViewColumn c in dgvGorevler.Columns)
            {
                if(string.Equals(c.DataPropertyName,"gorevID", StringComparison.OrdinalIgnoreCase))
                {
                    c.Name = "gorevID";
                    break;
                }
            }
        }
        
        //sütunların genişlikleri
        private void dgvGorevler_DataBindingComplete(object sender,DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvGorevler.Columns["gorevAdi"] != null)
                dgvGorevler.Columns["gorevAdi"].Width = 200;

            if (dgvGorevler.Columns["aciklama"] != null)
                dgvGorevler.Columns["aciklama"].Width = 300;

            if (dgvGorevler.Columns["atananKisi"] != null)
                dgvGorevler.Columns["atananKisi"].Width = 150;

            if (dgvGorevler.Columns["sonTarih"] != null)
                dgvGorevler.Columns["sonTarih"].Width = 120;

            if (dgvGorevler.Columns["durum"] != null)
                dgvGorevler.Columns["durum"].Width = 120;
        }
        
        //görevlerin renklendirilmesi
        private void dgvGorevler_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            var row = dgvGorevler.Rows[e.RowIndex];
            if (row == null) return;

            // Hücreyi güvenli şekilde al
            object val = null;
            if (row.Cells.Count > 0)
            {
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.OwningColumn.DataPropertyName.Equals("Durum", StringComparison.OrdinalIgnoreCase) ||
                        cell.OwningColumn.Name.Equals("Durum", StringComparison.OrdinalIgnoreCase))
                    {
                        val = cell.Value;
                        break;
                    }
                }
            }

            if (val == null || val == DBNull.Value) return;

            string durumText = "";
            if (val is bool)
                durumText = (bool)val ? "Tamamlandı" : "Yapılacak";
            else
                durumText = val.ToString();

            // Satır renklendirme
            switch (durumText)
            {
                case "Yapılacak":
                    row.DefaultCellStyle.BackColor = Color.LightBlue;
                    break;
                case "Devam Ediyor":
                    row.DefaultCellStyle.BackColor = Color.LightGoldenrodYellow;
                    break;
                case "Tamamlandı":
                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                    break;
                default:
                    row.DefaultCellStyle.BackColor = Color.White;
                    break;
            }
        }

        //görev ekle
        private void btnEkle_Click(object sender, EventArgs e)
        {
            using(SqlConnection conn=new SqlConnection(connectionString))
            {
                string query="insert into Gorevler(gorevAdi,aciklama,atananKisi,sonTarih,durum) values (@ad,@aciklama,@kisi,@tarih,@durum)";
                SqlCommand cmd =new SqlCommand(query, conn);    
                cmd.Parameters.AddWithValue("@ad", txtGorevAdi.Text);
                cmd.Parameters.AddWithValue("@aciklama", txtAciklama.Text);
                cmd.Parameters.AddWithValue("@kisi",txtAtananKisi.Text);
                cmd.Parameters.AddWithValue("@tarih", dtpSonTarih.Value);
                cmd.Parameters.AddWithValue("@durum", "Yapılacak");

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
            VerileriGetir();
        }

        //görevleri sil
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvGorevler.CurrentRow == null)
                return;
            int id = Convert.ToInt32(dgvGorevler.CurrentRow.Cells["gorevID"].Value);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {

                string query = "delete from Gorevler where gorevID=@id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
            VerileriGetir();
        }

        //başlangıç tarihi ve bitiş tarihi aralığına göre filtrele
        private void btnFiltrele_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "select*from Gorevler where sonTarih>=@bas and sonTarih<@bit";
                SqlCommand cmd=new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@bas",dtpBaslangic.Value.Date);

                //bitişi bir gün ileri aldık (23:59:59'a kadar dahil olsun)
                cmd.Parameters.AddWithValue("@bit", dtpBitis.Value.Date.AddDays(1));
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvGorevler.DataSource = dt;
            }
        }

        //yapılacak, devam ediyor, tamamlandı güncellemeleri
        private void btnDurumGuncelle_Click(object sender, EventArgs e)
        {
            if(dgvGorevler.CurrentRow==null)
            {
                MessageBox.Show("Güncellenecek görevi seçin!");
                return;
            }

            if(cmbDurumDegistir.SelectedItem==null)
            {
                MessageBox.Show("Bir durum seçin!");
                return;
            }

            string yeniDurum=cmbDurumDegistir.SelectedItem.ToString();
            int id = Convert.ToInt32(dgvGorevler.CurrentRow.Cells["gorevID"].Value);

            using(SqlConnection conn=new SqlConnection(connectionString))
            {
                string query = "update Gorevler set durum=@durum where gorevID=@id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@durum", yeniDurum);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
            VerileriGetir();
        }

        private void dgvGorevler_SelectionChanged(object sender, EventArgs e)
        { 
            if(dgvGorevler.CurrentRow==null)
            {
                return;
            }

            object val = null;

            foreach (DataGridViewCell cell in dgvGorevler.CurrentRow.Cells)
            {
                if (cell.OwningColumn.DataPropertyName.Equals("durum", StringComparison.OrdinalIgnoreCase))
                {
                    val = cell.Value;
                    break;
                }
            }

            if (val != null && val != DBNull.Value)
            {
                string durumText = val.ToString();
                //comboBox'ta bu değeri seçili yap
                if (cmbDurumDegistir.Items.Contains(durumText))
                {
                    cmbDurumDegistir.SelectedItem = durumText;
                }
                else
                {
                    cmbDurumDegistir.SelectedItem = -1;//varsa ama listede yoksa boş yap
                }
            }

            foreach (DataGridViewRow row in dgvGorevler.Rows)
            {
                row.DefaultCellStyle.Font = new Font(dgvGorevler.Font, FontStyle.Regular);
            }

            if(dgvGorevler.CurrentRow!=null)
            {
                dgvGorevler.CurrentRow.DefaultCellStyle.BackColor = Color.LightCoral;
                dgvGorevler.CurrentRow.DefaultCellStyle.Font = new Font(dgvGorevler.Font, FontStyle.Bold);
            }
        }

        private void btnGrafik_Click(object sender, EventArgs e)
        {
            FrmGrafikler frm = new FrmGrafikler();
            frm.Show();
        }

        private void btnGeriTusu_Click(object sender, EventArgs e)
        {
            AnaSayfa ana = new AnaSayfa();
            ana.Show();
            this.Hide();
        }

        private void GorevTakipModulu_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'stajProjeDBDataSet.Gorevler' table. You can move, or remove it, as needed.
            this.gorevlerTableAdapter2.Fill(this.stajProjeDBDataSet.Gorevler);

        }
    }
}
