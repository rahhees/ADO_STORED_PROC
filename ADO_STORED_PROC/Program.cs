using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ADO_STORED_PROC
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string connectionString = "Server=DESKTOP-U81DRNA\\SQLEXPRESS;Database=StudentDB;Trusted_Connection=True;";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("InsertStudent", con);
                cmd.CommandType = CommandType.StoredProcedure;

                Console.WriteLine("Enter Name:");
                string name = Console.ReadLine();

                Console.WriteLine("Enter Age:");
                int age = int.Parse(Console.ReadLine());

                cmd.Parameters.AddWithValue("@Name",name);
                cmd.Parameters.AddWithValue("@Age", age);

                cmd.ExecuteNonQuery();

                Console.WriteLine("Inserted Successfully");
            }
            Console.ReadKey();


        }
    }
}
