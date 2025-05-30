using NLog;

using Logger = PrisonArchitecture.Utilities.Logger;
using Microsoft.Extensions.DependencyInjection;
using PrisonArchitecture.Models.Prisoners;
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
        try
        {   //Logi są tam gdzie execi, czyli w debug, ciężko z ich przeniesieniem przez to, żę tam DDL się wywołuje
            LogManager.Setup().LoadConfigurationFromFile("NLog.config");
            //Test Sentences zrobić ...
            

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            //new MainForm().Show();
            Application.Run();
        }
        catch (Exception e)
        {
            Logger.Fatal( "Application crashed",e);
            throw;
        }
    }
}