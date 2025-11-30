using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIAKAD_JNJS.Controller
{
    public static class Utilities
    {
        public static void HapusBarisSebelumnya(int count)
        {
            int currentLine = Console.CursorTop;

            for (int i = 1; i <= count; i++)
            {
                int targetLine = currentLine - i;
                if (targetLine < 0) break; // keamanan
                Console.SetCursorPosition(0, targetLine);
                Console.Write(new string(' ', Console.WindowWidth));
            }
            Console.SetCursorPosition(0, currentLine - count);
        }
        public static void PesanErrorNotExist(int HowMuchLineToDelete, string data, string listobjek)
        {

            Console.WriteLine($"{data.ToUpper()} YANG DIINPUT TIDAK TIDAK ADA PADA {listobjek.ToUpper()}...");
            Console.WriteLine("HARAP INPUT ULANG...");
            Thread.Sleep(1000);
            HapusBarisSebelumnya(2 + HowMuchLineToDelete);

        }
        public static void PesanCancel()
        {

            Console.Clear();
            Console.WriteLine($"OPERASI DIBATALKAN.");
            Console.WriteLine("KEMBALI KE HALAMAN UTAMA...");
            Thread.Sleep(1000);
            Console.Clear();

        }
        public static void PesanDelete(string nama, string objek)
        {

            Console.Clear();
            Console.WriteLine($"BERHASIL MANGHAPUS {objek.ToUpper()} DENGAN NAMA {nama.ToUpper()}...");
            Console.WriteLine("KEMBALI KE HALAMAN UTAMA...");
            Thread.Sleep(1000);
            Console.Clear();

        }
        public static void PesanDone(string objek)
        {

            Console.Clear();
            Console.WriteLine($"BERHASIL MANAMBAHKAN {objek.ToUpper()}...");
            Console.WriteLine("KEMBALI KE HALAMAN UTAMA...");
            Thread.Sleep(2000);
            Console.Clear();

        }
        public static void ExitText()
        {
            Console.Clear();
            Console.WriteLine("##========================##");
            Console.WriteLine("||                        ||");
            Console.WriteLine("||          THANK         ||");
            Console.WriteLine("||           YOU          ||");
            Console.WriteLine("||                        ||");
            Console.WriteLine("##========================##");
            Console.CursorVisible = false;
            Console.ReadKey();


        }
        public static void PesanError()
        {

            Console.WriteLine("INPUT TIDAK VALID...");
            Console.WriteLine("HARAP INPUT ULANG...");
            Thread.Sleep(1000);
            Console.Clear();

        }
        public static void PesanError(int HowMuchLineToDelete)
        {

            Console.WriteLine("INPUT TIDAK VALID...");
            Console.WriteLine("HARAP INPUT ULANG...");
            Thread.Sleep(1000);
            HapusBarisSebelumnya(2 + HowMuchLineToDelete);

        }
        public static void PesanUpdate(string property, string objek)
        {

            Console.Clear();
            Console.WriteLine($"BERHASIL MENGUBAH {property.ToUpper()} {objek.ToUpper()}...");
            Console.WriteLine("KEMBALI KE HALAMAN UTAMA...");
            Thread.Sleep(1000);

        }
        public static void PesanErrorAlreadyExist(int HowMuchLineToDelete)
        {

            Console.WriteLine("DATA YANG DIINPUT SUDAH ADA...");
            Console.WriteLine("HARAP INPUT ULANG...");
            Thread.Sleep(1000);
            HapusBarisSebelumnya(2 + HowMuchLineToDelete);

        }
    }
}
