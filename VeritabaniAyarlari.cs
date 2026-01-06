using FireSharp.Config;
using FireSharp.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KutuphaneOtomasyonu
{
    class VeritabaniAyarlari
    {
        public static IFirebaseConfig yapilandirma = new FirebaseConfig //public static: Bu ifadeyi kullandık çünkü bu ayarlara projenin her yerinden (tüm formlardan) yeni bir nesne oluşturmadan doğrudan ulaşmak istiyoruz. //IFirebaseConfig: Firebase bağlantısı için gereken "kimlik bilgilerini" tutan bir yapıdır.
        {
            AuthSecret = "HTbG9LETvGTGJdrUwBT0IHbcpkQ2zdZbADiQylnk",
            BasePath = "https://kutuphaneotomasyonu-d54ef-default-rtdb.firebaseio.com"
        };
        public static IFirebaseClient istemci; //IFirebaseClient: Veritabanı ile aramızdaki "elçi" gibidir. Veri eklerken veya silerken bu elçiyi kullanacağız.


        // Kitap Silme Metodu
        public static async Task VeriSil(Modeller.Kitap kitap)
        {
            await istemci.DeleteAsync("Kitaplar/" + kitap.Id);
        }

        // Emanet Silme
        public static async Task VeriSil(Modeller.Emanet emanet)
        {
            await istemci.DeleteAsync("Emanetler/" + emanet.Id);
        }
        // Üye silme
        public static async Task VeriSil(Modeller.Uye uye)
        {
            await istemci.DeleteAsync("Uyeler/" + uye.Id);
        }
    }
}
