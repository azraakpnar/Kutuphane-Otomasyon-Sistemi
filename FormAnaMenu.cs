using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KutuphaneOtomasyonu
{

    

    public partial class FormAnaMenu : Form
    {
        

        public FormAnaMenu()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 kitapSayfasi = new Form1();
            kitapSayfasi.Show(); 
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FormUye uyeSayfasi = new FormUye();
            uyeSayfasi.Show(); 
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FormEmanet emanetSayfasi = new FormEmanet();
            emanetSayfasi.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            FormIstatistik ist = new FormIstatistik();
            ist.Show();
        }

        private void btnKapatEkrani_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void FormAnaMenu_Load(object sender, EventArgs e)
        {
            try
            {
                VeritabaniAyarlari.istemci = new FireSharp.FirebaseClient(VeritabaniAyarlari.yapilandirma);

                if (VeritabaniAyarlari.istemci != null)
                {
                    //MessageBox.Show("Firebase bağlantısı başarıyla kuruldu!", "Sistem Bilgisi");
                }
                else
                {
                    MessageBox.Show("Bağlantı başarısız oldu, lütfen ayarları kontrol edin.", "Hata");
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Bir hata oluştu: " + hata.Message, "Sistem Hatası");
            }
        }
    }
}
