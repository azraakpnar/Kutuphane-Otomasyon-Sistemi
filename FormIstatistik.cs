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
    public partial class FormIstatistik : Form
    {
        public FormIstatistik()
        {
            InitializeComponent();
        }

        private async void IstatistikleriGetir()
        {
            try
            {
                // Kitap Sayısını Al
                var kitapVeri = await VeritabaniAyarlari.istemci.GetAsync("Kitaplar/");

                // Veritabanından gelen veriyi bir listeye/sözlüğe çeviriyoruz
                var kitaplar = kitapVeri.ResultAs<Dictionary<string, Modeller.Kitap>>();

                // Eğer veritabanı boş değilse sayısını yaz, boşsa 0 yaz
                lblToplamKitap.Text = "Toplam Kitap: " + (kitaplar != null ? kitaplar.Count.ToString() : "0");

                // Üye Sayısını Al
                var uyeVeri = await VeritabaniAyarlari.istemci.GetAsync("Uyeler/");
                var uyeler = uyeVeri.ResultAs<Dictionary<string, Modeller.Uye>>();
                lblToplamUye.Text = "Toplam Üye: " + (uyeler != null ? uyeler.Count.ToString() : "0");

                // 3. Emanet Sayısını Al
                var emanetVeri = await VeritabaniAyarlari.istemci.GetAsync("Emanetler/");
                var emanetler = emanetVeri.ResultAs<Dictionary<string, Modeller.Emanet>>();
                lblEmanetSayisi.Text = "Aktif Emanet: " + (emanetler != null ? emanetler.Count.ToString() : "0");
            }
            catch (Exception)
            {
                // Eğer bağlantı hatası olursa veya veritabanı tamamen boşsa burası çalışır
                lblToplamKitap.Text = "Toplam Kitap: 0";
                lblToplamUye.Text = "Toplam Üye: 0";
                lblEmanetSayisi.Text = "Aktif Emanet: 0";
            }

        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            IstatistikleriGetir();
        }

        private void btnKapatEkrani_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }


        
    }

