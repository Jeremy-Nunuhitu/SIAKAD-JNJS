using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace SIAKAD_JNJS.Entity
{
    public class Dosen
    {
        public string Nidn { get; set; }
        public string NamaDosen { get; set; }
        public string KodeProdi { get; set; }
        public string Password {  get; set; }
        public Dosen(string nidn, string namadosen, string kodeprodi, string password)
        {

            Nidn = nidn;
            NamaDosen = namadosen;
            KodeProdi = kodeprodi;
            Password = password;
        }
        public Dosen()
        {

            Nidn ="";
            NamaDosen = "";
            KodeProdi = "";
            Password = "";
        }
    }
}
