using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIAKAD_JNJS.Entity
{
    public class Admin
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public string KodeProdi { get; set; }
        public Admin(string username, string password, string role, string kodeProdi)
        {
            Username = username;
            Password = password;
            Role = role;
            KodeProdi = kodeProdi;
        }
        public Admin(string username, string password, string role)
        {
            Username = username;
            Password = password;
            Role = role;
            KodeProdi = "";
        }
        public Admin()
        {
            Username = "";
            Password = "";
            Role = "";
            KodeProdi = "";
        }
    }
}
