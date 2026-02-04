using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace CSVFileGenerator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                //// Example 1: Generate CSV from DataTable (most common method for DB data)
                //Console.WriteLine("Example 1: Generating CSV from DataTable...");
                //GenerateCsvFromDataTable();

                //// Example 2: Generate CSV from dictionaries
                //Console.WriteLine("\nExample 2: Generating CSV from dictionaries...");
                //GenerateCsvFromDictionary();

                // Example 3: Generate CSV from object list
                Console.WriteLine("\nExample 3: Generating CSV from object list...");
                GenerateCsvFromList();

                Console.WriteLine("\nAll CSV files were generated successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        /// <summary>
        /// Example of CSV generation from a DataTable (typical for DB queries)
        /// </summary>
        static void GenerateCsvFromDataTable()
        {
            // Simulate data from a database query
            var dataTable = new DataTable();
            dataTable.Columns.Add("Id", typeof(int));
            dataTable.Columns.Add("Nombre", typeof(string));
            dataTable.Columns.Add("Email", typeof(string));
            dataTable.Columns.Add("FechaRegistro", typeof(DateTime));
            dataTable.Columns.Add("Activo", typeof(bool));

            // Add example data (in a real case, this would come from the DB)
            dataTable.Rows.Add(1, "Juan Pérez", "juan@example.com", DateTime.Now.AddDays(-30), true);
            dataTable.Rows.Add(2, "María García", "maria@example.com", DateTime.Now.AddDays(-20), true);
            dataTable.Rows.Add(3, "Carlos López", "carlos@example.com", DateTime.Now.AddDays(-10), false);

            // Define headers (can be different from DataTable column names)
            var headers = new List<string> { "ID", "Nombre Completo", "Correo Electrónico", "Fecha de Registro", "Estado" };

            // Generate the CSV file
            var csvGenerator = new CsvGenerator();
            string filePath = "usuarios.csv";
            csvGenerator.GenerateFromDataTable(filePath, headers, dataTable);

            Console.WriteLine($"File generated: {filePath}");
        }

        /// <summary>
        /// Example of CSV generation from dictionaries
        /// </summary>
        static void GenerateCsvFromDictionary()
        {
            // Simulate data from a database query as dictionaries
            var data = new List<Dictionary<string, object>>
            {
                new Dictionary<string, object>
                {
                    { "Producto", "Laptop" },
                    { "Precio", 999.99m },
                    { "Stock", 15 },
                    { "Fecha", DateTime.Now }
                },
                new Dictionary<string, object>
                {
                    { "Producto", "Mouse" },
                    { "Precio", 25.50m },
                    { "Stock", 100 },
                    { "Fecha", DateTime.Now.AddDays(-5) }
                },
                new Dictionary<string, object>
                {
                    { "Producto", "Teclado" },
                    { "Precio", 75.00m },
                    { "Stock", 50 },
                    { "Fecha", DateTime.Now.AddDays(-10) }
                }
            };

            var headers = new List<string> { "Producto", "Precio", "Stock", "Fecha" };

            var csvGenerator = new CsvGenerator();
            string filePath = "productos.csv";
            csvGenerator.GenerateFromDictionary(filePath, headers, data);

            Console.WriteLine($"File generated: {filePath}");
        }

        /// <summary>
        /// Example of CSV generation from object list
        /// </summary>
        static void GenerateCsvFromList()
        {
            // Simulate data from a database query as objects
            var ventas = new List<Venta>
            {
                new Venta { Id = 1, Cliente = "Empresa A", Monto = 1500.00m, Fecha = DateTime.Now.AddDays(-5) },
                new Venta { Id = 2, Cliente = "Empresa B", Monto = 2300.50m, Fecha = DateTime.Now.AddDays(-3) },
                new Venta { Id = 3, Cliente = "Empresa C", Monto = 850.75m, Fecha = DateTime.Now.AddDays(-1) }
            };

            var headers = new List<string> { "ID Venta", "Cliente", "Monto", "Fecha Venta" };

            var csvGenerator = new CsvGenerator();
            string filePath = "ventas.csv";
            
            // Use a value selector to map object properties to headers
            csvGenerator.GenerateFromList(filePath, headers, ventas, (venta, header) =>
            {
                switch (header)
                {
                    case "ID Venta":
                        return venta.Id;
                    case "Cliente":
                        return venta.Cliente;
                    case "Monto":
                        return venta.Monto;
                    case "Fecha Venta":
                        return venta.Fecha;
                    default:
                        return null;
                }
            });

            Console.WriteLine($"File generated: {filePath}");
        }

        /// <summary>
        /// Example method to get data from a real database
        /// </summary>
        /// <param name="connectionString">Database connection string</param>
        /// <param name="query">SQL query</param>
        /// <returns>DataTable with the results</returns>
        static DataTable GetDataFromDatabase(string connectionString, string query)
        {
            var dataTable = new DataTable();

            using (var connection = new SqlConnection(connectionString))
            {
                using (var command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (var adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dataTable);
                    }
                }
            }

            return dataTable;
        }

        /// <summary>
        /// Example of how to use CsvGenerator with real database data
        /// </summary>
        static void GenerateCsvFromRealDatabase()
        {
            // NOTE: Uncomment and configure these values to use with a real database
            /*
            string connectionString = "Server=your_server;Database=your_database;User Id=your_user;Password=your_password;";
            string query = "SELECT Id, Nombre, Email, FechaRegistro, Activo FROM Usuarios";
            
            // Get data from the database
            DataTable dataTable = GetDataFromDatabase(connectionString, query);
            
            // Define custom headers
            var headers = new List<string> { "ID", "Nombre Completo", "Correo", "Fecha Registro", "Estado" };
            
            // Generate CSV
            var csvGenerator = new CsvGenerator();
            string filePath = "usuarios_db.csv";
            csvGenerator.GenerateFromDataTable(filePath, headers, dataTable);
            
            Console.WriteLine($"File generated from DB: {filePath}");
            */
        }
    }

    /// <summary>
    /// Example class to represent data
    /// </summary>
    public class Venta
    {
        public int Id { get; set; }
        public string Cliente { get; set; }
        public decimal Monto { get; set; }
        public DateTime Fecha { get; set; }
    }
}
