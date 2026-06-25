using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace ADO.NETEmployees
{
    internal class CrudOperations
    {
        string connString = "Server=your_servername;" +
               "Database=Employees;Integrated Security=True;";
        public void AddEmployee() 
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                try
                {
                    con.Open();
                    Console.WriteLine("Enter Employee name : ");
                    string e_name = Console.ReadLine();
                    Console.WriteLine("Enter the department : ");
                    string e_department = Console.ReadLine().ToUpper();
                    Console.WriteLine("enter the salary : ");
                    decimal salary = Convert.ToDecimal(Console.ReadLine());
                    string column = "Insert into Employee values (" + "'" + e_name + "', '" + e_department + "', " + salary + ")";
                    SqlCommand cmd = new SqlCommand(column, con);
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }
        public void DeleteEmployee() 
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                try
                {
                    con.Open();
                    Console.WriteLine("Enter the id : ");
                    int id = int.Parse(Console.ReadLine());
                    string column = "Delete from Employee where id = " + id;
                    SqlCommand cmd = new SqlCommand(column,con);
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }
        public void UpdateEmployee()
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                try
                {
                    con.Open();
                    Console.WriteLine("Enter the id :");
                    int id = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Enter Employee name : ");
                    string e_name = Console.ReadLine();
                    Console.WriteLine("Enter the department : ");
                    string e_department = Console.ReadLine().ToUpper();
                    Console.WriteLine("enter the salary : ");
                    decimal salary = Convert.ToDecimal(Console.ReadLine());
                    string column = "update Employee " +
                        "set name = '" +e_name +"',department = '" + e_department+"', salary = " + salary+
                        "where id = " + id;
                    SqlCommand cmd = new SqlCommand(column, con);
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }
        public void ViewAll()
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                try
                {
                    con.Open();
                    string column = "Select * from Employee";
                    SqlCommand sqlCommand = new SqlCommand(column, con);
                    SqlDataReader reader = sqlCommand.ExecuteReader();
                    while (reader.Read())
                    {
                        Console.WriteLine(
                            reader["id"] + " | " +
                            reader["name"] + " | " +
                            reader.GetString(2) + " | " +
                            reader.GetDecimal(3)
                        );
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error : " + ex.Message);
                }
            }
        }
    }
}
