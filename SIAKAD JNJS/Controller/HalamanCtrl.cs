using SIAKAD_JNJS.Entity;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace SIAKAD_JNJS.Controller
{
    public static class HalamanCtrl
    {
        public static void HalamanLogin(DataMaster data)
        {
        INPUT:
            Console.Clear();
            Console.WriteLine("+-----------------HALAMAN LOGIN------------------+");
            Console.WriteLine("|                                                |");
            Console.WriteLine("|    1. LOGIN                                    |");
            Console.WriteLine("|    0. QUIT                                     |");
            Console.WriteLine("|                                                |");
            Console.WriteLine("+------------------------------------------------+");
            Console.Write("OPSI : ");
            string opsi = Console.ReadLine()??string.Empty;
            switch (opsi) {

                case "1":
                    Login(data);
                    goto INPUT;
                case "0":
                    Utilities.ExitText();
                    break;
                default:
                    goto INPUT;
            }



        }
        static void Login(DataMaster data) {

        INPUT:
            Admin? adminprodi = new();
            Dosen? dosen = new();
            Mahasiswa? mahasiswa = new();
            Console.Clear();
            Console.WriteLine("+------------------------------------------------+");
            Console.WriteLine("|                                                |");
            Console.WriteLine("|                      LOGIN                     |");
            Console.WriteLine("|                                                |");
            Console.WriteLine("|                                                |");
            Console.WriteLine("+------------------------------------------------+");
            Console.Write("USERNAME : ");
            string username = Console.ReadLine() ?? string.Empty;
            Console.Write("PASSWORD : ");
            string password = Console.ReadLine() ?? string.Empty;
            string result = ValidateUser(data, username, password);
            if (result == "PRODI")
            {
                adminprodi = data.ListAdmin.Find(adm => adm.Username == username);
                if (adminprodi == null) goto INPUT;
            }
            else if (result == "DOSEN")
            {
                dosen = data.ListDosen.Find(adm => adm.Nidn == username);
                if (dosen == null) goto INPUT;
            }
            else if (result == "MAHASISWA")
            {
                mahasiswa = data.ListMahasiswa.Find(m => m.Nama == username);
                if (mahasiswa == null) goto INPUT;
            }
            switch (result)
            {
                case "UNIVERSITAS":
                    DashBoard.AdminUniv(data);
                    break;
                case "PRODI":
                    DashBoard.AdminProdi(data, adminprodi);
                    break;
                case "DOSEN":
                    DashBoard.Dosen(data, dosen);
                    break;
                case "MAHASISWA":
                    DashBoard.Mahasiswa(data, mahasiswa);
                    break;
                default:
                    Utilities.PesanError();
                    goto INPUT;
            }

        }
        static string ValidateUser(DataMaster data,string username, string password)
        {

            Admin? admin = data.ListAdmin.Find(a => a.Username == username && a.Password == password);
            Mahasiswa? mahasiswa = data.ListMahasiswa.Find(m => m.Nama == username && m.Nim == password);
            Dosen? dosen = data.ListDosen.Find(d => d.Nidn == username && d.Password == password);


            if (admin != null && admin.Role == "univ")
            {
                return "UNIVERSITAS";
            }
            else if (admin != null && admin.Role == "prod")
            {
                return "PRODI";
            }
            else if (dosen != null)
            {
                return "DOSEN";
            }
            else if (mahasiswa != null)
            {
                return "MAHASISWA";
            }
            else
            {
                return "UNKNOWN";
            }

        }
    }
}
