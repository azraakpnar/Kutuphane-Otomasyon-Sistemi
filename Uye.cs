using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace KutuphaneOtomasyonu.Modeller
{
    public class Uye : TemelModel
    {
        public string Ad { get; set; }
        public string Soyad { get; set; }

        private string _telefon; // Gizli değişken
        public string Telefon
        {
            get { return _telefon; }
            set
            {
                // KAPSÜLLEME: Eğer kullanıcı boş bırakırsa varsayılan değer atanır
                if (string.IsNullOrEmpty(value))
                    _telefon = "000-000-00-00";
                else
                    _telefon = value;
            }
        }
    }
}
