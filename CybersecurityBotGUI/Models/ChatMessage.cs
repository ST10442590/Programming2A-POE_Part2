namespace CybersecurityBotGUI.Models
{
    // Represents a single message in the conversation history
    public class ChatMessage
    {
        public string Text { get; set; } = string.Empty;
        public bool IsBot { get; set; }
        public string SenderLabel { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.Now;

        // Sentiment detected from the user's message
        // Values: urgent, worried, frustrated, confused, curious, happy, neutral
        // Tints the bubble border colour via SentimentColorConverter

        public string Sentiment { get; set; } = "neutral";

        public string TimeLabel => Timestamp.ToString("HH:mm");
    }
}
