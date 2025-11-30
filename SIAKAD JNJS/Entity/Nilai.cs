using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIAKAD_JNJS.Entity
{
    public class Nilai
    {
        public string Nim { get; set; }
        public string IdKelaskuliah { get; set; }
        public string KodeMatakuliah { get; set; }
        public string NamaMatakuliah { get; set; }
        public int SksMatakuliah { get; set; }
        public double NilaiAngka { get; set; }
        public string NilaiHuruf { get; set; }

        public Nilai(string nim, string idkelaskuliah, string kodematakuliah, string namamatakuliah, int sksmatakuliah, double nilaiangka, string nilaihuruf)
        {

            Nim = nim;
            IdKelaskuliah = idkelaskuliah;
            KodeMatakuliah = kodematakuliah;
            NamaMatakuliah = namamatakuliah;
            SksMatakuliah = sksmatakuliah;
            NilaiAngka = nilaiangka;
            NilaiHuruf = nilaihuruf;

        }
    }
}
