using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Pokedex.Modelos;

internal class Abilities
{
    [JsonPropertyName("slot")]
    public int Slot { get; set; }
    [JsonPropertyName("ability")]
    public Ability ability { get; set; }
}
