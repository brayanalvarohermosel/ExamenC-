using digimonApi.Services;
using digimonFunctions.Functions;
using digimonModels.Models;

namespace digimonApi
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var service = new ApiService();
            var savedList = new List<SavedDigimon>();

            string opcion;

            do
            {
                Console.WriteLine("=== MENU ===");
                Console.WriteLine("1. Buscar Digimon por nombre");
                Console.WriteLine("2. Listar guardadosListar mis Digimon guardados");
                Console.WriteLine("3. Salir");
                
                opcion = Console.ReadLine()?.Trim() ?? "";

                switch (opcion)
                {
                    case "1":
                        await MenuFunctions.SearchItem(service, savedDigimon);
                        break;

                    case "2":
                        MenuFunctions.ListItems(savedDigimon);
                        break;

                    case "3":
                        Console.WriteLine("Saliendo...");
                        break;

                    default:
                        Console.WriteLine("Opción incorrecta.");
                        break;
                }

                Console.WriteLine();
            }
            while (opcion != "3");
        }
    }
}