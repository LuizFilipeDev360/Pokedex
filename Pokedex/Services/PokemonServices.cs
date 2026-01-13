using Pokedex.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Pokedex.Services;

internal class PokemonServices
{
    public static async Task<Pokemon> IntegracaoPokemon(string numeroDoPokemon)
    {
        using (HttpClient client = new HttpClient())
        {
            try
            {
                string resposta = await client.GetStringAsync($"https://pokeapi.co/api/v2/pokemon/{numeroDoPokemon}");
                var pokemon = JsonSerializer.Deserialize<Pokemon>(resposta);

                return pokemon;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Temos um problema: {ex.Message}");
                return null;
            }

        }
    }
    
    public static async Task<TodosOsPokemons> IntegracaoTodosPokemons(int numeroDePokemon)
    {
        using (HttpClient client = new HttpClient())
        {
            try
            {
                string resposta = await client.GetStringAsync($"https://pokeapi.co/api/v2/pokemon?limit={numeroDePokemon}&offset=0");
                var todosPokemons = JsonSerializer.Deserialize<TodosOsPokemons>(resposta);
                if(todosPokemons is not null)
                {
                    foreach (var pokemon in todosPokemons.ListaDePokemon)
                    {
                        pokemon.Id = Int32.Parse(pokemon.Url.Split('/')[6]);
                    }
                }
                return todosPokemons;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Temos um problema: {ex.Message}");
                return null;
            }

        }
    }

    public static async Task<PokemonSpecies> IntegracaoPokemonSpecies(string numeroDoPokemon)
    {
        using (HttpClient client = new HttpClient())
        {
            try
            {
                string resposta = await client.GetStringAsync($"https://pokeapi.co/api/v2/pokemon-species/{numeroDoPokemon}");
                var pokemon = JsonSerializer.Deserialize<PokemonSpecies>(resposta);

                return pokemon;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Temos um problema: {ex.Message}");
                return null;
            }

        }
    }

}

/*
using (HttpClient client = new HttpClient())
{
    try
    {
        string resposta = await client.GetStringAsync($"https://pokeapi.co/api/v2/pokemon/{numeroDoPokemon}");
        var pokemon = JsonSerializer.Deserialize<Pokemon>(resposta)!;
        Console.WriteLine($"{pokemon.Id}-{pokemon.Nome}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Temos um problema: {ex.Message}");
    }

}

*/

/*
using (HttpClient client = new HttpClient())
{
    try
    {
        string resposta = await client.GetStringAsync($"https://pokeapi.co/api/v2/pokemon?limit=2&offset=0.");
        var pokemon = JsonSerializer.Deserialize<TodosOsPokemons>(resposta)!;

        pokemon.Mostrar();

    }
    catch (Exception ex)
    {
        Console.WriteLine($"Temos um problema: {ex.Message}");
    }

}
*/