using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Text.Json;

namespace Pokedex.Modelos;

internal class Pokemon
{

    [JsonPropertyName("name")]
    public string Nome { get; set; }
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("url")]
    public string Url { get; set; }
    [JsonPropertyName("sprites")]
    public Sprites Sprites { get; set; }
    [JsonPropertyName("weight")]
    public int Weight { get; set; }
    [JsonPropertyName("height")]
    public int Height { get; set; }
    [JsonPropertyName("abilities")]
    public List<Abilities> ListaDeAbilities{ get; set; }
    [JsonPropertyName("stats")]
    public List<Stats> Stats { get; set; }
    [JsonPropertyName("types")]
    public List<Types> Types { get; set; }

    public void AjeitarMedidas()
    {
        Weight = Weight/10;
        Height = Height*10;
    }

}
