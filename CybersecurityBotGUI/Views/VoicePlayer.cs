namespace CybersecurityBotGUI.Views
{
    public static class VoicePlayer
    {
        public static void Play()
        {
            try
            {
                string path = System.IO.Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory, "greeting.wav");
                if (!System.IO.File.Exists(path)) return;
                new System.Media.SoundPlayer(path).Play();
            }
            catch { }
        }
    }
}
