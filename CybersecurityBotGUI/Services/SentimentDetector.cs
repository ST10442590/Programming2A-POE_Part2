namespace CybersecurityBotGUI.Services
{
    // Advanced sentiment detection using a delegate-based rule list
    // Detects 6 moods; returns randomly varied empathetic prefixes
    // Satisfies the "use delegates" requirement
    public static class SentimentDetector
    {
        // Delegate type for sentiment keyword matching
        public delegate bool SentimentMatcher(string input);

        // Ordered (sentiment, matcher delegate) rule list — first match wins
        private static readonly List<(string Sentiment, SentimentMatcher Matcher)> SentimentRules = new()
        {
            ("urgent", input => input.ContainsAny("hacked","been hacked","stolen","fraud happened",
                                                       "just got scammed","my money","emergency","help!")),
            ("worried", input => input.ContainsAny("worried","scared","afraid","nervous","anxious",
                                                       "concern","concerned","fear","unsafe","vulnerable")),
            ("frustrated", input => input.ContainsAny("frustrated","annoyed","angry","fed up","sick of",
                                                       "tired of","hate","ridiculous","impossible",
                                                       "too complicated","don't understand","makes no sense")),
            ("confused", input => input.ContainsAny("confused","not sure","unclear","don't know",
                                                       "what does","i don't get","can you explain",
                                                       "lost","complicated","difficult to")),
            ("curious", input => input.ContainsAny("curious","wondering","how does","how do",
                                                       "tell me","explain","interested","want to know",
                                                       "can you tell","what happens","how can")),
            ("happy", input => input.ContainsAny("great","awesome","amazing","love it","excellent",
                                                       "fantastic","wonderful","happy","glad","excited",
                                                       "thank","helpful","perfect","brilliant")),
        };

        private static readonly Dictionary<string, List<string>> PrefixVariants =
            new(StringComparer.OrdinalIgnoreCase)
            {
                ["urgent"] = new List<string>
                {
                    "This sounds urgent — let's address it immediately. Here's what you need to do right now:\n\n",
                    "Stay calm — I'm here to help. Act on these steps straight away:\n\n",
                    "This is serious. Stop what you're doing and follow these steps immediately:\n\n",
                },
                ["worried"] = new List<string>
                {
                    "It's completely understandable to feel that way — many people share this concern. Let me help put your mind at ease.\n\n",
                    "Your worry shows you take this seriously — and that's already half the battle. Here's what you need to know:\n\n",
                    "Feeling concerned about cybersecurity is actually a healthy instinct. Let me walk you through this clearly.\n\n",
                    "You're right to be cautious. That vigilance will serve you well online. Here's some reassurance:\n\n",
                },
                ["frustrated"] = new List<string>
                {
                    "I hear you — this stuff can feel overwhelming. Let's break it down into simple, clear steps.\n\n",
                    "Totally understandable to feel that way. Let me make this as clear and simple as possible.\n\n",
                    "I'm sorry this has been frustrating. Let's tackle it step by step — I've got you covered.\n\n",
                },
                ["confused"] = new List<string>
                {
                    "No worries at all — let me explain this clearly from the beginning.\n\n",
                    "Great that you're asking — confusion is the first step to understanding. Let me clarify:\n\n",
                    "This topic confuses a lot of people. Let me break it down simply for you.\n\n",
                },
                ["curious"] = new List<string>
                {
                    "Great question! Learning about this is one of the best ways to stay protected.\n\n",
                    "Love the curiosity! Knowledge is your strongest cybersecurity tool.\n\n",
                    "Excellent — asking questions like this is exactly what keeps people safe online.\n\n",
                },
                ["happy"] = new List<string>
                {
                    "Wonderful — that positive energy is contagious! Here's what you should know:\n\n",
                    "Great to hear! Keep that enthusiasm — perfect mindset for learning cybersecurity.\n\n",
                    "Brilliant! Let me build on that good energy with some useful information:\n\n",
                },
            };

        private static readonly Random Rng = new();

        // Analyses input and returns (sentiment label, randomly chosen empathetic prefix)
        public static (string Sentiment, string Prefix) Detect(string normalisedInput)
        {
            foreach (var (sentiment, matcher) in SentimentRules)
                if (matcher(normalisedInput))
                    return (sentiment, GetRandomPrefix(sentiment));
            return ("neutral", string.Empty);
        }

        private static string GetRandomPrefix(string sentiment)
        {
            if (PrefixVariants.TryGetValue(sentiment, out var variants) && variants.Count > 0)
                return variants[Rng.Next(variants.Count)];
            return string.Empty;
        }
    }

    internal static class StringExtensions
    {
        public static bool ContainsAny(this string source, params string[] keywords)
            => keywords.Any(kw => source.Contains(kw, StringComparison.OrdinalIgnoreCase));
    }
}
