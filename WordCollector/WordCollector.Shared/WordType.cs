using System.Text.Json.Serialization;

namespace WordCollector.Shared
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum WordType
    {
        Noun,
        Verb,
        Adjective,
        Adverb,
        Pronoun,
        Preposition,
        Interjection,
        Conjunction,
        Determiner
    }

    public class WordTypeEntry
    {
        public WordType Id { get; set; }
        public string Name { get; set; } = string.Empty; 
    }
}
