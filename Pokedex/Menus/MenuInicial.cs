using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pokedex.Menus;

internal class MenuInicial
{
    public static async Task Execute()
    {
        Console.WriteLine("Bem-Vindo A Central Pokemon!");
        Console.WriteLine("Digite o que deseja procurar:");
        Console.WriteLine("1 - Ver lista De Pokemons.");
        Console.WriteLine("2 - Procurar um pokemon.");
        Console.WriteLine("-1 - Sair");
        string opcao = Console.ReadLine();

        switch (opcao)
        {
            case "1":
                Console.Clear();
                await MenuListaPokemon.Execute();
                await MenuVoltarAoInicio.Execute();
                break;
            case "2":
                Console.Clear();
                await MenuProcurarPokemon.Execute();
                await MenuVoltarAoInicio.Execute();
                break;
            case "-1":
                Console.WriteLine("Bye, Bye!!!");
                break;
            default:
                Console.WriteLine("Opção inválida.");
                await MenuVoltarAoInicio.Execute();
                break;
        }
    }
}
