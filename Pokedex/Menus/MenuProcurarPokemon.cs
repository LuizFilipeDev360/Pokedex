using Pokedex.Modelos;
using Pokedex.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pokedex.Menus;

internal class MenuProcurarPokemon
{
    public static async Task Execute()
    {
        Console.WriteLine("Digite o Id(até 386) ou o Nome do Pokemon(Só até a terceira geração):");
        var entrada = Console.ReadLine();
        Console.Clear();

        Pokemon pokemon = await PokemonServices.IntegracaoPokemon(entrada);
        if (pokemon.Id < 387)
        {
            pokemon.AjeitarMedidas();
            PokemonSpecies pokemonSpecies = await PokemonServices.IntegracaoPokemonSpecies(entrada);

            if (pokemon is not null)
            {
                Console.WriteLine($"{pokemon.Id}-{pokemon.Nome}");
                Console.WriteLine(pokemon.Sprites.Front_default);
                Console.WriteLine($"Weight-{pokemon.Weight} kg |||| Height-{pokemon.Height} cm");
                Console.WriteLine("\n");

                Console.WriteLine("Type(s):");
                foreach (var types in pokemon.Types)
                {
                    Console.WriteLine(types.Type.Nome);
                }
                Console.WriteLine("\n");

                foreach (var text in pokemonSpecies.FlavorTextEntries)
                {
                    if (text.Language.Nome == "en" && text.Version.Nome == "leafgreen")
                    {
                        Console.WriteLine(text.Text);
                        break;
                    }
                }
                Console.WriteLine("\n");

                Console.WriteLine("Abilities:");
                foreach (var abilities in pokemon.ListaDeAbilities)
                {
                    Console.WriteLine(abilities.ability.Nome);
                }
                Console.WriteLine("\n");

                foreach (var stats in pokemon.Stats)
                {
                    Console.WriteLine($"{stats.Stat.Nome}-{stats.base_stat}");
                }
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
}
