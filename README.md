Cybersecurity Awareness Assistant - PROG6221 POE Part 2

1. Module Information

Module: Programming 2A
Module Code: PROG6221
Student Name: Thabang Thamae
Student Number: ST10442590

Getting Started

1. Prerequisites
- .NET 8 SDK installed
- Windows operating system
- Visual Studio 2022

2. How to Run
1. Clone the repository
2. Open `CybersecurityBotGUI.sln` in Visual Studio
3. Press F5 to run
4. Enter your name on the splash screen
5. Start chatting!

3. Voice Greeting Setup (Optional)
3.1. Record a short WAV file
3.2. Suggested script: "Hello! Welcome to the Cybersecurity Awareness Bot."
3.3. Save as `greeting.wav`
3.4. Place in `bin/Debug/net8.0-windows/`

4. How to Use

| Action | What to type |
|--------|-------------|
| Ask about a topic | Type a keyword or click a chip |
| Get more detail | `tell me more` |
| Save your interest | `I'm interested in phishing` |
| Emergency help | `hacked` |
| See all topics | `help` |
| Clear the chat | Click Clear Chat |


5. Available Topics

| Keyword | Topic |
|---------|-------|
| `password` | Strong passwords and managers |
| `phishing` | Spotting phishing, smishing, vishing |
| `malware` | Viruses, ransomware, protection |
| `safe browsing` | HTTPS, VPNs, safe links |
| `2fa` | Two-factor auth and SIM-swap fraud |
| `social media` | Social media safety and privacy |
| `email` | Email safety and attachments |
| `identity` | Protecting your SA ID number |
| `shopping` | Safe online payments |
| `hacked` | Emergency response steps |

6. Project Structure

CybersecurityBotGUI/
	Models/
		ChatMessage.cs
		UserMemory.cs
	Services/
		ChatService.cs
		ResponseLibrary.cs
		SentimentDetector.cs
	ViewModels/
		MainViewModel.cs
	Views/
		SplashWindow.xaml
			SplashWindow.xaml.cs
		VoicePlayer.cs
	App.xaml
		App.xaml.cs
	AssemblyInfo.cs
	Converters.cs
	MainWindow.xaml
		Mainwindow.xaml.cs
	README.md
	
7. Features

| Feature | Description |
|---------|-------------|
|WPF GUI | Dark themed professional interface |
|Voice Greeting | Plays WAV file on launch |
|ASCII Art | Shield art on splash and sidebar |
|Memory & Recall | Remembers your interests and topics |
|Sentiment Detection | Detects 6 moods and adapts responses |
|Conversation Flow | Type 'tell me more' to go deeper |
|Random Responses | Multiple variants per topic |
|Emergency Topic | Hacked topic with SA bank numbers |
|Input Validation | Handles all invalid inputs gracefully |


8. Release History

Part 1: Console Chatbot
- Console application with ASCII art and typing effect
- Keyword matching across 9 cybersecurity topics
- Voice greeting WAV support
- Input validation and fallback responses
- GitHub Actions CI workflow

Part 2: GUI Chatbot
- Full WPF GUI with dark theme
- Splash screen with name entry and ASCII art
- Sentiment detection with 6 mood categories
- Memory and recall using generic Dictionary collections
- Conversation flow with tell me more cycling
- Random response variant selection
- MVVM architecture with delegate RelayCommand
- Emergency hacked topic with SA bank fraud lines

Part 2 Polish
- Expanded sentiment prefix variants
- Improved memory recall phrasing
- Memory status indicator in sidebar
- Message count in top bar
- ASCII art panel in sidebar

9. GitHub Actions CI

Runs automatically on every push:
- Restores NuGet dependencies
- Builds in Release mode
- Verifies compiled executable exists

10. References

- Pieterse, H. (2021). The cyber threat landscape in South Africa. AJIC.
  https://ajic.wits.ac.za/article/view/12938
- SABRIC: https://www.sabric.co.za
- SA Cybersecurity Hub: https://www.cybersecurityhub.gov.za
- SAFPS: https://www.safps.org.za
- SARS eFiling: https://efiling.sars.gov.za

11. Licence

Submitted as academic work for PROG6221 at the IIE / Varsity College.