using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Pokedex.Modelos;

internal class Sprites
{

    [JsonPropertyName("front_default")]
    public string Front_default { get; set; }

}
