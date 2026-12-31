using RFIDInventario.Server.Data;
using RFIDInventario.Server.Models;
using static RFIDInventario.Server.Models.FileParams;

namespace RFIDInventario.Server.Services
{
    public class ProductoService(AppDbContext context) : ICarga
    {
        private readonly AppDbContext _context = context;

        public void CargaCsv(string filePath, string fileSeparator, List<FileParam> fileParams)
        {
            // Verificar que el archivo existe
            if (!File.Exists(filePath))
            {
                Console.WriteLine("El archivo no existe.");
                return;
            }

            var lines = File.ReadLines(filePath);
            var productos = new List<Producto>();

            for (int i = 1; i < lines.Count(); i++)
            {
                Dictionary<string, string> dictionary = [];
                var line = lines.ElementAt(i);
                var parts = line.Split(fileSeparator);

                if (parts.Length != 24)
                {
                    Console.WriteLine($"La línea no tiene el formato esperado: {line}");
                    continue;
                }

                Console.WriteLine(line);
                foreach (var item in fileParams.AsParallel())
                {
                    dictionary[item.ColumnName] = parts[item.Position];
                }

                var producto = new Producto
                {
                    Codigo = (string)dictionary["Codigo"],
                    Nombre = (string)dictionary["Nombre"],
                    Categoria = (string)dictionary["Categoria"]
                };

                productos.Add(producto);
            }

            if (productos.Count > 0)
            {
                _context.RemoveRange(_context.InventarioTeorico);
                _context.RemoveRange(_context.Productos);
                _context.AddRange(productos);
                _context.SaveChanges();
                Console.WriteLine("Datos cargados correctamente.");
            }
            else
            {
                Console.WriteLine("No se encontraron datos para cargar.");
            }
        }
    }
}
