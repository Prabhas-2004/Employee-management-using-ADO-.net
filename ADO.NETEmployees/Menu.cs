using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADO.NETEmployees
{
    internal class Menu
    {
        CrudOperations crudOperations = new CrudOperations();
        public void DisplayMenu()
        {
            bool b = true;
            while (b)
            {
                Console.WriteLine("\n1 -> Add Employee\n" +
                    "2 -> Delete Employee\n" +
                    "3 -> UpdateEmployee\n" +
                    "4 -> View Employees\n" +
                    "5 -> Exit..\n");
                Console.WriteLine("Enter the choice : ");
                string input = Console.ReadLine();
                if(!int.TryParse(input,out int choice))
                {
                    throw new Exception("You have entered wrong type of data");
                }
                switch(choice)
                {
                    case 1:
                        {
                            crudOperations.AddEmployee();
                            break;
                        }
                    case 2:
                        {
                            crudOperations.DeleteEmployee();
                            break;
                        }
                    case 3:
                        {
                            crudOperations.UpdateEmployee();
                            break;
                        }
                    case 4:
                        {
                            crudOperations.ViewAll();
                            break;
                        }
                    case 5 :
                        {
                            b = false;
                            break;
                        }
                    default:
                        {
                            return;
                        }
                }
            }
        }
    }
}
