using SIAKAD_JNJS.Entity;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SIAKAD_JNJS.Controller
{
    internal class KelaskuliahCtrl
    {
        public static void DaftarKelaskuliahSatuBarisWithKodeSemester(DataMaster data,List<KelasKuliah> list, Dosen dosen)
        {
            int i = 1;
        INPUT:
            foreach (Semester s in data.ListSemester) { Console.WriteLine($"{s.KodeSemester} | {s.NamaSemester} | {s.Status}"); }
            Console.Write("MASUKAN KODE SEMESTER : ");
            string kodesemester = Console.ReadLine() ?? string.Empty;
            Semester? smt = data.ListSemester.Find(s => s.KodeSemester == kodesemester);
            if (smt == null)
            {
                Utilities.PesanError(1);
                goto INPUT;
            }
            List<KelasKuliah> listklsDsn = list.FindAll(klsp => klsp.Nidn == dosen.Nidn && klsp.KodeSemster == kodesemester);
            Console.Clear();
            Console.WriteLine($"KODE SEMESTER : {kodesemester}");
            foreach (KelasKuliah kls in listklsDsn)
            {
                Console.WriteLine($"{i}. {kls.Id} = {kls.NamaKelas} | PESERTA = {kls.JumlahPeserta}");
                i++;
            }

        }
        public static void DaftarKelaskuliahSatuBarisWithKodeSemester(DataMaster data,List<KelasKuliah> list, Prodi prodi)
        {
            int i = 1;
        INPUT:
            foreach (Semester s in data.ListSemester) { Console.WriteLine($"{s.KodeSemester} | {s.NamaSemester} | {s.Status}"); }
            Console.Write("MASUKAN KODE SEMESTER : ");
            string kodesemester = Console.ReadLine() ?? string.Empty;
            Semester? smt = data.ListSemester.Find(s => s.KodeSemester == kodesemester);
            if (smt == null)
            {
                Utilities.PesanError(1);
                goto INPUT;
            }
            List<KelasKuliah> listklsprodi = list.FindAll(klsp => klsp.KodeProdi == prodi.KodeProdi && klsp.KodeSemster == kodesemester);
            Console.Clear();
            Console.WriteLine($"KODE SEMESTER : {kodesemester}");
            foreach (KelasKuliah kls in listklsprodi)
            {
                Console.WriteLine($"{i}. {kls.Id} = {kls.NamaKelas}");
                i++;
            }

        }
        public static void DaftarKelasKuliah(List<KelasKuliah> list, Dosen dosen)
        {

            Console.Clear();
            int i = 1;
            List<KelasKuliah> listklsDsn = list.FindAll(klsp => klsp.Nidn == dosen.Nidn);
            foreach (KelasKuliah kls in listklsDsn)
            {
                Console.WriteLine($"{i}.");
                Console.WriteLine($"ID              = {kls.Id}");
                Console.WriteLine($"Nama Kelas      = {kls.NamaKelas}");
                Console.WriteLine($"Kapasitas       = {kls.Kapasitas}");
                Console.WriteLine($"Peserta         = {kls.JumlahPeserta}");
                Console.WriteLine($"Kode Semester   = {kls.KodeSemster}");
                Console.WriteLine($"Kode Prodi      = {kls.KodeProdi}");
                Console.WriteLine($"Kode Matakuliah = {kls.KodeMataKuliah}");
            }
            Console.WriteLine("\nTEKAN APAPUN UNTUK KEMBALI HALAMAN UTAMA...");
            Console.ReadKey(true);
            Console.Clear();

        }
        public static void DaftarKelasKuliahWithKodeSemester(DataMaster data,List<KelasKuliah> list, Dosen dosen)
        {

            Console.Clear();
            int i = 1;
            INPUT:
            foreach (Semester s in data.ListSemester) { Console.WriteLine($"{s.KodeSemester} | {s.NamaSemester} | {s.Status}");  }
            Console.Write("MASUKAN KODE SEMESTER : ");
            string kodesemester = Console.ReadLine()?? string.Empty;
            Semester? smt = data.ListSemester.Find(s=>s.KodeSemester==kodesemester);
            if (smt == null) {
                Utilities.PesanError(1);
                goto INPUT;
            }

            List<KelasKuliah> listklsDsn = list.FindAll(klsp => klsp.Nidn == dosen.Nidn && klsp.KodeSemster==kodesemester);
            foreach (KelasKuliah kls in listklsDsn)
            {
                Console.WriteLine($"{i}.");
                Console.WriteLine($"ID              = {kls.Id}");
                Console.WriteLine($"Nama Kelas      = {kls.NamaKelas}");
                Console.WriteLine($"Kapasitas       = {kls.Kapasitas}");
                Console.WriteLine($"Peserta         = {kls.JumlahPeserta}");
                Console.WriteLine($"Kode Semester   = {kls.KodeSemster}");
                Console.WriteLine($"Kode Prodi      = {kls.KodeProdi}");
                Console.WriteLine($"Kode Matakuliah = {kls.KodeMataKuliah}");
            }
            Console.WriteLine("\nTEKAN APAPUN UNTUK KEMBALI HALAMAN UTAMA...");
            Console.ReadKey(true);
            Console.Clear();

        }
        public static void DaftarKelasKuliah(List<KelasKuliah> list, Prodi prodi)
        {

            Console.Clear();
            int i = 1;
            List<KelasKuliah> listklsprodi = list.FindAll(klsp => klsp.KodeProdi == prodi.KodeProdi);
            foreach (KelasKuliah kls in listklsprodi)
            {

                Console.WriteLine($"{i}.");
                Console.WriteLine($"ID              = {kls.Id}");
                Console.WriteLine($"Nama Kelas      = {kls.NamaKelas}");
                Console.WriteLine($"Kapasitas       = {kls.Kapasitas}");
                Console.WriteLine($"Peserta         = {kls.JumlahPeserta}");
                Console.WriteLine($"Kode Semester   = {kls.KodeSemster}");
                Console.WriteLine($"Kode Prodi      = {kls.KodeProdi}");
                Console.WriteLine($"Kode Matakuliah = {kls.KodeMataKuliah}");
            }
            Console.WriteLine("\nTEKAN APAPUN UNTUK KEMBALI HALAMAN UTAMA...");
            Console.ReadKey(true);
            Console.Clear();

        }
        public static void DaftarKelasKuliahWithKodeSemester(DataMaster data, List<KelasKuliah> list, Prodi prodi)
        {

            Console.Clear();
            int i = 1;
        INPUT:
            foreach (Semester s in data.ListSemester) { Console.WriteLine($"{s.KodeSemester} | {s.NamaSemester} | {s.Status}"); }
            Console.Write("MASUKAN KODE SEMESTER : ");
            string kodesemester = Console.ReadLine() ?? string.Empty;
            Semester? smt = data.ListSemester.Find(s => s.KodeSemester == kodesemester);
            if (smt == null)
            {
                Utilities.PesanError(1);
                goto INPUT;
            }
            List<KelasKuliah> listklsprodi = list.FindAll(klsp => klsp.KodeProdi == prodi.KodeProdi && klsp.KodeSemster == kodesemester);
            foreach (KelasKuliah kls in listklsprodi)
            {

                Console.WriteLine($"{i}.");
                Console.WriteLine($"ID              = {kls.Id}");
                Console.WriteLine($"Nama Kelas      = {kls.NamaKelas}");
                Console.WriteLine($"Kapasitas       = {kls.Kapasitas}");
                Console.WriteLine($"Peserta         = {kls.JumlahPeserta}");
                Console.WriteLine($"Kode Semester   = {kls.KodeSemster}");
                Console.WriteLine($"Kode Prodi      = {kls.KodeProdi}");
                Console.WriteLine($"Kode Matakuliah = {kls.KodeMataKuliah}");
            }
            Console.WriteLine("\nTEKAN APAPUN UNTUK KEMBALI HALAMAN UTAMA...");
            Console.ReadKey(true);
            Console.Clear();

        }
        public static void EditKelasKuliah(DataMaster data, Prodi prodi)
        {
            Console.Clear();
            List<KelasKuliah> list = data.ListKelaskuliah.FindAll(k => k.KodeProdi == prodi.KodeProdi);

            if (list.Count == 0)
            {
                Utilities.PesanErrorNotExist(1, "Kelas Kuliah", prodi.NamaProdi);
                Console.ReadKey(true);
                return;
            }

            // Menampilkan daftar kelas prodi ini
            Console.WriteLine("DAFTAR KELAS:");
            int i = 1;
            foreach (var k in list)
            {
                Console.WriteLine($"{i}. {k.Id} = {k.NamaKelas}");
                i++;
            }

        INPUTID:
            Console.Write("\nMASUKKAN ID KELAS YANG AKAN DIEDIT : ");
            string id = Console.ReadLine() ?? string.Empty;

            KelasKuliah? kls = list.Find(k => k.Id == id);
            if (kls == null)
            {
                Utilities.PesanError(1);
                goto INPUTID;
            }

        MENUEDIT:
            Console.Clear();
            Console.WriteLine($"EDIT KELAS {kls.Id} - {kls.NamaKelas}");
            Console.WriteLine("1. Edit Kode Semester");
            Console.WriteLine("2. Edit NIDN Dosen");
            Console.WriteLine("3. Edit Kode Mata Kuliah");
            Console.WriteLine("4. Edit Kapasitas");
            Console.WriteLine("5. Edit Jumlah Peserta");
            Console.WriteLine("6. Edit Nama Kelas");
            Console.WriteLine("7. Selesai");
            Console.Write("PILIH : ");

            string pilih = Console.ReadLine() ?? string.Empty;

            switch (pilih)
            {
                case "1":
                INPUTSMT:
                    Console.Write("MASUKKAN KODE SEMESTER BARU : ");
                    string smt = Console.ReadLine() ?? string.Empty;
                    var smobj = data.ListSemester.Find(s => s.KodeSemester == smt);
                    if (smobj == null)
                    {
                        Utilities.PesanError(1);
                        goto INPUTSMT;
                    }
                    kls.KodeSemster = smt;
                    break;

                case "2":
                INPUTNIDN:
                    Console.Write("MASUKKAN NIDN DOSEN BARU : ");
                    string nidn = Console.ReadLine() ?? string.Empty;
                    var dsn = data.ListDosen.Find(d => d.Nidn == nidn);
                    if (dsn == null)
                    {
                        Utilities.PesanError(1);
                        goto INPUTNIDN;
                    }
                    kls.Nidn = nidn;
                    break;

                case "3":
                    List<Matakuliah> mkprod = data.ListMatakuliah.FindAll(m => m.KodeProdi == prodi.KodeProdi);
                    MatakuliahCtrl.DaftarMatakuliahSatuLine(mkprod);
                INPUTMK:
                    Console.Write("MASUKKAN KODE MATAKULIAH BARU : ");
                    string mk = Console.ReadLine() ?? string.Empty;
                    Matakuliah? obj = mkprod.Find(m => m.KodeMK == mk);
                    if (obj == null)
                    {
                        Utilities.PesanError(1);
                        goto INPUTMK;
                    }
                    kls.KodeMataKuliah = mk;
                    kls.NamaKelas = $"{obj.NamaMK} {kls.Id.Last()}";
                    Utilities.HapusBarisSebelumnya(mkprod.Count + 1);
                    break;

                case "4":
                INPUTCAP:
                    Console.Write("MASUKKAN KAPASITAS BARU : ");
                    if (!int.TryParse(Console.ReadLine(), out int cap))
                    {
                        Utilities.PesanError(1);
                        goto INPUTCAP;
                    }
                    if (cap < kls.JumlahPeserta)
                    {
                        Utilities.PesanError(1);
                        goto INPUTCAP;
                    }
                    kls.Kapasitas = cap;
                    break;

                case "5":
                INPUTPESERTA:
                    Console.Write("MASUKKAN JUMLAH PESERTA BARU : ");
                    if (!int.TryParse(Console.ReadLine(), out int mbr))
                    {
                        Utilities.PesanError(1);
                        goto INPUTPESERTA;
                    }
                    if (mbr > kls.Kapasitas)
                    {
                        Utilities.PesanError(1);
                        goto INPUTPESERTA;
                    }
                    kls.JumlahPeserta = mbr;
                    break;

                case "6":
                    Console.Write("MASUKKAN NAMA KELAS BARU : ");
                    kls.NamaKelas = Console.ReadLine() ?? kls.NamaKelas;
                    break;

                case "7":
                    return;

                default:
                    goto MENUEDIT;
            }

            Console.WriteLine("DATA BERHASIL DIUPDATE!");
            Console.ReadKey(true);
            goto MENUEDIT;
        }

        public static void HapusKelasKuliah(DataMaster data, Prodi prodi)
        {
            Console.Clear();
            List<KelasKuliah> list = data.ListKelaskuliah.FindAll(k => k.KodeProdi == prodi.KodeProdi);

            if (list.Count == 0)
            {
                Utilities.PesanErrorNotExist(1, "Kelas Kuliah", prodi.NamaProdi);
                Console.ReadKey(true);
                return;
            }

            Console.WriteLine("DAFTAR KELAS YANG DAPAT DIHAPUS:");
            int i = 1;
            foreach (var k in list)
            {
                Console.WriteLine($"{i}. {k.Id} = {k.NamaKelas}");
                i++;
            }

        INPUTID:
            Console.Write("\nMASUKKAN ID KELAS YANG AKAN DIHAPUS : ");
            string id = Console.ReadLine() ?? string.Empty;

            KelasKuliah? kls = list.Find(k => k.Id == id);
            if (kls == null)
            {
                Utilities.PesanError(1);
                goto INPUTID;
            }

            // Hapus kelas
            data.ListKelaskuliah.Remove(kls);

            Console.WriteLine("KELAS BERHASIL DIHAPUS!");
            Console.ReadKey(true);
            Console.Clear();
        }

        public static void TambahKelaskuliah(DataMaster data, Prodi prodi)
        {
            Console.Clear();
        INPUTIDKELAS:
            Console.Write("MASUKAN ID KELAS KULIAH          : ");
            string idkls = Console.ReadLine() ?? string.Empty;
            KelasKuliah? kls = data.ListKelaskuliah.Find(k => k.Id == idkls);
            if (idkls.Length != 5 || !char.IsUpper(idkls[^1]))
            {
                Utilities.PesanError(1);
                goto INPUTIDKELAS;
            }
            if (kls != null)
            {
                Utilities.PesanErrorAlreadyExist(1);
                goto INPUTIDKELAS;
            }
        INPUTKODESEMESTER:

            Console.Write("MASUKAN KODE SEMESTER KULIAH     : ");
            string idSmt = Console.ReadLine() ?? string.Empty;
            Semester? smt = data.ListSemester.Find(s => s.KodeSemester == idSmt);
            if (smt == null)
            {
                Utilities.PesanError(1);
                goto INPUTKODESEMESTER;
            }
        INPUTNIDN:
            Console.Write("MASUKAN NIDN DOSEN PENGAMPUH     : ");
            string nidn = Console.ReadLine() ?? string.Empty;
            Dosen? dsn = data.ListDosen.Find(d => d.Nidn == nidn);
            if (dsn == null)
            {

                Utilities.PesanError(1);
                goto INPUTNIDN;

            }


        INPUTKODEMATAKULIAH:
            List<Matakuliah> mkprod = data.ListMatakuliah.FindAll(mk => mk.KodeProdi == prodi.KodeProdi);
            MatakuliahCtrl.DaftarMatakuliahSatuLine(mkprod);
            Console.Write("MASUKAN KODE MATAKULIAH KULIAH   : ");
            string idMK = Console.ReadLine() ?? string.Empty;
            Matakuliah? mk = mkprod.Find(m => m.KodeMK == idMK);
            if (mk == null)
            {

                Utilities.PesanError(1);
                goto INPUTKODEMATAKULIAH;
            }
            if (mk.KodeProdi != prodi.KodeProdi)
            {

                Utilities.PesanErrorNotExist(1, "Kode Matakuliah", $"prodi {prodi.NamaProdi}");
                goto INPUTKODEMATAKULIAH;
            }
            Utilities.HapusBarisSebelumnya(mkprod.Count + 1);
            Console.WriteLine($"MATA KULIAH                      : {mk.NamaMK} {idkls.Last()}");
            //NAMA KELAS
            string namakls = $"{mk.NamaMK} {idkls.Last()}";
        INPUTKAPASITAS:
            int caps;
            Console.Write("MASUKAN KAPASITAS KELAS          : ");
            try
            {
                caps = int.Parse(Console.ReadLine() ?? string.Empty);
            }
            catch
            {
                Utilities.PesanError(1);
                goto INPUTKAPASITAS;
            }
        INPUTPESERTA:
            Console.Write("MASUKAN PESERTA KELAS            : ");
            int mmber;
            try
            {
                mmber = int.Parse(Console.ReadLine() ?? string.Empty);
                if (mmber > caps)
                {

                    Utilities.PesanError(1);
                    goto INPUTPESERTA;
                }
            }
            catch
            {
                Utilities.PesanError(1);
                goto INPUTPESERTA;
            }
            data.ListKelaskuliah.Add(new KelasKuliah(idkls, idSmt, prodi.KodeProdi, idMK, namakls, caps, mmber, nidn));
        }
    }
}
