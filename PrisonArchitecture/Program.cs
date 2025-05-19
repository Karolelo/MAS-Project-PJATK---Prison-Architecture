using PrisonArchitecture.Models.Prison;
using PrisonArchitecture.Models.Workers;
using PrisonArchitecture.Utilities;

namespace PrisonArchitecture;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();
        Application.Run(new Form1());
    }
}