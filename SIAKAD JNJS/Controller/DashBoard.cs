using SIAKAD_JNJS.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIAKAD_JNJS.Controller
{
    public static class DashBoard
    {
        public static void Dosen(DataMaster data,Dosen dosen)
        {
        BEGINNING:
            Console.Clear();
            Console.WriteLine($"DASHBOARD DOSEN {dosen.NamaDosen}");
            Console.WriteLine("1. DAFTAR KELAS KULIAH");
            Console.WriteLine("2. INPUT NILAI KELAS KULIAH");
            Console.WriteLine("0. LOGOUT");
            Console.Write("\nOPSI : ");
            string opsi = Console.ReadLine() ?? string.Empty;
            switch (opsi) {

                case "1":
                    KelaskuliahCtrl.DaftarKelasKuliahWithKodeSemester(data, data.ListKelaskuliah, dosen);
                    goto BEGINNING;
                case "2":
                    NilaiCtrl.InputNilaiKelasKuliah(data, dosen);
                    goto BEGINNING;
                case "0":
                    HalamanCtrl.HalamanLogin(data);
                    break;
                default:
                    goto BEGINNING;
            
            }
        
        }
        public static void Mahasiswa(DataMaster data, Mahasiswa mahasiswa) {

        BEGINNING:
            Console.Clear();
            Console.WriteLine($"DASHBOARD MAHASISWA {mahasiswa.Nama}");
            Console.WriteLine("1. DATA DIRI");
            Console.WriteLine("2. KRS");
            Console.WriteLine("3. KHS");
            Console.WriteLine("0. LOGOUT");
            Console.Write("\nOPSI : ");
            string opsi = Console.ReadLine() ?? string.Empty;
            switch (opsi)
            {
                case "1":
                    MahasiswaCtrl.DataDiri(mahasiswa);
                    goto BEGINNING;
                case "2":
                    KRSCtrl.KRS(data,mahasiswa);
                    goto BEGINNING;
                case "3":
                    KHSCtrl.CetakKHS(data, mahasiswa);
                    goto BEGINNING;
                case "0":

                    break;
                default:
                    goto BEGINNING;


            }
        
        }
        public static void AdminUniv(DataMaster data)
        {
        BEGINNING:
            Console.Clear();
            Console.WriteLine("DASHBOARD ADMIN UNIV");
            Console.WriteLine("1. DAFTAR PRODI");
            Console.WriteLine("2. TAMBAH PRODI");
            Console.WriteLine("3. EDIT PRODI");
            Console.WriteLine("4. HAPUS PRODI");
            Console.WriteLine("5. DAFTAR MAHASISWA");
            Console.WriteLine("6. TAMBAH MAHASISWA");
            Console.WriteLine("7. EDIT MAHASISWA");
            Console.WriteLine("8. HAPUS MAHASISWA");
            Console.WriteLine("0. LOGOUT");
            Console.Write("\nOPSI: ");
            string opsi = Console.ReadLine() ?? string.Empty;
            switch (opsi)
            {

                case "1":
                    ProdiCtrl.DaftarProdi(data);
                    goto BEGINNING;
                case "2":
                    ProdiCtrl.TambahProdi(data);
                    goto BEGINNING;
                case "3":
                    ProdiCtrl.EditProdi(data);
                    goto BEGINNING;
                case "4":
                    ProdiCtrl.HapusProdi(data);
                    goto BEGINNING;
                case "5":
                    MahasiswaCtrl.DaftarMahasiswa(data.ListMahasiswa);
                    goto BEGINNING;
                case "6":
                    MahasiswaCtrl.TambahMahasiswa(data);
                    goto BEGINNING;
                case "7":
                    MahasiswaCtrl.EditDataMahasiswa(data);
                    goto BEGINNING;
                case "8":
                    MahasiswaCtrl.HapusMahasiswa(data);
                    goto BEGINNING;
                case "0":
                    HalamanCtrl.HalamanLogin(data);
                    break;
                default:
                    Utilities.PesanError(1);
                    goto BEGINNING;

            }

        }
        public static void AdminProdi(DataMaster data,Admin adminprod)
        {
        BEGINNING:
            Console.Clear();
            Prodi? prodi = data.ListProdi.Find(a => a.KodeProdi == adminprod.KodeProdi);
            if (prodi == null)
            {
                goto BEGINNING;
            }

            Console.WriteLine($"DASHBOARD ADMIN PRODI {prodi.NamaProdi}");
            Console.WriteLine($"1. DAFTAR MAHASISWA");
            Console.WriteLine($"2. DAFTAR MATAKULIAH");
            Console.WriteLine($"3. TAMBAH MATAKULIAH");
            Console.WriteLine($"4. EDIT MATAKULIAH");
            Console.WriteLine($"5. HAPUS MATAKULIAH");
            Console.WriteLine($"6. DAFTAR KELASKULIAH");
            Console.WriteLine($"7. TAMBAH KELASKULIAH");
            Console.WriteLine($"8. EDIT KELASKULIAH");
            Console.WriteLine($"9. HAPUS KELASKULIAH");
            Console.WriteLine($"0. LOGOUT");
            Console.Write("\nOPSI: ");
            string opsi = Console.ReadLine() ?? string.Empty;
            switch (opsi)
            {

                case "1":
                    MahasiswaCtrl.DaftarMahasiswa(data, prodi);
                    goto BEGINNING;
                case "2":
                    MatakuliahCtrl.DaftarMatakuliah(data,prodi);
                    goto BEGINNING;
                case "3":
                    MatakuliahCtrl.TambahMataKuliah(data,prodi);
                    goto BEGINNING;
                case "4":
                    MatakuliahCtrl.EditMataKuliah(data, prodi);
                    goto BEGINNING;
                case "5":
                    MatakuliahCtrl.HapusMatakuliah(data,prodi);
                    goto BEGINNING;
                case "6":
                    KelaskuliahCtrl.DaftarKelasKuliah(data.ListKelaskuliah, prodi);
                    goto BEGINNING;
                case "7":
                    KelaskuliahCtrl.TambahKelaskuliah(data,prodi);
                    goto BEGINNING;
                case "8":
                    KelaskuliahCtrl.EditKelasKuliah(data,prodi);
                    goto BEGINNING;
                case "9":
                    KelaskuliahCtrl.HapusKelasKuliah(data,prodi);
                    goto BEGINNING;
                case "0":
                    HalamanCtrl.HalamanLogin(data);
                    break;
                default:
                    Utilities.PesanError(1);
                    goto BEGINNING;
            }
        }

    }
}
