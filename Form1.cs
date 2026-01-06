using KutuphaneOtomasyonu.Modeller;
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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            

            cmbTur.Items.Clear();
            cmbTur.Items.Add("Roman");
            cmbTur.Items.Add("Bilim");
            cmbTur.Items.Add("Tarih");
            cmbTur.Items.Add("Yazılım");
            cmbTur.Items.Add("Diğer");
            cmbTur.SelectedIndex = 0;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void cmbTur_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private async void btnKaydet_Click(object sender, EventArgs e)
        {
            // 1. Kitap sınıfımızdan yeni bir nesne üretiyoruz (Nesne Türetme)
            Modeller.Kitap yeniKitap = new Modeller.Kitap();

            // 2. Formdaki metin kutularından (TextBox) verileri alıp nesneye aktarıyoruz
            yeniKitap.KitapAdi = txtKitapAdi.Text;
            yeniKitap.Yazar = txtYazar.Text;

            // Kapsülleme burada devreye girecek! Eğer sayı hatalıysa sınıfımız onu düzeltecek.
            yeniKitap.StokAdedi = (int)nmrStok.Value;

            // 4. ComboBox'tan seçilen metni güvenli Enum tipine dönüştürüyoruz
            string secilenTur = cmbTur.SelectedItem.ToString();
            yeniKitap.Tur = (Modeller.KitapTurleri)Enum.Parse(typeof(Modeller.KitapTurleri), secilenTur.Replace("Yazılım", "Yazilim"));

            try
            {
                var cevap = await VeritabaniAyarlari.istemci.SetAsync("Kitaplar/" + yeniKitap.Id, yeniKitap);
                MessageBox.Show($"{yeniKitap.KitapAdi} isimli kitap başarıyla kaydedildi!", "İşlem Başarılı");

                //Formu temizleyelim

                txtKitapAdi.Text = "";
                txtYazar.Text = "";
                nmrStok.Value = 0;
                cmbTur.SelectedIndex = 0;
            }
            catch (Exception hata)
            {
                // Eğer bir sorun çıkarsa (internet yoksa vb.) burası çalışır
                MessageBox.Show("Veri kaydedilirken bir hata oluştu: " + hata.Message, "Hata");
            }
        }

        // Yeni bir metot oluşturuyoruz
        public async void KitaplariGetir()
        {
            try
            {
                // Listeyi her seferinde temizliyoruz ki üst üste binmesin
                lstKitaplar.Items.Clear();

                // Firebase'den tüm "Kitaplar" düğümünü çekiyoruz
                var veri = await VeritabaniAyarlari.istemci.GetAsync("Kitaplar/");

                // Gelen veriyi bir "Sözlük" yapısına çeviriyoruz
                var kitaplar = veri.ResultAs<System.Collections.Generic.Dictionary<string, Modeller.Kitap>>();

                //Firebase'den gelen koleksiyonu döngüyle dönerek ListBox'a aktardım
                foreach (var item in kitaplar)
                {
                    // Sözlükteki her bir kitabı alıyoruz
                    Modeller.Kitap kitap = item.Value;

                    // ListBox'a şık bir şekilde ekliyoruz
                    lstKitaplar.Items.Add($"{kitap.KitapAdi}-{kitap.Yazar} ({kitap.Tur})");
                }
            }
            catch (Exception)
            {
                // Eğer veritabanı boşsa veya bir hata olursa listeye mesaj yazalım
                lstKitaplar.Items.Add("Henüz kayıtlı kitap bulunamadı.");
            }
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            KitaplariGetir();
        }

        private async void btnSil_Click(object sender, EventArgs e)
        {
            // 1. Kullanıcı bir şey seçmiş mi kontrol ediyoruz
            if (lstKitaplar.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen silmek istediğiniz kitabı listeden seçin.", "Uyarı");
                return;
            }
            //Kullanıcıya "Emin misin?" diye soruyoruz
            DialogResult onay = MessageBox.Show("Bu kitabı silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo);

            if (onay == DialogResult.Yes)
            {
                try
                {
                    // ListBox'taki seçili satırı alıyoruz
                    string seciliSatir = lstKitaplar.SelectedItem.ToString();

                    //"ListBox metin tuttuğu için ID eşleşmesi yapıyorum"
                    var veri = await VeritabaniAyarlari.istemci.GetAsync("Kitaplar/");
                    var kitaplar = veri.ResultAs<System.Collections.Generic.Dictionary<string, Modeller.Kitap>>();

                    foreach (var item in kitaplar)
                    {
                        Modeller.Kitap k = item.Value;

                        // Eğer ekrandaki metin bu kitaba aitse, onu sil
                        if (seciliSatir.Contains (k.KitapAdi)&& seciliSatir.Contains(k.Yazar))
                        {
                            await VeritabaniAyarlari.istemci.DeleteAsync("Kitaplar/" + k.Id);
                            MessageBox.Show("Kitap başarıyla silindi.");
                            break;
                        }
                    }
                    KitaplariGetir();
                }
                catch (Exception)
                {
                    MessageBox.Show("Silme sırasında bir hata oluştu.");
                }
            }
        }

        private void btnUyeSayfası_Click(object sender, EventArgs e)
        {
            // Yeni formu oluştur ve göster
            FormUye uyeSayfasi = new FormUye();
            uyeSayfasi.Show();
        }

        private void btnKapatEkrani_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
