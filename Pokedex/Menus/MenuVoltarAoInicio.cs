using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pokedex.Menus;

internal class MenuVoltarAoInicio
{
    public static async Task Execute()
    {
        Console.WriteLine("\n");
        Console.WriteLine("clique em qualquer tecla para voltar ao menu inicial");
        Console.ReadKey();
        Console.Clear();
        await MenuInicial.Execute();
    }
}
