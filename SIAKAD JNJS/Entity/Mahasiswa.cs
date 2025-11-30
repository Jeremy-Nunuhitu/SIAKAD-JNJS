namespace SIAKAD_JNJS.Entity
{
    public class Mahasiswa
    {

        public string Nama { get; set; }
        public string Nim { get; set; }
        public string KodeProdi { get; set; }
        public string? Prodi { get; set; }
        public int Angkatan { get; set; }
        public bool ApakahLakilaki { get; set; }
        public string Gender
        {
            get
            {

                return ApakahLakilaki ? "Laki-laki" : "Perempuan";

            }
        }
        public DateTime TanggalLahir { get; set; }
        public Mahasiswa(string nama, string nim, string kodeprodi, int angkatan, bool apakahlakilaki, DateTime tanggalLahir)
        {

            Nama = nama;
            Nim = nim;
            KodeProdi = kodeprodi;
            Angkatan = angkatan;
            ApakahLakilaki = apakahlakilaki;
            TanggalLahir = tanggalLahir;
        }
        public Mahasiswa ()
        {

        }

    }
}
