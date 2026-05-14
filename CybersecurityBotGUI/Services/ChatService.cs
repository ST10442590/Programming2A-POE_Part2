using CybersecurityBotGUI.Models;

namespace CybersecurityBotGUI.Services
{
    // Core chatbot logic: keyword matching, random response selection, sentiment detection, memory recall, and conversation flow
    public class ChatService
    {
        private readonly UserMemory _memory;
        private readonly Random _rng = new();
        private string? _currentTopic;
        private int _currentResponseIndex;
        private int _followUpCount;

        public ChatService(UserMemory memory) => _memory = memory;

        // Full processing pipeline: validate → sentiment → follow-up → match → recall → format
        public string ProcessMessage(string rawInput)
        {
            if (string.IsNullOrWhiteSpace(rawInput))
                return "It looks like you didn't type anything. Please enter a question or keyword.";
            if (rawInput.Length > 400)
                return "Your message is a bit long (max 400 characters). Could you shorten it?";

            string normalised = rawInput.Trim().ToLowerInvariant();

            if (normalised is "help" or "?" or "menu")
                return ResponseLibrary.HelpText;

            var (sentiment, sentimentPrefix) = SentimentDetector.Detect(normalised);
            _memory.LastSentiment = sentiment;

            if (IsFollowUp(normalised) && _currentTopic != null)
                return sentimentPrefix + GetFollowUpResponse();

            TryExtractMemoryFact(normalised);

            string? conversational = MatchConversational(normalised);
            if (conversational != null) return sentimentPrefix + conversational;

            string? topicResponse = MatchTopic(normalised, out string? matchedTopic);
            if (topicResponse != null && matchedTopic != null)
            {
                _memory.RecordTopicVisit(matchedTopic);
                string recall = _memory.GetRecallHint();
                string recallStr = string.IsNullOrEmpty(recall) ? string.Empty : recall + "\n\n";
                string flowHint = BuildFlowHint(matchedTopic);
                return sentimentPrefix + recallStr + topicResponse + flowHint;
            }

            return sentimentPrefix + ResponseLibrary.Fallbacks[_rng.Next(ResponseLibrary.Fallbacks.Count)];
        }

        private static bool IsFollowUp(string input)
            => ResponseLibrary.FollowUpTriggers.Any(t => input.Contains(t));

        private string GetFollowUpResponse()
        {
            var entry = ResponseLibrary.Topics.FirstOrDefault(t => t.TopicLabel == _currentTopic);
            if (entry.Responses == null || entry.Responses.Count == 0)
                return "I don't have more details on that topic right now. Type 'help' to explore another!";

            _followUpCount++;
            _currentResponseIndex = (_currentResponseIndex + 1) % entry.Responses.Count;
            string response = entry.Responses[_currentResponseIndex];

            if (_followUpCount >= entry.Responses.Count)
            {
                _followUpCount = 0;
                response += $"\n\n That covers everything I have on {_currentTopic}. Type 'help' to explore another topic!";
            }
            return response;
        }

        private void TryExtractMemoryFact(string input)
        {
            var patterns = new (string Phrase, string Key)[]
            {
            ("interested in ", "interest"), ("i like ", "interest"),
            ("worried about ", "concern"), ("concerned about ", "concern"),
            ("scared of ",     "concern"), ("want to learn ", "interest"),
            ("need help with ","concern"), ("my problem is ", "concern"),
            };

            foreach (var (phrase, key) in patterns)
            {
                int idx = input.IndexOf(phrase, StringComparison.OrdinalIgnoreCase);
                if (idx < 0) continue;
                string value = input[(idx + phrase.Length)..].Trim().TrimEnd('.', '!', '?', ',');
                if (value.Length < 2 || value.Length > 60) continue;

                _memory.StoreFact(key, value);
                foreach (var topic in ResponseLibrary.Topics)
                    if (topic.Keywords.Any(kw => value.Contains(kw, StringComparison.OrdinalIgnoreCase)))
                    { _memory.FavouriteTopic = topic.TopicLabel; break; }
            }
        }

        private string? MatchConversational(string input)
        {
            foreach (var (keywords, responses) in ResponseLibrary.Conversational)
                if (keywords.Any(kw => input.Contains(kw, StringComparison.OrdinalIgnoreCase)))
                    return responses[_rng.Next(responses.Count)];
            return null;
        }

        private string? MatchTopic(string input, out string? matchedTopic)
        {
            foreach (var (keywords, responses, label) in ResponseLibrary.Topics)
            {
                if (!keywords.Any(kw => input.Contains(kw, StringComparison.OrdinalIgnoreCase)))
                    continue;
                if (_currentTopic != label)
                { _currentTopic = label; _currentResponseIndex = 0; _followUpCount = 0; }
                matchedTopic = label;
                return responses[_currentResponseIndex % responses.Count];
            }
            matchedTopic = null;
            return null;
        }

        private string BuildFlowHint(string topic)
        {
            var entry = ResponseLibrary.Topics.FirstOrDefault(t => t.TopicLabel == topic);
            if (entry.Responses?.Count <= 1) return string.Empty;

            var hints = new List<string>
        {
            "\n\n Type 'tell me more' for additional details on this topic.",
            "\n\n Want to go deeper? Type 'tell me more'.",
            "\n\n There's more to explore here — type 'tell me more' to continue.",
        };
            return hints[_rng.Next(hints.Count)];
        }
    }
}
