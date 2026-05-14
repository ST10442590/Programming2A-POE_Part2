namespace CybersecurityBotGUI.Services
{
    // Central store of all predefined responses.
    // Each topic has 2-3 variants for random selection and follow-up cycling.
    // Uses generic List and Dictionary throughout.
    public static class ResponseLibrary
    {
        public static readonly List<(string[] Keywords, List<string> Responses, string TopicLabel)> Topics = new()
    {
        (
            new[] { "password", "passwords", "passphrase", "credential", "strong password", "password manager" },
            new List<string>
            {
                "PASSWORD SAFETY ESSENTIALS\n\n" +
                "Use at least 12–16 characters per password.\n" +
                "Mix uppercase, lowercase, numbers, and symbols.\n" +
                "Never reuse passwords across different accounts.\n" +
                "Use a password manager: Bitwarden (free) or 1Password.\n" +
                "Never use your name, ID number, or 'password123'.\n" +
                "Don't share passwords via email, WhatsApp, or phone.\n\n" +
                "PASSPHRASE TIP: 'BlueSky!Coffee#Joburg2026' is strong AND memorable.\n\n" +
                "Type 'tell me more' for password manager details.",

                "PASSWORD MANAGER GUIDE\n\n" +
                "A password manager generates and stores strong, unique passwords.\n" +
                "You only need to remember ONE master password.\n\n" +
                "TOP FREE OPTIONS:\n" +
                "Bitwarden  — open source, fully free, browser extension\n" +
                "KeePass    — offline, stored locally on your device\n\n" +
                "Enable 2FA on your password manager itself.\n" +
                "SA RISK: Criminals often guess passwords using social media info.",

                "HOW PASSWORDS GET STOLEN\n\n" +
                "Common methods criminals use:\n" +
                "Brute force   — automated tools trying millions of combinations\n" +
                "Dictionary    — trying common words, phrases, and variations\n" +
                "Phishing      — fake login pages that capture your real credentials\n" +
                "Data breaches — hackers steal entire password databases\n\n" +
                "Check if your email was breached: haveibeenpwned.com\n" +
                "Change any compromised passwords IMMEDIATELY."
            },
            "password"
        ),
        (
            new[] { "phishing", "phish", "scam email", "fake email", "spam", "smishing", "vishing", "scam" },
            new List<string>
            {
                "SPOTTING PHISHING ATTACKS\n\n" +
                "RED FLAGS:\n" +
                "Urgency: 'Your account closes in 24 hours!'\n" +
                "Suspicious sender: support@fnb-secure.co.za.ru\n" +
                "Generic greeting: 'Dear Valued Customer'\n" +
                "Links that don't match the official domain\n" +
                "Requests for your PIN, password, or ID number\n\n" +
                "Go directly to the official website — never click email links.\n" +
                "Call the institution on their official number to verify.\n\n" +
                "SA SPECIFIC: Watch for fake SARS refund emails and FNB/Absa alerts.",

                "SMISHING & VISHING (Phone Phishing)\n\n" +
                "SMISHING = SMS phishing — a text pretending to be your bank or SARS.\n" +
                "VISHING  = Voice phishing — a caller pretending to be your bank.\n\n" +
                "RULES:\n" +
                "Your REAL bank will NEVER ask for your PIN or OTP by phone.\n" +
                "SARS will never demand instant payment via vouchers or crypto.\n" +
                "Hang up and call back on the number printed on your card.\n" +
                "Report suspicious calls to your bank's fraud line immediately.",

                "THE ANATOMY OF A PHISHING EMAIL\n\n" +
                "What makes phishing emails convincing:\n" +
                "Official-looking logos copied from the real company\n" +
                "Urgent language: 'verify now or lose access forever'\n" +
                "A link that LOOKS correct but goes to a fake site\n" +
                "Requests for login credentials or ID numbers\n\n" +
                "HOVER over any link before clicking — check the real URL.\n" +
                "Paste suspicious links into virustotal.com to scan them."
            },
            "phishing"
        ),
        (
            new[] { "malware", "virus", "ransomware", "trojan", "spyware", "worm", "keylogger", "adware", "infected" },
            new List<string>
            {
                "UNDERSTANDING MALWARE\n\n" +
                "COMMON TYPES:\n" +
                "Virus — Attaches to files, spreads when opened\n" +
                "Ransomware — Encrypts your files, demands Bitcoin ransom\n" +
                "Spyware — Secretly records your activity and keystrokes\n" +
                "Trojan — Disguises as legit software, creates a back door\n" +
                "Worm — Self-replicates across networks automatically\n\n" +
                "HOW TO STAY PROTECTED:\n" +
                "Keep your OS and all software fully updated.\n" +
                "Install reputable antivirus (Malwarebytes, Windows Defender).\n" +
                "Back up data: 3 copies · 2 different media · 1 offsite/cloud.",

                "RANSOMWARE — SA FOCUS\n\n" +
                "Ransomware has hit SA hospitals, municipalities, and businesses.\n\n" +
                "HOW AN ATTACK UNFOLDS:\n" +
                "1. You click a malicious link or open a booby-trapped attachment.\n" +
                "2. Ransomware silently encrypts ALL your files.\n" +
                "3. A ransom note demands Bitcoin for the decryption key.\n\n" +
                "IF YOU'RE HIT:\n" +
                "Disconnect from the network IMMEDIATELY.\n" +
                "Do NOT pay the ransom.\n" +
                "Restore from your most recent clean backup.",

                "SIGNS YOUR DEVICE MAY BE INFECTED\n\n" +
                "Watch out for:\n" +
                "Sudden slowdown — malware using your processor\n" +
                "Unexpected pop-up ads — adware or browser hijacker\n" +
                "Programs opening by themselves\n" +
                "Your antivirus has been disabled\n\n" +
                "WHAT TO DO:\n" +
                "1. Run a full scan with Malwarebytes (free version).\n" +
                "2. Disconnect from the internet.\n" +
                "3. Change all passwords from a clean, separate device."
            },
            "malware"
        ),
        (
            new[] { "browsing", "website", "https", "http", "url", "link", "vpn", "public wifi", "safe browsing", "internet" },
            new List<string>
            {
                "SAFE BROWSING PRACTICES\n\n" +
                "Always check for HTTPS (padlock) before entering personal info.\n" +
                "Hover over links to preview the real destination URL first.\n" +
                "Keep your browser updated — each update patches security holes.\n" +
                "Install uBlock Origin (free) to block malicious ads and trackers.\n" +
                "Don't enter banking details on HTTP websites.\n\n" +
                "SUSPICIOUS LINK? Paste it into virustotal.com before clicking.\n" +
                "PUBLIC WI-FI RULE: Never do online banking without a VPN.",

                "VPN — WHAT IT IS AND WHY YOU NEED ONE\n\n" +
                "A VPN encrypts all your internet traffic, hiding it from hackers.\n\n" +
                "USE A VPN WHENEVER:\n" +
                "You're on public Wi-Fi (coffee shops, airports, malls).\n" +
                "Accessing work systems remotely.\n\n" +
                "TRUSTED FREE OPTIONS FOR SA USERS:\n" +
                "ProtonVPN  — zero-logs, SA servers, completely free tier\n" +
                "Windscribe — 10GB/month free, reliable\n\n" +
                "Avoid random free VPNs — many sell your browsing data."
            },
            "safe browsing"
        ),
        (
            new[] { "2fa", "two factor", "two-factor", "mfa", "otp", "authenticator", "sim swap", "multi factor", "verification" },
            new List<string>
            {
                "TWO-FACTOR AUTHENTICATION (2FA)\n\n" +
                "2FA adds a second proof of identity beyond just your password.\n" +
                "Even if a criminal steals your password, they still cannot log in.\n\n" +
                "TYPES FROM STRONGEST TO WEAKEST:\n" +
                "Hardware key (YubiKey) — most secure\n" +
                "Authenticator app (Authy, Google) — time-based codes\n" +
                "SMS OTP — convenient but SIM-swappable\n\n" +
                "Enable 2FA on: banking, email, social media, work systems.\n\n" +
                "SIM-SWAP WARNING: Rampant in South Africa.\n" +
                "Use an authenticator APP instead of SMS wherever possible.",

                "📱 SIM-SWAP FRAUD — THE FULL PICTURE\n\n" +
                "HOW CRIMINALS DO IT:\n" +
                "1. They collect your personal details from social media or phishing.\n" +
                "2. They visit a mobile store posing as you with a fake ID.\n" +
                "3. They get a new SIM with YOUR number — your SIM goes dead.\n" +
                "4. All your SMS OTPs now go to THEM — they drain your account.\n\n" +
                "HOW TO PROTECT YOURSELF:\n" +
                "Ask your carrier to add a USSD PIN for number porting.\n" +
                "Switch to an authenticator app (Authy, Microsoft Authenticator).\n" +
                "f your SIM suddenly goes dead — call your bank IMMEDIATELY."
            },
            "2fa"
        ),
        (
            new[] { "social media", "facebook", "instagram", "tiktok", "twitter", "whatsapp", "social engineering", "privacy", "linkedin" },
            new List<string>
            {
                "SOCIAL MEDIA SAFETY GUIDE\n\n" +
                "Set ALL profiles to PRIVATE.\n" +
                "Review friend/follow requests — fake accounts are very common.\n" +
                "Think before you post: location tags show when you're away.\n" +
                "Enable 2FA on every social media account.\n" +
                "Never share your ID number, home address, or financial details.\n" +
                "Don't click links in DMs — even from friends (hacked accounts).\n\n" +
                "Criminals study your profiles to craft personalised scams.\n" +
                "Less personal info online = much harder to target.",

                "SOCIAL ENGINEERING — MANIPULATION TACTICS\n\n" +
                "Social engineering exploits HUMAN psychology rather than technology.\n\n" +
                "COMMON TACTICS:\n" +
                "PRETEXTING — False identity: 'I'm from your bank's fraud team.'\n" +
                "BAITING — Promise of reward: 'You've won R5,000! Click here.'\n" +
                "URGENCY — Creates panic: 'Account suspended in 1 hour!'\n" +
                "AUTHORITY — Impersonates SARS, SAPS, or IT department.\n\n" +
                "GOLDEN RULE: Pause → Verify independently → Never act under pressure."
            },
            "social media"
        ),
        (
            new[] { "email", "attachment", "inbox", "macro", "invoice", "email safety" },
            new List<string>
            {
                "EMAIL SAFETY CHECKLIST\n\n" +
                "Verify the FULL email address — not just the display name.\n" +
                "Hover over links to preview the real URL before clicking.\n" +
                "Scan attachments with antivirus before opening anything.\n" +
                "SARS / your bank will NEVER ask for your PIN by email.\n" +
                "Never enable macros in Word or Excel from unknown senders.\n\n" +
                "SA SCAM: Fake SARS refund emails are extremely common.\n" +
                "SARS communicates ONLY via your eFiling portal.",

                "DANGEROUS EMAIL ATTACHMENT TYPES\n\n" +
                "NEVER open these from unknown senders:\n" +
                ".exe  .bat  .cmd — programs that run code immediately\n" +
                ".zip  .rar — archives that can conceal malware\n" +
                ".docm  .xlsm — Office files with macros\n" +
                ".js   .vbs — script files\n\n" +
                "GENERALLY SAFER (verify the sender first):\n" +
                ".pdf  .jpg  .png  .txt\n\n" +
                "GOLDEN RULE: If you weren't expecting it — do NOT open it."
            },
            "email"
        ),
        (
            new[] { "identity", "identity theft", "id number", "personal info", "data breach", "id fraud", "credit" },
            new List<string>
            {
                "PROTECTING YOUR SOUTH AFRICAN IDENTITY\n\n" +
                "Your SA ID number unlocks bank accounts, loans, and SIM cards.\n\n" +
                "HOW IDENTITY THEFT HAPPENS:\n" +
                "Data breaches at businesses storing your information\n" +
                "Sharing your ID photo on social media or WhatsApp\n" +
                "Phishing attacks tricking you into submitting personal details\n\n" +
                "PROTECTION STEPS:\n" +
                "Never share a photo of your ID document via any platform.\n" +
                "Check your credit report at TransUnion or Experian SA.\n" +
                "Register FREE protective listing at SAFPS: www.safps.org.za\n" +
                "If compromised: report to SAPS and your bank immediately."
            },
            "identity"
        ),
        (
            new[] { "online shopping", "shopping", "payment", "credit card", "debit card", "checkout", "buy online" },
            new List<string>
            {
                "SAFE ONLINE SHOPPING IN SOUTH AFRICA\n\n" +
                "Only shop on HTTPS sites — look for the padlock.\n" +
                "Stick to trusted SA retailers: Takealot, Woolworths, Pick n Pay.\n" +
                "Use a dedicated virtual card with a low spending limit.\n" +
                "Enable real-time SMS/email notifications for all transactions.\n" +
                "Always use 3D Secure (OTP your bank sends at checkout).\n" +
                "Never save your full card details on shopping websites.\n\n" +
                "SCAM ALERT: If any shop asks you to pay via EFT to a personal\n" +
                "account rather than a payment gateway — it's a SCAM."
            },
            "online shopping"
        ),
        (
            new[] { "hacked", "been hacked", "account hacked", "compromised", "data stolen", "money stolen", "fraud" },
            new List<string>
            {
                "🚨 EMERGENCY RESPONSE — SUSPECTED HACK\n\n" +
                "ACT IMMEDIATELY — every minute matters:\n\n" +
                "STEP 1: Change your password RIGHT NOW from a different device.\n" +
                "STEP 2: Enable 2FA immediately if not already active.\n" +
                "STEP 3: Check your email's 'Sent' and 'Rules' folders for changes.\n" +
                "STEP 4: Log out of all sessions everywhere.\n" +
                "STEP 5: Revoke access from any unknown apps.\n\n" +
                "IF BANKING IS INVOLVED — call 24/7 fraud lines:\n" +
                "FNB: 087 575 9444  |  Absa: 0800 111 155\n" +
                "Standard Bank: 0800 020 600  |  Nedbank: 0800 110 929\n\n" +
                "File a case with SAPS.\n" +
                "Report to SABRIC: www.sabric.co.za"
            },
            "hacked"
        ),
    };

        public static readonly Dictionary<string[], List<string>> Conversational =
            new(new KeywordArrayComparer())
        {
        {
            new[] { "how are you", "how are u", "hows it going", "you okay" },
            new List<string>
            {
                "I'm running perfectly! Firewalls up, patches current — ready to help you stay safe.",
                "All systems green! More importantly — how are YOUR cybersecurity habits?",
                "Operational and secure! Are your passwords strong and 2FA enabled?",
                "Doing great, thank you! Always better when I'm helping someone stay safe online."
            }
        },
        {
            new[] { "what is your purpose", "what do you do", "why are you here", "what are you" },
            new List<string>
            {
                "My purpose is to educate South African citizens about cyber threats — in plain, friendly language.",
                "I'm your personal online safety coach! Type 'help' to see all topics.",
                "I exist to help South Africans stay safe online. Cybercrime costs SA billions every year — I'm here to make sure you're not a victim."
            }
        },
        {
            new[] { "hello", "hi", "hey", "good morning", "good afternoon", "good evening", "howzit", "sawubona" },
            new List<string>
            {
                "Hello there! Ask me anything, or click a topic chip in the sidebar.",
                "Hey! Ready to boost your cyber-awareness?",
                "Howzit! I'm here to help you stay one step ahead of cybercriminals.",
                "Welcome! What cybersecurity topic can I help you with today?"
            }
        },
        {
            new[] { "thank you", "thanks", "dankie", "baie dankie", "siyabonga", "enkosi" },
            new List<string>
            {
                "You're welcome! Knowledge is your first line of defence.",
                "My pleasure! Staying informed really does make a difference.",
                "Glad I could help! In cybersecurity, awareness is everything.",
                "Always happy to help! The best security tool is an informed user."
            }
        },
        };

        public static readonly string[] FollowUpTriggers =
        {
        "tell me more", "give me another tip", "more info", "explain more",
        "another tip", "more details", "go on", "continue", "more please",
        "what else", "anything else", "keep going", "elaborate", "expand on that",
        "give me more", "next tip"
    };

        public static readonly string HelpText =
            "AVAILABLE TOPICS — click a chip or type a keyword:\n\n" +
            "password — Strong passwords & password managers\n" +
            "phishing — Spotting phishing, smishing & vishing\n" +
            "malware — Viruses, ransomware & protection\n" +
            "safe browsing — HTTPS, VPNs & safe links\n" +
            "2fa — Two-factor auth & SIM-swap fraud\n" +
            "social media — Social media safety & privacy\n" +
            "email — Email safety & dangerous attachments\n" +
            "identity — Protecting your SA ID number\n" +
            "shopping — Safe online payments & fraud prevention\n" +
            "hacked — Emergency response if you've been compromised\n\n" +
            "Try: 'How are you?' or 'What is your purpose?'\n" +
            "Say 'I'm interested in...' and I'll remember it!\n" +
            "Type 'tell me more' after any topic for additional details.";

        public static readonly List<string> Fallbacks = new()
    {
        "I'm not sure I understand. Could you try rephrasing? (Type 'help' for topic keywords.)",
        "That one is outside my knowledge base. Try typing 'help' to browse available topics.",
        "I couldn't match that query — type 'help' for a full list of topics I cover.",
        "Hmm, not sure about that. Type 'help' to see everything I can assist with.",
        "I didn't quite catch that. Try a keyword like 'phishing', 'password', or '2fa'."
    };
    }

    internal class KeywordArrayComparer : IEqualityComparer<string[]>
    {
        public bool Equals(string[]? x, string[]? y)
        {
            if (x == null && y == null) return true;
            if (x == null || y == null) return false;
            return x.SequenceEqual(y);
        }
        public int GetHashCode(string[] obj)
            => obj.Aggregate(0, (hash, s) => hash ^ s.GetHashCode());
    }
}
