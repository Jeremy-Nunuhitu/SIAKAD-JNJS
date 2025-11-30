using SIAKAD_JNJS.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIAKAD_JNJS.Controller
{
    public class ProdiCtrl
    {

        public static void DaftarProdiSatuLine(List<Prodi> list)
        {
            int i = 1;
            foreach (Prodi prodi in list)
            {
                Console.WriteLine($"{i}. {prodi.KodeProdi} = {prodi.NamaProdi} ");
                i++;
            }
        }
        public static void HapusProdi(DataMaster data)
        {

            Console.Clear();
            DaftarProdiSatuLine(data.ListProdi);
        INPUTKODE:
            Console.Write("MASUKAN KODE PRODI   : ");
            string target = Console.ReadLine() ?? string.Empty;
            Prodi? prodi = data.ListProdi.Find(p => p.KodeProdi == target);
            if (prodi == null)
            {
                Utilities.PesanError(1);
                goto INPUTKODE;

            }
            string namaprodi = prodi.NamaProdi;
            data.ListProdi.Remove(prodi);
            Utilities.PesanDelete(namaprodi, "prodi");

        }
        public static void EditProdi(DataMaster data)
        {

            Console.Clear();
            DaftarProdiSatuLine(data.ListProdi);
        INPUTKODE:
            Console.Write("MASUKAN KODE PRODI   : ");
            string target = Console.ReadLine() ?? string.Empty;
            Prodi? prodi = data.ListProdi.Find(p => p.KodeProdi == target);
            if (prodi == null)
            {
                Utilities.PesanError(1);
                goto INPUTKODE;

            }
        INPUTEDIT:
            Console.Clear();
            Console.WriteLine("MAU EDIT YANG MANA:");
            Console.WriteLine($" 1. NAMA PRODI             : {prodi.NamaProdi}");
            Console.WriteLine($" 2. KODE PRODI             : {prodi.KodeProdi}");
            Console.WriteLine($" 3. ALIAS PRODI            : {prodi.AliasProdi}");
            Console.WriteLine($" 0. BATAL ");
            Console.Write("PILIH OPSI: ");
            string opsi = Console.ReadLine() ?? string.Empty;
            if (opsi == "1")
            {
            INPUTNAMA:
                Console.Write("MASUKAN NAMA PRODI   : ");
                string nama = Console.ReadLine() ?? string.Empty;
                if (nama.Length < 5)
                {
                    Utilities.PesanError(1);
                    goto INPUTNAMA;
                }
                prodi.NamaProdi = nama;
                Utilities.PesanUpdate("nama", "prodi");
            }
            else if (opsi == "2")
            {

                Console.Write("MASUKAN KODE PRODI   : ");
                string kode = Console.ReadLine() ?? string.Empty;

                bool validcode = int.TryParse(kode, out var _) && kode.Length != 5;
                if (validcode == false)
                {
                    Utilities.PesanError(1);
                    goto INPUTKODE;
                }
                Prodi? checkprodi = data.ListProdi.Find(p => p.KodeProdi == kode);
                if (checkprodi != null)
                {
                    Utilities.PesanErrorAlreadyExist(1);
                    goto INPUTKODE;
                }
                prodi.KodeProdi = kode;
                Utilities.PesanUpdate("kode", "prodi");
            }
            else if (opsi == "3")
            {

            INPUTALIAS:
                Console.Write("MASUKAN ALIAS PRODI  : ");
                string alias = Console.ReadLine() ?? string.Empty;
                if (alias.Length > 15)
                {
                    Utilities.PesanError(1);
                    goto INPUTALIAS;
                }
                prodi.AliasProdi = alias;
                Utilities.PesanUpdate("alias", "nama");
            }
            else if (opsi == "0")
            {

                Utilities.PesanCancel();

            }
            else
            {
                Utilities.PesanError(1);
                goto INPUTEDIT;

            }
        }
        public static void TambahProdi(DataMaster data)
        {


            Console.Clear();
        INPUTKODE:
            Console.Write("MASUKAN KODE PRODI   : ");
            string kode = Console.ReadLine() ?? string.Empty;

            bool validcode = int.TryParse(kode, out var _) && kode.Length == 5;
            if (validcode == false)
            {
                Utilities.PesanError(1);
                goto INPUTKODE;
            }
            Prodi? prodi = data.ListProdi.Find(p => p.KodeProdi == kode);
            if (prodi != null)
            {
                Utilities.PesanErrorAlreadyExist(1);
                goto INPUTKODE;
            }
        INPUTNAMA:
            Console.Write("MASUKAN NAMA PRODI   : ");
            string nama = Console.ReadLine() ?? string.Empty;
            if (nama.Length < 5)
            {
                Utilities.PesanError(1);
                goto INPUTNAMA;
            }
        INPUTALIAS:
            Console.Write("MASUKAN ALIAS PRODI  : ");
            string alias = Console.ReadLine() ?? string.Empty;
            if (alias.Length > 15)
            {
                Utilities.PesanError(1);
                goto INPUTALIAS;
            }
            data.ListProdi.Add(new Prodi(kode, nama, alias));
            Utilities.PesanDone("prodi");

        }
        public static void DaftarProdi(DataMaster data)
        {
            int i = 1;
            foreach (Prodi prodi in data.ListProdi)
            {
                Console.WriteLine($"{i}.");
                Console.WriteLine($"Nama prodi  : {prodi.NamaProdi}");
                Console.WriteLine($"Kode prodi  : {prodi.KodeProdi}");
                Console.WriteLine($"Alias prodi : {prodi.AliasProdi}");

                i++;
            }
            Console.WriteLine("\nTEKAN APAPUN UNTUK KEMBALI HALAMAN UTAMA...");
            Console.ReadKey(true);
            Console.Clear();
        }
    }
}
