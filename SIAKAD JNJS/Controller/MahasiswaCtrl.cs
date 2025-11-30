using SIAKAD_JNJS.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIAKAD_JNJS.Controller
{
    internal static class MahasiswaCtrl
    {
        public static void DataDiri(Mahasiswa mahasiswa) {

            Console.Clear();
            
            Console.WriteLine($"Nama        = {mahasiswa.Nama}");
            Console.WriteLine($"Nim         = {mahasiswa.Nim}");
            Console.WriteLine($"Kode Prodi  = {mahasiswa.KodeProdi}");
            Console.WriteLine($"Gender      = {mahasiswa.Gender}");
            Console.WriteLine($"Angkatan    = {mahasiswa.Angkatan}");
            Console.WriteLine($"Tahun lahir = {mahasiswa.TanggalLahir.Date}");


            Console.WriteLine("\nTEKAN APAPUN UNTUK KEMBALI HALAMAN UTAMA...");
            Console.ReadKey(true);
            Console.Clear();

        }
        public static void EditDataMahasiswa(DataMaster data)
        {
            string? nama, nim, kodeProdi;
            int angkatan;
            DaftarMahasiswaSatuLine(data.ListMahasiswa);
            Mahasiswa? mahasiswa;
        LABELNIM:

            Console.Write("MASUKAN NIM DARI MAHASISWA YANG INGIN DIUBAH DATANYA : ");
            string? target = Console.ReadLine();

            mahasiswa = data.ListMahasiswa.Find(mhs => mhs.Nim == target);

            if (mahasiswa == null)
            {
                Utilities.PesanError(1);
                goto LABELNIM;

            }
        INPUTEDIT:
            Console.Clear();
            Console.WriteLine("MAU EDIT YANG MANA:");
            Console.WriteLine($" 1. NAMA             : {mahasiswa.Nama}");
            Console.WriteLine($" 2. NIM              : {mahasiswa.Nim}");
            Console.WriteLine($" 3. PRODI            : {mahasiswa.Prodi}");
            Console.WriteLine($" 4. ANGKATAN         : {mahasiswa.Angkatan}");
            Console.WriteLine($" 5. JENIS KELAMIN    : {mahasiswa.Gender}");
            Console.WriteLine($" 6. TANGGAL LAHIR    : {mahasiswa.TanggalLahir.Date}");
            Console.WriteLine($" 0. BATAL ");
            Console.Write("Pilih opsi: ");
            string? opsi = Console.ReadLine();

            if (opsi == "1")
            {

            INPUTNAMA:
                Console.Write("MASUKAN NAMA BARU                 : ");
                nama = Console.ReadLine() ?? string.Empty;
                if (nama.Length < 5)
                {
                    Utilities.PesanError(1);

                    goto INPUTNAMA;
                }
                mahasiswa.Nama = nama;
                Utilities.PesanUpdate("nama", "mahasiswa");

            }
            else if (opsi == "2")
            {

            INPUTNIM:
                Console.Write("MASUKAN NIM BARU                  : ");
                nim = Console.ReadLine() ?? string.Empty;
                bool ValidNim = uint.TryParse(nim, out _) && nim.Length == 10;
                Mahasiswa? mahasiswadengannim = data.ListMahasiswa.Find(m => m.Nim == nim);
                if (mahasiswadengannim != null)
                {

                    Utilities.PesanErrorAlreadyExist(1);
                    goto INPUTNIM;

                }
                if (ValidNim == false)
                {
                    Utilities.PesanError(1);
                    goto INPUTNIM;
                }
                mahasiswa.Nim = nim;
                Utilities.PesanUpdate("nim", "mahasiswa");

            }
            else if (opsi == "3")
            {
                ProdiCtrl.DaftarProdiSatuLine(data.ListProdi);
            INPUTPRODI:
                Console.Write("MASUKAN KODE PRODI BARU           : ");
                kodeProdi = Console.ReadLine() ?? string.Empty;

                Prodi? prodi = data.ListProdi.Find(pro => pro.KodeProdi == kodeProdi);

                if (prodi == null)
                {
                    Utilities.PesanError(1);
                    goto INPUTPRODI;
                }
                Utilities.HapusBarisSebelumnya(data.ListProdi.Count + 1);
                Console.WriteLine($"PRODI                           : {prodi.NamaProdi} ");
                bool ValidCode = uint.TryParse(kodeProdi, out _) && kodeProdi.Length == 5;
                if (ValidCode == false)
                {
                    Utilities.PesanError(1);
                    goto INPUTPRODI;
                }


                mahasiswa.KodeProdi = kodeProdi;
                Utilities.PesanUpdate("prodi", "mahasiswa");

            }
            else if (opsi == "4")
            {

            INPUTANGKATAN:
                Console.Write("MASUKAN ANGKATAN BARU             : ");
                angkatan = Convert.ToInt32(Console.ReadLine());
                if (angkatan <= 2020 || angkatan >= 2025)
                {
                    Utilities.PesanError(1);
                    goto INPUTANGKATAN;
                }
                mahasiswa.Angkatan = angkatan;
                Utilities.PesanUpdate("angkatan", "mahasiswa");
            }
            else if (opsi == "5")
            {
            INPUTJENISKELAMIN:
                Console.Write("Apakah Laki-laki (true/false)     : ");
                string temp = Console.ReadLine() ?? string.Empty;
                bool bisaDiubahKeBool = bool.TryParse(temp, out bool apakahlakilaki);

                if (bisaDiubahKeBool != true)
                {
                    Utilities.PesanError(1);

                    goto INPUTJENISKELAMIN;
                }

                mahasiswa.ApakahLakilaki = apakahlakilaki;
                Utilities.PesanUpdate("jenis kelamin", "mahasiswa");

            }
            else if (opsi == "6")
            {
            INPUTTANGGALLAHIR:
                Console.Write("Masukkan tanggal lahir (yyyy-MM-dd): ");
                string inputTanggal = Console.ReadLine() ?? string.Empty;

                if (DateTime.TryParse(inputTanggal, out DateTime tanggallahir))
                {
                    mahasiswa.TanggalLahir = tanggallahir;
                    Utilities.PesanUpdate("tanggal lahir", "mahasiswa");

                }
                else
                {
                    Utilities.PesanError(3);
                    goto INPUTTANGGALLAHIR;
                }
            }
            else if (opsi == "0") { Utilities.PesanCancel(); }
            else
            {
                Utilities.PesanError(1);
                goto INPUTEDIT;
            }
        }
        public static void TambahMahasiswa(DataMaster data)
        {
            Mahasiswa mahasiswa = new("", "", "", 0, false, new DateTime());
            string? nama, nim;
            int angkatan;
        INPUTNAMA:
            Console.Write("MASUKAN NAMA                         : ");
            nama = Console.ReadLine() ?? string.Empty;

            if (nama.Length < 5)
            {
                Utilities.PesanError(1);
                goto INPUTNAMA;
            }

        INPUTNIM:
            Console.Write("MASUKAN NIM                          : ");
            nim = Console.ReadLine() ?? string.Empty;
            //CEK ANGKA SEMUA
            bool angkaSemua = uint.TryParse(nim, out _);
            Mahasiswa? mahasiswadengannim = data.ListMahasiswa.Find(m => m.Nim == nim);
            if (mahasiswadengannim != null)
            {

                Utilities.PesanErrorAlreadyExist(1);
                goto INPUTNIM;

            }
            if (angkaSemua != true || nim.Length != 10)
            {
                Utilities.PesanError(1);
                goto INPUTNIM;
            }

            ProdiCtrl.DaftarProdiSatuLine(data.ListProdi);
        INPUTPRODI:
            Console.Write("MASUKAN KODE PRODI BARU              : ");
            string kodeProdi = Console.ReadLine() ?? string.Empty;

            Prodi? prodi = data.ListProdi.Find(pro => pro.KodeProdi == kodeProdi);

            if (prodi == null)
            {
                Utilities.PesanError(1);
                goto INPUTPRODI;
            }
            Utilities.HapusBarisSebelumnya(data.ListProdi.Count + 1);
            Console.WriteLine($"PRODI                                : {prodi.NamaProdi}");
            bool ValidCode = uint.TryParse(kodeProdi, out _) && kodeProdi.Length == 5;
            if (ValidCode == false)
            {
                Utilities.PesanError(1);
                goto INPUTPRODI;
            }
        INPUTANGKATAN:
            Console.Write("MASUKAN ANGKATAN                     : ");
            angkatan = Convert.ToInt32(Console.ReadLine());
            if (angkatan <= 2020 || angkatan >= 2025)
            {
                Utilities.PesanError(1);
                goto INPUTANGKATAN;
            }

        INPUTJENISKELAMIN:
            Console.Write("Apakah Laki-laki (true/false)        : ");
            string? temp = Console.ReadLine() ?? string.Empty;

            bool bisaDiubahKeBool = bool.TryParse(temp, out bool apakahlakilaki);
            if (bisaDiubahKeBool != true)
            {
                Utilities.PesanError(1);
                goto INPUTJENISKELAMIN;
            }
            Utilities.HapusBarisSebelumnya(1);
            mahasiswa.ApakahLakilaki = apakahlakilaki;
            Console.WriteLine($"JENIS KELAMIN                        : {mahasiswa.Gender} ");

        INPUTTANGGALLAHIR:

            Console.Write("Masukkan tanggal lahir (yyyy-MM-dd)  : ");
            string inputtanggallahir = Console.ReadLine() ?? string.Empty;
            if (DateTime.TryParse(inputtanggallahir, out DateTime tanggallahir) == false)
            {
                Utilities.PesanError(1);
                goto INPUTTANGGALLAHIR;
            }
            data.ListMahasiswa.Add(new Mahasiswa(nama, nim, kodeProdi, angkatan, apakahlakilaki, tanggallahir));
            Utilities.PesanDone("mahasiswa");
        }
        public static void DaftarMahasiswaSatuLine(List<Mahasiswa> list)
        {

            int i = 1;
            foreach (Mahasiswa mahasiswa in list)
            {
                Console.WriteLine($"{i}. {mahasiswa.Nama}, {mahasiswa.Nim}");
                i++;
            }

        }

        public static void HapusMahasiswa(DataMaster data)
        {
            Console.Clear();
            DaftarMahasiswaSatuLine(data.ListMahasiswa);
            Console.WriteLine("0. BATAL");
            Mahasiswa? mahasiswa;
        LABELNIM:

            Console.Write("MASUKAN NIM DARI MAHASISWA YANG INGIN DIHAPUS DATANYA : ");
            string? target = Console.ReadLine();

            mahasiswa = data.ListMahasiswa.Find(mhs => mhs.Nim == target);
            if (mahasiswa == null && target == "0" || target == "batal" || target == "BATAL")
            {

                Utilities.PesanCancel();
            }
            else if (mahasiswa == null)
            {
                Utilities.PesanError(1);
                goto LABELNIM;

            }
            else
            {
                string nama = mahasiswa.Nama;
                data.ListMahasiswa.Remove(mahasiswa);
                Utilities.PesanDelete(nama, "mahasiswa");
            }

        }
        public static void DaftarMahasiswa(List<Mahasiswa> list)
        {
            Console.Clear();
            int i = 1;

            foreach (Mahasiswa mahasiswa in list)
            {
                
                Console.WriteLine($"{i}.");
                Console.WriteLine($"Nama        = {mahasiswa.Nama}");
                Console.WriteLine($"Nim         = {mahasiswa.Nim}");
                Console.WriteLine($"Kode Prodi  = {mahasiswa.KodeProdi}");
                Console.WriteLine($"Gender      = {mahasiswa.Gender}");
                Console.WriteLine($"Angkatan    = {mahasiswa.Angkatan}");
                Console.WriteLine($"Tahun lahir = {mahasiswa.TanggalLahir.Date}");

                i++;
            }
            Console.WriteLine("\nTEKAN APAPUN UNTUK KEMBALI HALAMAN UTAMA...");
            Console.ReadKey(true);
            Console.Clear();
        }
        public static void DaftarMahasiswa(DataMaster data,Prodi prodi)
        {
            Console.Clear();
            int i = 1;
            List<Mahasiswa> listmhsprodi = data.ListMahasiswa.FindAll(mhsp=>mhsp.KodeProdi==prodi.KodeProdi);
            foreach (Mahasiswa mahasiswa in listmhsprodi)
            {
                Console.WriteLine($"{i}.");
                Console.WriteLine($"Nama        = {mahasiswa.Nama}");
                Console.WriteLine($"Nim         = {mahasiswa.Nim}");
                Console.WriteLine($"Prodi       = {prodi.NamaProdi}");
                Console.WriteLine($"Gender      = {mahasiswa.Gender}");
                Console.WriteLine($"Angkatan    = {mahasiswa.Angkatan}");
                Console.WriteLine($"Tahun lahir = {mahasiswa.TanggalLahir.Date}");

                i++;
            }
            Console.WriteLine("\nTEKAN APAPUN UNTUK KEMBALI HALAMAN UTAMA...");
            Console.ReadKey(true);
            Console.Clear();
        }
    }
}
