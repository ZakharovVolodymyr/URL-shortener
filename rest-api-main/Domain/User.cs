using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace Domain;

public sealed record User(
    [property: JsonProperty("Login")] [property: JsonPropertyName("Login")] string? Login,
    [property: JsonProperty("Password")] [property: JsonPropertyName("Password")] string? Password)
{
    [JsonProperty("id")]
    [JsonPropertyName("id")]
    public int? Id { get; init; }
    
    [JsonProperty("isConfirmed")]
    [JsonPropertyName("isConfirmed")]
    public bool IsConfirmed { get; set; }

    public override string ToString() => $"{Id}. {Login} - {Password}";
}