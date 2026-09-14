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
using System.Text.RegularExpressions;

namespace Staj_Projesi
{
    public partial class KullaniciGirisSayfasi : Form
    {
        string connectionString = "Server=DESKTOP-NE6PH93\\SQLEXPRESS;Database=StajProjeDB;Trusted_Connection=True;";
        public KullaniciGirisSayfasi()
        {
            InitializeComponent();

            // Tüm textboxlara Caps Lock kontrolü için event ekle
            txtGirisSifre.KeyDown += TextBox_KeyDown;
            txtGirisKullaniciAdi.KeyDown += TextBox_KeyDown;

            txtKayitSifre.KeyDown += TextBox_KeyDown;
            txtKayitSifreTekrar.KeyDown += TextBox_KeyDown;
            txtKayitKullaniciAdi.KeyDown += TextBox_KeyDown;

            // Enter tuşu ile giriş/kayıt
            txtGirisSifre.KeyDown += TxtGiris_KeyDown;
            txtGirisKullaniciAdi.KeyDown += TxtGiris_KeyDown;

            txtKayitSifre.KeyDown += TxtKayit_KeyDown;
            txtKayitSifreTekrar.KeyDown += TxtKayit_KeyDown;
            txtKayitKullaniciAdi.KeyDown += TxtKayit_KeyDown;

            // Form açıldığında Caps Lock durumunu kontrol et
            KontrolCapsLock();
        }

        // Her tuş basımında Caps Lock kontrol et
        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            KontrolCapsLock();
        }

        // Caps Lock kontrol methodu
        private void KontrolCapsLock()
        {
            bool capsAcik = Control.IsKeyLocked(Keys.CapsLock);

            // Giriş sekmesindeki label
            lblCapsUyariGiris.Visible = capsAcik;
            if (capsAcik)
                lblCapsUyariGiris.Text = "Caps Lock açık!";

            // Kayıt sekmesindeki label
            lblCapsUyariKayit.Visible = capsAcik;
            if (capsAcik)
                lblCapsUyariKayit.Text = "Caps Lock açık!";
        }

        // Enter tuşu ile Giriş Yap
        private void TxtGiris_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnGiris.PerformClick();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        // Enter tuşu ile Kayıt Ol
        private void TxtKayit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnKayit.PerformClick();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void KullaniciGirisSayfasi_Load(object sender, EventArgs e)
        {
            if (Control.IsKeyLocked(Keys.CapsLock))
            {
                lblCapsUyariGiris.Text = "Caps Lock açık!";
                lblCapsUyariGiris.Visible = true;
            }
            else
            {
                lblCapsUyariGiris.Visible = false;
            }
        }

        private void btnKayit_Click(object sender, EventArgs e)
        {
            string ad = txtAd.Text.Trim();
            string soyad = txtSoyad.Text.Trim();
            string kullaniciAdi = txtKayitKullaniciAdi.Text.Trim();
            string sifre = txtKayitSifre.Text.Trim();
            string sifreTekrar = txtKayitSifreTekrar.Text.Trim();

            // şifreler aynı mı?
            if (sifre != sifreTekrar)
            {
                MessageBox.Show("Şifreler aynı değil!");
                return;
            }

            // boş alan var mı?
            if (string.IsNullOrEmpty(ad) || string.IsNullOrEmpty(soyad) || string.IsNullOrEmpty(kullaniciAdi) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Boş alanları doldurun!");
                return;
            }

            // kullanıcı adı kontrol
            if (!Regex.IsMatch(kullaniciAdi, @"^[a-zA-Z0-9_]{5,20}$"))
            {
                MessageBox.Show("Kullanıcı adı en az 5 karakter olmalı ve sadece harf, rakam veya alt tire içerebilir!");
                return;
            }

            // şifre kontrol
            if (!Regex.IsMatch(sifre, @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{6,}$"))
            {
                MessageBox.Show("Şifre en az 6 karakter olmalı, en az 1 büyük harf, 1 küçük harf ve 1 rakam içermelidir!");
                return;
            }

            string connectionString = "Server=DESKTOP-NE6PH93\\SQLEXPRESS;Database=StajProjeDB;Trusted_Connection=True;";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // kullanıcı adı var mı?
                string checkUser = "SELECT COUNT(*) FROM Kullanicilar WHERE kullaniciAdi=@kullaniciAdi";
                SqlCommand cmdCheck = new SqlCommand(checkUser, conn);
                cmdCheck.Parameters.AddWithValue("@kullaniciAdi", kullaniciAdi);

                int count = (int)cmdCheck.ExecuteScalar();
                if (count > 0)
                {
                    MessageBox.Show("Bu kullanıcı adı zaten var!");
                    return;
                }

                string insertQuery = "INSERT INTO Kullanicilar(ad,soyad,kullaniciAdi,sifre) VALUES (@ad,@soyad,@kullaniciAdi,@sifre)";
                SqlCommand cmd = new SqlCommand(insertQuery, conn);
                cmd.Parameters.AddWithValue("@ad", ad);
                cmd.Parameters.AddWithValue("@soyad", soyad);
                cmd.Parameters.AddWithValue("@kullaniciAdi", kullaniciAdi);
                cmd.Parameters.AddWithValue("@sifre", sifre);

                int result = cmd.ExecuteNonQuery();
                if (result > 0)
                {
                    MessageBox.Show("Kayıt başarılı!");
                    // temizle
                    txtAd.Clear();
                    txtSoyad.Clear();
                    txtKayitKullaniciAdi.Clear();
                    txtKayitSifre.Clear();
                    txtKayitSifreTekrar.Clear();
                    return;
                }
                else
                {
                    MessageBox.Show("Kayıt başarısız!");
                    return;
                }
            }
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtGirisKullaniciAdi.Text.Trim();
            string sifre = txtGirisSifre.Text.Trim();

            //boş alan var mı?
            if (string.IsNullOrEmpty(kullaniciAdi) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Tüm alanları doldurun!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "select count (*) from Kullanicilar where kullaniciAdi=@kullaniciAdi and sifre=@sifre";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@kullaniciAdi", @kullaniciAdi);
                cmd.Parameters.AddWithValue("@sifre", sifre);

                int count = (int)cmd.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show("Giriş başarılı!");

                    AnaSayfa anaForm = new AnaSayfa();
                    anaForm.Show();

                    //form gizle
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Kayıt başarısız!Kullanıcı adı veya şifre hatalı!");
                }
            }
        }

        //giriş yap ve kayıt ol butonları enter'a tıklandığında da çalışabilmesi için
        private void KullaniciGirisSayfasi_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                //giriş alanı için
                if (txtGirisKullaniciAdi.Focused || txtGirisSifre.Focused)
                {
                    btnGiris.PerformClick();
                }
                //kayıt ol alanı için
                else if (txtKayitKullaniciAdi.Focused || txtKayitSifre.Focused || txtKayitSifreTekrar.Focused || txtAd.Focused || txtSoyad.Focused)
                {
                    btnKayit.PerformClick();
                }
            }
        }

        //link label
        private void lnkKayitOl_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            tabControl1.SelectedTab = tabKayit;
        }

        private void lnkGirisYap_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            tabControl1.SelectedTab = tabGiris;
        }


    }
}
