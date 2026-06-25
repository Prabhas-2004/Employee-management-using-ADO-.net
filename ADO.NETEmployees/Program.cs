using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADO.NETEmployees
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            Menu menu = new Menu();
            menu.DisplayMenu();
        }
    }
}
