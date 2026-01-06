using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KutuphaneOtomasyonu.Modeller
{
    public class Emanet : TemelModel
    {
        public string UyeId { get; set; }
        public string KitapId { get; set; }
        public DateTime VerilisTarihi { get; set; }
        public DateTime IadeTarihi { get; set; }

        
        
    }
}
