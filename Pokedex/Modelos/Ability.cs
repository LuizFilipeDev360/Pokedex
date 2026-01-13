using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Pokedex.Modelos;

internal class Ability
{
    [JsonPropertyName("name")]
    public string Nome { get; set; }
    [JsonPropertyName("url")]
    public string Url { get; set; }
}
