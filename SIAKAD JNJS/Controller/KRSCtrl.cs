using SIAKAD_JNJS.Entity;

namespace SIAKAD_JNJS.Controller
{
    public static class KRSCtrl
    {

        public static void KRS(DataMaster data, Mahasiswa mahasiswa)
        {
            Prodi? prodi = data.ListProdi.Find(p => p.KodeProdi == mahasiswa.KodeProdi);
            if (prodi == null)
            {
                Utilities.PesanError();
                return;
            }
            KelaskuliahCtrl.DaftarKelaskuliahSatuBarisWithKodeSemester(data, data.ListKelaskuliah, prodi);
        BEGINNING:
            Console.WriteLine("KODE KELAS KULIAH : ");
            string kodekelas = Console.ReadLine() ?? string.Empty;
            KelasKuliah? kelas = data.ListKelaskuliah.Find(k => k.Id == kodekelas);
            if (kelas == null)
            {
                Utilities.PesanError(1);
                goto BEGINNING;
            }
            Matakuliah? matkul = data.ListMatakuliah.Find(mk => mk.KodeMK == kelas.KodeMataKuliah);
            if (kelas == null || matkul == null)
            {
                Utilities.PesanError(1);
                goto BEGINNING;
            }
            kelas.JumlahPeserta++;
            data.ListNilai.Add(new Nilai(mahasiswa.Nim, kelas.Id, kelas.KodeMataKuliah, matkul.NamaMK, matkul.Sks, double.NaN, string.Empty));

        }

    }
}
