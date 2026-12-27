using System;
using Microsoft.Data.SqlClient;


namespace BaltaDataAcess
{
    class Program
    {
        static void Main(string[] args)
        {
            //const string connectionString = "Server=localhost,1433;Database=Balta;Integrated Security=SSPI";
            //const string connectionString = "Server=127.0.0.1;Database=Balta;Integrated Security=True;TrustServerCertificate=True;";
            const string connectionString = "Server=tcp:localhost,1433;Database=Balta;Integrated Security=True;TrustServerCertificate=True;";

            //const string connectionString = @"Server=localhost\SQLEXPRESS;Database=Balta;Integrated Security=True;TrustServerCertificate=True;";
            using (var conexao = new SqlConnection(connectionString))
            {
                //Console.WriteLine("Conectado");
                //conexao.Open();
                conexao.Open();
                Console.WriteLine("Conectado");

                using (var command = new SqlCommand())
                {
                    command.Connection = conexao;
                    command.CommandType = System.Data.CommandType.Text;
                    command.CommandText = "SELECT [Id], [Titulo] FROM [Category]";

                    var reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        Console.WriteLine($"{reader.GetGuid(0)} - {reader.GetString(1)}");
                    }
                }

            }
            Console.WriteLine("Angola");

        }
    }
}
