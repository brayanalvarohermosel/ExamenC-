using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using digimonApi;
using digimonModels.Models;
using digimonService.Services;

namespace digimonFunctions.Functions
{
    public static class MenuFunctions
    {
        public static async Task SearchItem(ApiService service, List<SavedDigimon> saved)
        {
            Console.Write("Introduce el nombre o el id del digimon: ");
            string input = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("No puede estar vacío.\n");
                return;
            }

            SavedItem? digimon = await service.GetItemAsync(input);

            if (digimon == null)
            {
                Console.WriteLine("Digimon no encontrado.\n");
                return;
            }

            Console.WriteLine($"Nombre: {digimon.Nombre}");
         

            Console.Write("¿Quieres guardarlo en tu lista? (s/n)");
            string op = (Console.ReadLine() ?? "").Trim().ToLower();

            if (op == "s")
            {
                saved.Add(digimon);
                Console.WriteLine("Digimon guardado correctamente.");
            }
            else
            {
                Console.WriteLine("No guardado.");
            }
        }

        public static void ListItems(List<SavedDigimon> saved)
        {
            if (saved.Count == 0)
            {
                Console.WriteLine("No tienes Digimons guardados todavía.");
                return;
            }

            Console.WriteLine("=== ELEMENTOS GUARDADOS ===");

            for (int i = 0; i < saved.Count; i++)
            {
                var item = saved[i];
                Console.WriteLine($"{i + 1}. {item.Nombre} ({item.Nivel} - {item.Type} )");
            }
        }
    }
}