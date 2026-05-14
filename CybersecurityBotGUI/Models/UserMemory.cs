namespace CybersecurityBotGUI.Models
{
    // Stores everything the chatbot remembers about the current user
    // Implements Memory and Recall using generic Dictionary and List collections
    public class UserMemory
    {
        public string Name { get; set; } = string.Empty;
        public string? FavouriteTopic { get; set; }
        public string LastSentiment { get; set; } = "neutral";

        // General purpose key-value fact store
        public Dictionary<string, string> Facts { get; } =
            new(StringComparer.OrdinalIgnoreCase);

        // Tracks visit count per topic
        public Dictionary<string, int> TopicFrequency { get; } =
            new(StringComparer.OrdinalIgnoreCase);

        // Ordered topic visit history for conversation continuity
        public List<string> TopicHistory { get; } = new();

        // Records a topic visit and updates FavouriteTopic
        public void RecordTopicVisit(string topic)
        {
            TopicFrequency[topic] = TopicFrequency.TryGetValue(topic, out int c) ? c + 1 : 1;
            if (TopicHistory.Count == 0 || TopicHistory[^1] != topic)
                TopicHistory.Add(topic);
            FavouriteTopic = TopicFrequency.OrderByDescending(kv => kv.Value).First().Key;
        }

        // Stores a user fact and optionally updates FavouriteTopic
        public void StoreFact(string key, string value) => Facts[key] = value;

        // Returns a randomly varied recall hint referencing stored memory
        // Returns empty string if nothing is stored yet
        public string GetRecallHint()
        {
            if (!string.IsNullOrEmpty(FavouriteTopic))
            {
                var hints = new List<string>
                {
                    $"(Since you've been asking about {FavouriteTopic}, this is especially relevant.) ",
                    $"(I remember you're interested in {FavouriteTopic} — you'll find this useful.) ",
                    $"(As someone focused on {FavouriteTopic}, keep this in mind too.) ",
                };
                return hints[new Random().Next(hints.Count)];
            }
            if (Facts.TryGetValue("concern", out string? concern) && !string.IsNullOrEmpty(concern))
                return $"(Given your concern about {concern}, here's something important.) ";
            if (Facts.TryGetValue("interest", out string? interest) && !string.IsNullOrEmpty(interest))
                return $"(Since you mentioned interest in {interest}, this should help.) ";
            return string.Empty;
        }

        // Returns a personalised context string for the clear-chat greeting
        public string GetPersonalisedContext()
        {
            if (TopicHistory.Count >= 2)
                return $"We've covered {TopicHistory.Count} topics so far. ";
            if (!string.IsNullOrEmpty(FavouriteTopic))
                return $"You seem most interested in {FavouriteTopic}. ";
            return string.Empty;
        }

        public bool HasMemory => Facts.Count > 0 || TopicFrequency.Count > 0;
    }
}
