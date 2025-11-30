using SIAKAD_JNJS.Entity;
using SIAKAD_JNJS.Controller;
namespace SIAKAD_JNJS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataMaster data = new DataMaster();
            data.isidataawal();
            HalamanCtrl.HalamanLogin(data);
        }
    }
}
