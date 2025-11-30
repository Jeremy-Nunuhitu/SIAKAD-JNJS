using SIAKAD_JNJS.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIAKAD_JNJS.Controller
{
    internal class MatakuliahCtrl
    {
        public static void DaftarMatakuliahSatuLine(List<Matakuliah> list)
        {

            int i = 1;
            foreach (Matakuliah mk in list)
            {
                Console.WriteLine($"{i}. {mk.KodeMK} : {mk.NamaMK}");
                i++;
            }
        }
        public static void TambahMataKuliah(DataMaster data,Prodi prodi)
        {

            Console.Clear();
            string nama, kodematkul;

        INPUTKODEMATKUL:
            Console.Write("MASUKAN KODE MATAKULIAH  : ");
            kodematkul = Console.ReadLine() ?? string.Empty;

            bool ValidCode = uint.TryParse(kodematkul, out _) && kodematkul.Length == 5;
            if (ValidCode == false)
            {
                Utilities.PesanError(1);
                goto INPUTKODEMATKUL;
            }

            Matakuliah? matkul = data.ListMatakuliah.Find(mk => mk.KodeMK == kodematkul);
            if (matkul != null)
            {
                Utilities.PesanErrorAlreadyExist(1);
                goto INPUTKODEMATKUL;

            }

        INPUTNAMAMATKUL:
            Console.Write("MASUKAN NAMA MATAKULIAH  : ");
            nama = Console.ReadLine() ?? string.Empty;
            if (nama.Length > 15)
            {
                Utilities.PesanError(1);
                goto INPUTNAMAMATKUL;
            }
        INPUTSKS:
            Console.Write("MASUKAN JUMLAH SKS       : ");
            string stringsks = Console.ReadLine() ?? string.Empty;
            ValidCode = int.TryParse(stringsks, out int sks);
            if (ValidCode == false)
            {

                Utilities.PesanError(1);
                goto INPUTSKS;

            }
            data.ListMatakuliah.Add(new Matakuliah(kodematkul, nama, prodi.KodeProdi, sks));
            Utilities.PesanDone("matakuliah");
        }
        public static void HapusMatakuliah(DataMaster data,Prodi prodi)
        {
            Console.Clear();
            List<Matakuliah> listmkprod = data.ListMatakuliah.FindAll(mkp => mkp.KodeProdi == prodi.KodeProdi);
            DaftarMatakuliahSatuLine(listmkprod);
            Console.WriteLine("0. BATAL");

        LABELCODE:

            Console.Write("MASUKAN NIM DARI MATAKULIAH YANG INGIN DIHAPUS DATANYA : ");
            string? target = Console.ReadLine();
            Matakuliah? matkul = data.ListMatakuliah.Find(mk => mk.KodeMK == target);
            if (matkul == null && target == "0" || target == "batal" || target == "BATAL")
            {
                Utilities.PesanCancel();
            }
            else if (matkul == null)
            {
                Utilities.PesanError(1);
                goto LABELCODE;
            }
            else
            {
                string nama = matkul.NamaMK;
                data.ListMatakuliah.Remove(matkul);
                Utilities.PesanDelete(nama, "matakuliah");
            }
        }
        public static void DaftarMatakuliah(DataMaster data,Prodi prodi)
        {
            Console.Clear();
            int i = 1;
            List<Matakuliah> listmkprodi = data.ListMatakuliah.FindAll(mkp => mkp.KodeProdi == prodi.KodeProdi);
         
            foreach (Matakuliah matakuliah in listmkprodi)
            {
                Console.WriteLine($"{i}.");
                Console.WriteLine($"Nama Mata Kuliah = {matakuliah.NamaMK}");
                Console.WriteLine($"Jumlah SKS       = {matakuliah.Sks}");
                Console.WriteLine($"Kode Mata Kuliah = {matakuliah.KodeMK}");
                Console.WriteLine($"Kode Prodi       = {matakuliah.KodeProdi}");

                i++;
            }
            Console.WriteLine("\nTEKAN APAPUN UNTUK KEMBALI HALAMAN UTAMA...");
            Console.ReadKey(true);
            Console.Clear();
        }
        public static void EditMataKuliah(DataMaster data, Prodi prodi)
        {
            Console.Clear();
            List<Matakuliah> listmkprod = data.ListMatakuliah.FindAll(mkp => mkp.KodeProdi == prodi.KodeProdi);
            

            DaftarMatakuliahSatuLine(listmkprod);

            string namamk;
        LABELKODE:

            Console.Write("MASUKAN KODE DARI MATAKULIAH YANG INGIN DIUBAH DATANYA : ");
            string target = Console.ReadLine() ?? string.Empty;

            Matakuliah? matakuliah = data.ListMatakuliah.Find(mk => mk.KodeMK == target);

            if (matakuliah == null)
            {
                Utilities.PesanError(1);
                goto LABELKODE;

            }

            Console.Clear();
            Console.WriteLine("MAU EDIT YANG MANA:");
            Console.WriteLine($" 1. NAMA MATAKULIAH  : {matakuliah.NamaMK}");
            Console.WriteLine($" 2. KODE MATAKULIAH  : {matakuliah.KodeMK}");
            Console.WriteLine($" 3. JUMLAH SKS       : {matakuliah.Sks}");
            Console.WriteLine($" 0. BATAL");

        INPUTEDIT:
            Console.Write("PILIH OPSI : ");
            string opsi = Console.ReadLine() ?? string.Empty;

            if (opsi == "1")
            {
            INPUTNAMAMATKUL:
                Console.Write("MASUKAN NAMA MATAKULIAH  : ");
                namamk = Console.ReadLine() ?? string.Empty;
                if (namamk.Length > 15)
                {
                    Utilities.PesanError(1);
                    goto INPUTNAMAMATKUL;
                }
                matakuliah.NamaMK = namamk.ToUpper();
                Utilities.PesanUpdate("nama", "matakuliah");

            }
            else if (opsi == "2")
            {

            INPUTKODEMATKUL:
                Console.Write("MASUKAN KODE MATAKULIAH  : ");
                string kodematkul = Console.ReadLine() ?? string.Empty;

                bool ValidCode = uint.TryParse(kodematkul, out _) && kodematkul.Length == 5;
                if (ValidCode == false)
                {
                    Utilities.PesanError(1);
                    goto INPUTKODEMATKUL;
                }

                Matakuliah? matkul = data.ListMatakuliah.Find(mk => mk.KodeMK == kodematkul);
                if (matkul != null)
                {
                    Utilities.PesanErrorAlreadyExist(1);
                    goto INPUTKODEMATKUL;

                }
                matakuliah.KodeMK = kodematkul;
                Utilities.PesanUpdate("kode", "matakuliah");

            }

     
            else if (opsi == "3")
            {
            INPUTSKS:
                Console.Write("MASUKAN JUMLAH SKS       : ");
                string stringsks = Console.ReadLine() ?? string.Empty;
                bool ValidCode = int.TryParse(stringsks, out int sks);
                if (ValidCode == false)
                {

                    Utilities.PesanError(1);
                    goto INPUTSKS;

                }
                matakuliah.Sks = sks;
                Utilities.PesanUpdate("Jumlah sks", "matakuliah");

            }
            else if (opsi == "0") { Utilities.PesanCancel(); }
            else
            {

                Utilities.PesanError(1);
                goto INPUTEDIT;
            }
        }
    }
}
