using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Staj_Projesi
{
    public partial class AnaSayfa : Form
    {
        public AnaSayfa()
        {
            InitializeComponent();
        }

        private void btnKisiselBilgiModulu_Click(object sender, EventArgs e)
        {
            //yeni form oluşturdum
            KisiselBilgiModulu frm = new KisiselBilgiModulu();

            //formu aç
            frm.Show();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            KullaniciGirisSayfasi girisFormu = new KullaniciGirisSayfasi();
            girisFormu.Show();

            //formu kapatmak için
            this.Close();
        }

        private void btnGorevTakipModulu_Click(object sender, EventArgs e)
        {
            GorevTakipModulu frm=new GorevTakipModulu();
            frm.Show();
        }

        private void btnHarcamaTakipModulu_Click(object sender, EventArgs e)
        {
            HarcamaTakipModulu frm = new HarcamaTakipModulu();
            frm.Show();
        }

        private void btnRaporlama_Click(object sender, EventArgs e)
        {
            Raporlama frm= new Raporlama(); 
            frm.Show();
        }

        private void AnaSayfa_Load(object sender, EventArgs e)
        {

        }
    }
}
