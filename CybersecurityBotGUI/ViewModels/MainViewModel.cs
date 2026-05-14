using CybersecurityBotGUI.Models;
using CybersecurityBotGUI.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace CybersecurityBotGUI.ViewModels
{
    // MVVM ViewModel — binds UI to ChatService
    // Uses ObservableCollection, INotifyPropertyChanged, and delegate-based RelayCommand
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly ChatService _chatService;
        private readonly UserMemory _memory;
        private string _inputText = string.Empty;
        private string _sentimentLabel = "Neutral";
        private string _memoryStatus = "Empty";

        public MainViewModel(string userName)
        {
            _memory = new UserMemory { Name = userName };
            _chatService = new ChatService(_memory);
            Messages = new ObservableCollection<ChatMessage>();

            SendCommand = new RelayCommand(_ => SendMessage(), _ => !string.IsNullOrWhiteSpace(InputText));
            TopicCommand = new RelayCommand(topic => SendTopicChip(topic?.ToString() ?? ""));
            ClearCommand = new RelayCommand(_ => ClearChat());

            PostBotMessage($"Hello, {userName}! Welcome to the Cybersecurity Awareness Assistant.");
            PostBotMessage(
                "I'm here to help you stay safe online. You can:\n\n" +
                "Click any topic chip in the sidebar\n" +
                "Type a keyword (e.g. 'phishing', 'password', '2fa')\n" +
                "Tell me how you feel ('I'm worried about scams')\n" +
                "Type 'tell me more' to go deeper on any topic\n\n" +
                "Type 'help' to see the full topic list. Let's get started!"
            );
        }

        public ObservableCollection<ChatMessage> Messages { get; }

        public string InputText
        {
            get => _inputText;
            set { _inputText = value; OnPropertyChanged(); ((RelayCommand)SendCommand).RaiseCanExecuteChanged(); }
        }

        public string SentimentLabel
        {
            get => _sentimentLabel;
            set { _sentimentLabel = value; OnPropertyChanged(); }
        }

        public string MemoryStatus
        {
            get => _memoryStatus;
            set { _memoryStatus = value; OnPropertyChanged(); }
        }

        public int MessageCount => Messages.Count;
        public string UserDisplayName => _memory.Name;

        public ICommand SendCommand { get; }
        public ICommand TopicCommand { get; }
        public ICommand ClearCommand { get; }

        private void SendMessage()
        {
            string text = InputText.Trim();
            if (string.IsNullOrWhiteSpace(text)) return;
            InputText = string.Empty;
            var (sentiment, _) = SentimentDetector.Detect(text.ToLowerInvariant());
            PostUserMessage(text, sentiment);
            UpdateSentimentLabel(sentiment);
            PostBotMessage(_chatService.ProcessMessage(text), sentiment);
            UpdateMemoryStatus();
            OnPropertyChanged(nameof(MessageCount));
        }

        private void SendTopicChip(string topic)
        {
            if (string.IsNullOrWhiteSpace(topic)) return;
            PostUserMessage(topic, "neutral");
            PostBotMessage(_chatService.ProcessMessage(topic), "neutral");
            UpdateMemoryStatus();
            OnPropertyChanged(nameof(MessageCount));
        }

        private void PostUserMessage(string text, string sentiment) =>
            Messages.Add(new ChatMessage
            {
                Text = text,
                IsBot = false,
                SenderLabel = $" {_memory.Name}",
                Sentiment = sentiment
            });

        private void PostBotMessage(string text, string sentiment = "neutral") =>
            Messages.Add(new ChatMessage
            {
                Text = text,
                IsBot = true,
                SenderLabel = "CyberBot",
                Sentiment = sentiment
            });

        private void ClearChat()
        {
            Messages.Clear();
            string context = _memory.GetPersonalisedContext();
            PostBotMessage($"Chat cleared! Welcome back, {_memory.Name}.\n\n" +
                           (string.IsNullOrEmpty(context) ? "" : context + "\n") +
                           "What cybersecurity topic would you like to explore next?");
            OnPropertyChanged(nameof(MessageCount));
        }

        private void UpdateSentimentLabel(string sentiment) =>
            SentimentLabel = sentiment switch
            {
                "urgent" => "Urgent",
                "worried" => "Worried",
                "frustrated" => "Frustrated",
                "confused" => "Confused",
                "curious" => "Curious",
                "happy" => "Happy",
                _ => "Neutral"
            };

        private void UpdateMemoryStatus()
        {
            if (!string.IsNullOrEmpty(_memory.FavouriteTopic))
                MemoryStatus = $" {_memory.FavouriteTopic}";
            else if (_memory.HasMemory)
                MemoryStatus = "Active";
            else
                MemoryStatus = "Empty";
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    // ICommand implementation using Action and Func delegates
    // Satisfies the "use delegates" requirement
    public class RelayCommand : ICommand
    {
        private readonly Action<object?> _execute;
        private readonly Func<object?, bool>? _canExecute;

        public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;
        public void Execute(object? parameter) => _execute(parameter);
        public event EventHandler? CanExecuteChanged;
        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
