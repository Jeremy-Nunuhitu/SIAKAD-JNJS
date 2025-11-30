using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIAKAD_JNJS.Entity
{
    public class Prodi
    {
        public string KodeProdi { get; set; }
        public string NamaProdi { get; set; }
        public string? AliasProdi { get; set; }
        public Prodi(string kodeprodi, string namaprodi, string aliasprodi)
        {

            KodeProdi = kodeprodi;
            NamaProdi = namaprodi;
            AliasProdi = aliasprodi;

        }
        public Prodi(string kodeprodi, string namaprodi)
        {

            KodeProdi = kodeprodi;
            NamaProdi = namaprodi;
        }
    }

}
