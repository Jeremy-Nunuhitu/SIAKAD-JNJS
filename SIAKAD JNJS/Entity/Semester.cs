namespace SIAKAD_JNJS.Entity
{
    public class Semester(string kodesemester, bool aktif)
    {
        public string KodeSemester { get; set; } = kodesemester;
        public bool SemesterAktif { get; set; } = aktif;
        public string Status
        {
            get
            {
                return SemesterAktif ? "Aktif":"Tidak Aktif";

            }
        }
        public string? NamaSemester
        {
            get
            {
                if (KodeSemester.Last() == '1') { return $"SEMESTER GANJIL TAHUN AJARAN {TahunAjaran}"; }
                else if (KodeSemester.Last() == '2') { return $"SEMESTER GENAP TAHUN AJARAN {TahunAjaran}"; }
                else if (KodeSemester.Last() == '3') { return $"SEMESTER PENDEK TAHUN AJARAN {TahunAjaran}"; }
                else return null;

            }
        }
        public int TahunAjaran
        {
            get
            {
                //AMBIL EMPAT ANGKA PERTAMA DARI KODE SEMESTER
                return Convert.ToInt32(KodeSemester[..4]);
            }
        }
    }
}
