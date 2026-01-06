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


namespace KutuphaneOtomasyonu
{
    public partial class FormEmanet : Form
    {
        public FormEmanet()
        {
            InitializeComponent();
        }

        private async void FormEmanet_Load(object sender, EventArgs e)
        {
            try
            {
                // ÜYELERİ ÇEKİYORUZ
                var uyeVeri = await VeritabaniAyarlari.istemci.GetAsync("Uyeler/");

                // Veriyi bir "Sözlük" (Dictionary) yapısına çeviriyoruz
                var uyeler = uyeVeri.ResultAs<Dictionary<string, Modeller.Uye>>();

                cmbUyeSec.Items.Clear();
                foreach (var item in uyeler)
                {
                    // ComboBox'a "Ad Soyad" ekliyoruz
                    cmbUyeSec.Items.Add(item.Value.Ad + " " + item.Value.Soyad);
                }
                // KİTAPLARI ÇEKİYORUZ
                var kitapVeri = await VeritabaniAyarlari.istemci.GetAsync("Kitaplar/");
                var kitaplar = kitapVeri.ResultAs<Dictionary<string, Modeller.Kitap>>();

                cmbKitapSec.Items.Clear();
                foreach (var item in kitaplar)
                {
                    // ComboBox'a "Kitap Adı" ekliyoruz
                    cmbKitapSec.Items.Add(item.Value.KitapAdi);
                }
                // 3. TARİHLERİ AYARLIYORUZ
                dtpVerilis.Value = DateTime.Now;
                dtpIade.Value = DateTime.Now.AddDays(15);
            }
            catch (Exception)
            {

            }
        }

        private async void btnEmanetVer_Click(object sender, EventArgs e)
        {
            // 1. Kontrol: Seçim yapılmış mı?
            if (cmbUyeSec.SelectedIndex == -1 || cmbKitapSec.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen hem üye hem de kitap seçiniz!", "Uyarı");
                return;
            }

            // 2. Yeni Emanet Nesnesi Oluşturma
            Modeller.Emanet yeniEmanet = new Modeller.Emanet()
            {
                UyeId = cmbUyeSec.SelectedItem.ToString(),
                KitapId = cmbKitapSec.SelectedItem.ToString(),
                VerilisTarihi = dtpVerilis.Value,
                IadeTarihi = dtpIade.Value
            };

            try
            {
                await VeritabaniAyarlari.istemci.SetAsync("Emanetler/" + yeniEmanet.Id, yeniEmanet);
                MessageBox.Show("Kitap başarıyla ödünç verildi!", "Bilgi");

                // Formu temizle
                cmbUyeSec.SelectedIndex = -1;
                cmbKitapSec.SelectedIndex = -1;
            }
            catch (Exception ex) 
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Listeyi temizle
                lstEmanetler.Items.Clear();

                // 2. Firebase'den "Emanetler" klasörünü çek
                var veri = await VeritabaniAyarlari.istemci.GetAsync("Emanetler/");

                if (veri.Body == "null")
                {
                    MessageBox.Show("Şu an ödünç verilmiş hiç kitap yok.");
                    return;
                }

                // 3. Verileri sözlük yapısına çevir
                var emanetler = veri.ResultAs<Dictionary<string, Modeller.Emanet>>();

                // 4. Listeye ekleme yap (Burada biraz düzenleme yapacağız)
                foreach (var item in emanetler)
                {
                    Modeller.Emanet em = item.Value;

                    // Tarihi daha güzel görünmesi için formatlıyoruz (Kısa tarih: dd.MM.yyyy)
                    string iadeTarihi = em.IadeTarihi.ToShortDateString();

                    // Listeye ekle: "Üye Adı - Kitap Adı (İade: 01.01.2024)"
                    lstEmanetler.Items.Add($"{em.UyeId} | {em.KitapId} | İade: {iadeTarihi}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Emanetler listelenirken hata oluştu: " + ex.Message);
            }
        }

        private void btnKapatEkrani_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void btnEmanetSil_Click(object sender, EventArgs e)
        {
            if (lstEmanetler.SelectedIndex == -1) return;

            DialogResult onay = MessageBox.Show("Bu emanet kaydını silmek istiyor musunuz?", "Onay", MessageBoxButtons.YesNo);
            if (onay == DialogResult.Yes)
            {
                string seciliSatir = lstEmanetler.SelectedItem.ToString();
                var veri = await VeritabaniAyarlari.istemci.GetAsync("Emanetler/");
                var emanetler = veri.ResultAs<Dictionary<string, Modeller.Emanet>>();

                foreach (var item in emanetler)
                {
                    Modeller.Emanet em = item.Value;

                    if (seciliSatir.Contains(em.UyeId) && seciliSatir.Contains(em.KitapId))
                    {
                       
                        await VeritabaniAyarlari.VeriSil(em);

                        MessageBox.Show("Seçilen emanet kaydı başarıyla silindi.");
                        break;
                    }
                }
                EmanetleriGetir();
            }
        }
        private async void EmanetleriGetir()
        {
            try
            {
                lstEmanetler.Items.Clear();

                var veri = await VeritabaniAyarlari.istemci.GetAsync("Emanetler/");
                
                var emanetler = veri.ResultAs<Dictionary<string, Modeller.Emanet>>();

                lstEmanetler.Items.Clear();
                if (emanetler != null)
                {
                    foreach (var item in emanetler)
                    {
                        lstEmanetler.Items.Add(item.Value.ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme hatası: " + ex.Message);
            }
        }
    }
}
