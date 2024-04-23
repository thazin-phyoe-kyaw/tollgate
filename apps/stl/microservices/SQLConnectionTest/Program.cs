
using System;
using System.Data;
using System.Data.SqlClient;
class Program {
    static void Main(string[] args) {
        string connectionString = "Data Source=192.168.194.178;Initial Catalog=TGMS.PYG;User Id=sa;Password=password@123;Connection Timeout=30;TrustServerCertificate=True";

        using (SqlConnection conn = new SqlConnection(connectionString)) {
            try {
                Console.WriteLine("1:...Connection Start Connect");
                conn.Open();
                Console.WriteLine("2:...Connection established successfully.");
            }
            catch (SqlException e) {
                Console.WriteLine("3:...Error connecting to the server: " + e.Message);
            }
        }

        Console.WriteLine("Press any key to exit.");
        Console.ReadKey();
    }
}
