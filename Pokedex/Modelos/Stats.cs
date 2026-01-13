using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Pokedex.Modelos;

internal class Stats
{
    [JsonPropertyName("base_stat")]
    public int base_stat{ get; set; }
    [JsonPropertyName("stat")]
    public Ability Stat{ get; set; }
}
