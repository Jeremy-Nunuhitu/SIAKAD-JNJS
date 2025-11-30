using SIAKAD_JNJS.Entity;

namespace SIAKAD_JNJS.Controller
{
    internal static class KHSCtrl
    {
        public static void CetakKHS(DataMaster data, Mahasiswa mahasiswa)
        {


            Console.Write("Masukkan Kode Semester (misal: 20251): ");
            string sem = Console.ReadLine()?.Trim() ?? string.Empty;


            // Ambil nilai sesuai semester
            List<Nilai> nilaiSem = data.ListNilai.FindAll(n => n.Nim == mahasiswa.Nim && GetSemesterFromKelas(data, n.IdKelaskuliah) == sem);

            if (nilaiSem.Count == 0)
            {
                Console.WriteLine("Tidak ada nilai untuk semester tersebut.");
                return;
            }

            Console.Clear();
            Console.WriteLine($"KHS MAHASISWA");
            Console.WriteLine($"NIM       : {mahasiswa.Nim}");
            Console.WriteLine($"Nama      : {mahasiswa.Nama}");
            Console.WriteLine($"Semester  : {sem}");
            Console.WriteLine("\n---------------------------------------------------------------");
            Console.WriteLine($"{"Kode",-8} {"Mata Kuliah",-30} {"SKS",-3} {"Angka",-5} {"Huruf",-5} {"Bobot",-5}");
            Console.WriteLine("---------------------------------------------------------------");

            double totalBobotSKS = 0;
            int totalSKS = 0;

            foreach (var n in nilaiSem)
            {
                double bobot = GetBobot(n.NilaiHuruf);
                totalBobotSKS += bobot * n.SksMatakuliah;
                totalSKS += n.SksMatakuliah;

                Console.WriteLine($"{n.KodeMatakuliah,-8} {n.NamaMatakuliah,-30} {n.SksMatakuliah,-3} {n.NilaiAngka,-5} {n.NilaiHuruf,-5} {bobot,-5}");
            }

            Console.WriteLine("---------------------------------------------------------------");
            double ip = totalBobotSKS / totalSKS;

            Console.WriteLine($"\nTotal SKS : {totalSKS}");
            Console.WriteLine($"IPS       : {ip:F2}");

            Console.ReadKey();
        }

        // Mengambil semester dari kelas kuliah (karena Nilai tidak punya info semester)
        private static string GetSemesterFromKelas(DataMaster data, string idKelas)
        {
            KelasKuliah? k = data.ListKelaskuliah.Find(x => x.Id == idKelas);
            return k?.KodeSemster ?? "-";
        }

        // Konversi huruf → bobot
        private static double GetBobot(string huruf)
        {
            return huruf switch
            {
                "A" => 4.00,
                "A-" => 3.75,
                "AB" => 3.50,
                "B+" => 3.25,
                "B" => 3.00,
                "B-" => 2.75,
                "BC" => 2.50,
                "C+" => 2.25,
                "C" => 2.00,
                "C-" => 1.75,
                "CD" => 1.50,
                "D+" => 1.25,
                "D" => 1.00,
                "E" => 0.00,
                _ => 0.00
            };
        }
    }
}
