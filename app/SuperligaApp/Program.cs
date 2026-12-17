namespace SuperligaApp;

internal static class Program
{
    // Punctul de pornire al aplicatiei
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();   // stilul vizual Windows
        Application.Run(new MainForm());         // deschide fereastra principala
    }
}
