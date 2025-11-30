using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIAKAD_JNJS.Entity
{
    public class Matakuliah
    {
        public string KodeMK { get; set; }
        public string NamaMK { get; set; }
        public string KodeProdi { get; set; }
        public int Sks { get; set; }
        public Matakuliah(string kodemk, string namamk, string kodeprodi, int sks)
        {

            KodeMK = kodemk;
            NamaMK = namamk;
            KodeProdi = kodeprodi;
            Sks = sks;
        }
    }
}
