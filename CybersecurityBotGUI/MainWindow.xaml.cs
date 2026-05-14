using CybersecurityBotGUI.ViewModels;
using CybersecurityBotGUI.Views;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Input;

namespace CybersecurityBotGUI.Views;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;

    public MainWindow(string userName)
    {
        InitializeComponent();
        VoicePlayer.Play();
        _viewModel = new MainViewModel(userName);
        DataContext = _viewModel;
        _viewModel.Messages.CollectionChanged += Messages_CollectionChanged;
        Loaded += (_, _) => InputBox.Focus();
    }

    private void InputBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && _viewModel.SendCommand.CanExecute(null))
            _viewModel.SendCommand.Execute(null);
    }

    private void Messages_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Add)
            Dispatcher.BeginInvoke(() => ChatScroller.ScrollToBottom());
    }
}