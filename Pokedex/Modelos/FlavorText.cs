using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Pokedex.Modelos;

internal class FlavorText
{
    [JsonPropertyName("flavor_text")]
    public string Text { get; set; }
    [JsonPropertyName("language")]
    public Language Language { get; set; }
    [JsonPropertyName("version")]
    public VersionTextPokemon Version { get; set; }
}
