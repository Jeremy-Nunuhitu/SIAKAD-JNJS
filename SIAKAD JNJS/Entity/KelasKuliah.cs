using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIAKAD_JNJS.Entity
{
    public class KelasKuliah
    {
        public string Id { get; set; }
        public string KodeSemster { get; set; }
        public string KodeProdi { get; set; }
        public string KodeMataKuliah { get; set; }
        public string NamaKelas { get; set; }
        public int Kapasitas { get; set; }
        public string Nidn { get; set; }
        public int JumlahPeserta { get; set; }

        public KelasKuliah(string id, string kodeSemster, string kodeProdi, string kodeMataKuliah, string namaKelas, int kapasitas, int jumlahPeserta, string nidn)
        {
            Id = id;
            KodeSemster = kodeSemster;
            KodeProdi = kodeProdi;
            KodeMataKuliah = kodeMataKuliah;
            NamaKelas = namaKelas;
            Kapasitas = kapasitas;
            JumlahPeserta = jumlahPeserta;
            Nidn = nidn;
        }
    }
}
