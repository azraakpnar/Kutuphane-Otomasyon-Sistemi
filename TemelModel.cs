using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KutuphaneOtomasyonu.Modeller
{
    public class TemelModel
    {
        public string Id { get; set;  } // ortak özellik
        public TemelModel() //ortak yapıcı metot
        {
            this.Id = Guid.NewGuid().ToString();
        }
    }
}
