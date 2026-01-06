using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FireSharp.Interfaces;
using FireSharp.Response;
using KutuphaneOtomasyonu.Modeller;

namespace KutuphaneOtomasyonu
{

    public partial class FormUye : Form
    {
        IFirebaseClient client;
        public FormUye()
        {
            InitializeComponent();
        }

        private async void btnUyeKaydet_Click(object sender, EventArgs e)
        {
           
            Modeller.Uye yeniUye = new Modeller.Uye()
            {
                Ad = txtUyeAd.Text,
                Soyad = txtUyeSoyad.Text,
                Telefon = txtUyeTelefon.Text,
            };

            try
            {
                
                var cevap = await VeritabaniAyarlari.istemci.SetAsync("Uyeler/" + yeniUye.Id, yeniUye);
                MessageBox.Show($"{yeniUye.Ad} {yeniUye.Soyad} isimli üye kaydedildi!");

                
                txtUyeAd.Clear(); txtUyeSoyad.Clear(); txtUyeTelefon.Clear();
            }
            catch(Exception ex)
            {
                MessageBox.Show("Hata: "+ ex.Message);
            }
        }

        private void btnKapatEkrani_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void btnListeyiYenile_Click(object sender, EventArgs e)
        {
            if (VeritabaniAyarlari.istemci == null)
            {
                MessageBox.Show("Firebase bağlantısı kurulamadı. Lütfen internetinizi kontrol edin.");
                return;
            }

            try
            {
               
                lstUyeler.Items.Clear();

                
                var veri = await VeritabaniAyarlari.istemci.GetAsync("Uyeler/");

                
                if (veri.Body == "null")
                {
                    MessageBox.Show("Sistemde henüz kayıtlı üye yok.");
                    return;
                }

                // Gelen veriyi "Uye" modeline uygun bir sözlüğe (Dictionary) çevir
                var uyeler = veri.ResultAs<System.Collections.Generic.Dictionary<string, Modeller.Uye>>();

                // Her bir üyeyi tek tek listeye yazdır
                foreach (var item in uyeler)
                {
                    // Ekranda görünecek format: "Ad Soyad - Telefon"
                    lstUyeler.Items.Add(item.Value.Ad + " " + item.Value.Soyad + " | Tel: " + item.Value.Telefon);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme yapılırken bir hata oluştu: " + ex.Message);
            }
        }

        private void FormUye_Load(object sender, EventArgs e)
        {
            // Eğer ana bağlantı henüz kurulmadıysa kuruyoruz
            if (VeritabaniAyarlari.istemci == null)
            {
                VeritabaniAyarlari.istemci = new FireSharp.FirebaseClient(VeritabaniAyarlari.yapilandirma);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private async void btnUyeSil_Click(object sender, EventArgs e)
        {
            if (lstUyeler.SelectedIndex == -1) return;

            DialogResult onay = MessageBox.Show("Bu üyeyi silmek istiyor musunuz?", "Onay", MessageBoxButtons.YesNo);
            if (onay == DialogResult.Yes)
            {
                try
                {
                    string seciliSatir = lstUyeler.SelectedItem.ToString();
                    var veri = await VeritabaniAyarlari.istemci.GetAsync("Uyeler/");
                    var uyeler = veri.ResultAs<Dictionary<string, Modeller.Uye>>();

                    foreach (var item in uyeler)
                    {
                        
                        Modeller.Uye u = item.Value;

                        
                        if (seciliSatir.Contains(u.Ad) && seciliSatir.Contains(u.Soyad))
                        {
                            
                            await VeritabaniAyarlari.VeriSil(u);

                            MessageBox.Show("Üye başarıyla silindi.");
                            break; 
                        }
                    }

                    
                    UyeleriGetir();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        
        
        }
            private async void UyeleriGetir()
        {
            try
            {
                
                lstUyeler.Items.Clear();

               
                var veri = await VeritabaniAyarlari.istemci.GetAsync("Uyeler/");

                
                var uyeler = veri.ResultAs<Dictionary<string, Modeller.Uye>>();

                
                if (uyeler != null)
                {
                    foreach (var item in uyeler)
                    {
                        // Çok Biçimlilik: ToString() sayesinde sadece Ad-Soyad görünür.
                        lstUyeler.Items.Add(item.Value);
                    }
                }
            }
            catch (Exception ex)
            {
                // Bir hata oluşursa (internet vb.) kullanıcıyı bilgilendirir.
                MessageBox.Show("Üye listesi güncellenirken bir hata oluştu: " + ex.Message, "Sistem Hatası");
            }
        }
    }
}
