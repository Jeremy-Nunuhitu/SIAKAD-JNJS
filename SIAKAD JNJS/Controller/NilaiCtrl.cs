using SIAKAD_JNJS.Entity;

namespace SIAKAD_JNJS.Controller
{
    //internal static class NilaiCtrl
    //{
    //    public static void InputNilaiKelasKuliah(DataMaster data, Dosen dosen)
    //    {

    //        KelaskuliahCtrl.DaftarKelaskuliahSatuBaris(data.ListKelaskuliah, dosen);
    //        Console.Write("MASUKAN KODE KELAS KULIAH: ");
    //        string kodekls = Console.ReadLine() ?? string.Empty;
    //        List<Nilai> khs = data.ListNilai.FindAll(n => n.IdKelaskuliah == kodekls);
    //        foreach (Nilai n in khs)
    //        {
    //            Console.WriteLine($"{n.Nim} {n.NilaiAngka} {n.NilaiHuruf}");
    //        }
    //        Console.Write("MASUKAN NIM : ");
    //        string nim = Console.ReadLine() ?? string.Empty;
    //        Nilai? nilai = khs.Find(nm => nm.Nim == nim);
    //        Console.Clear();
    //        Console.WriteLine($"NIM = {nilai.Nim}");
    //        Console.WriteLine($"NILAI ANGKA = ");


    //    }
    //}
        internal static class NilaiCtrl
        {
        public static void InputNilaiKelasKuliah(DataMaster data, Dosen dosen)
        {
            // Tampilkan hanya kelas yang diajar dosen tersebut
            KelaskuliahCtrl.DaftarKelaskuliahSatuBarisWithKodeSemester(data,data.ListKelaskuliah, dosen);
            BEGINNING:
            Console.Write("MASUKAN KODE KELAS KULIAH: ");
            string kodekls = Console.ReadLine()?.Trim() ?? string.Empty;
            KelasKuliah? kls = data.ListKelaskuliah.Find(k=>k.Id==kodekls && k.Nidn == dosen.Nidn);
            if (kls == null) {

                Utilities.PesanError(1);
                goto BEGINNING;
            
            }
            // Ambil nilai mahasiswa di kelas tsb
            List<Nilai> listNilai = data.ListNilai
                .FindAll(n => n.IdKelaskuliah == kodekls);

            if (listNilai.Count == 0)
            {
                Console.WriteLine("Tidak ada mahasiswa dalam kelas kuliah tersebut.");
                return;
            }

            Console.WriteLine("\nDAFTAR MAHASISWA DI KELAS INI:");
            foreach (Nilai n in listNilai)
            {
                Console.WriteLine($"{n.Nim,-12} | {n.NamaMatakuliah,-25} | Nilai: {(n.NilaiHuruf ?? "-")}");
            }

            Console.Write("\nMASUKAN NIM YANG AKAN DIISI NILAINYA: ");
            string nim = Console.ReadLine()?.Trim() ?? string.Empty;

            Nilai? nilai = listNilai.Find(n => n.Nim == nim);

            if (nilai == null)
            {
                Console.WriteLine("NIM tidak terdaftar dalam kelas ini.");
                return;
            }

            Console.Clear();
            Console.WriteLine($"INPUT NILAI UNTUK {nilai.Nim}");
            Console.WriteLine($"Mata Kuliah : {nilai.NamaMatakuliah}");
            Console.WriteLine($"SKS         : {nilai.SksMatakuliah}");

            Console.Write("\nMasukkan nilai angka (0 - 100): ");
            string? strAngka = Console.ReadLine();

            if (!double.TryParse(strAngka, out double nilaiAngka) || nilaiAngka < 0 || nilaiAngka > 100)
            {
                Console.WriteLine("Nilai angka tidak valid.");
                return;
            }

            string nilaiHuruf = KonversiNilaiHuruf(nilaiAngka);

            // SIMPAN KE OBJEK NILAI
            nilai.NilaiAngka = nilaiAngka;
            nilai.NilaiHuruf = nilaiHuruf;

            Console.WriteLine($"\nNILAI DISIMPAN!");
            Console.WriteLine($"Angka : {nilaiAngka}");
            Console.WriteLine($"Huruf : {nilaiHuruf}");
        }

        private static string KonversiNilaiHuruf(double nilai)
            {
                if (nilai >= 80) return "A";
                if (nilai >= 77.5) return "A-";
                if (nilai >= 75) return "AB";
                if (nilai >= 72.5) return "B+";
                if (nilai >= 70) return "B";
                if (nilai >= 67.5) return "B-";
                if (nilai >= 65) return "BC";
                if (nilai >= 62.5) return "C+";
                if (nilai >= 60) return "C";
                if (nilai >= 57.5) return "C-";
                if (nilai >= 55) return "CD";
                if (nilai >= 52.5) return "D+";
                if (nilai >= 50) return "D";
                return "E";
            }
        }
    }
