using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Text.Json;

namespace Pokedex.Modelos;

internal class TodosOsPokemons
{

    [JsonPropertyName("results")]
    public List<Pokemon> ListaDePokemon { get; set; }

    
    public void Mostrar()
    {
        foreach (var pokemon in ListaDePokemon)
        {
            Console.WriteLine(pokemon.Nome);
            Console.WriteLine($"Id:{pokemon.Id}");
            Console.WriteLine("\n");
            //Isso tem que ta em outro lugar
            //pokemon.Id = Int32.Parse(pokemon.Url.Split('/')[6]);
            //Console.WriteLine($"Id:{pokemon.Id}");
        }
    }
    
}

