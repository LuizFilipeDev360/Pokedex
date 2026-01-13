using Pokedex.Modelos;
using Pokedex.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pokedex.Menus;

internal class MenuListaPokemon
{
    public static async Task Execute()
    {
        Console.WriteLine("Digite o número de Pokemon na sua lista(até 386):");
        string entrada = Console.ReadLine();
        Console.Clear();
        int numeroDePokemons;
        if (int.TryParse(entrada, out numeroDePokemons))
        {
            if (numeroDePokemons < 387 && numeroDePokemons > 0)
            {
                TodosOsPokemons listaDePokemons = await PokemonServices.IntegracaoTodosPokemons(numeroDePokemons);
                if (listaDePokemons is not null)
                {
                    listaDePokemons.Mostrar();
                }
                else
                {
                    Console.WriteLine("Valor nulo");
                }
            }
            else
            {
                Console.WriteLine("Pokemon não encontrado");
            }
        }
        else
        {
            Console.WriteLine("Digite um valor númerico");
        }
    }
}
