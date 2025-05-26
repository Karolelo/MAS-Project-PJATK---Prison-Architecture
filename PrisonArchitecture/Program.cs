using NLog;
using PrisonArchitecture.DbContext;
using PrisonArchitecture.Interfaces;
using PrisonArchitecture.Models.Prison;
using PrisonArchitecture.Models.Prisoners;
using PrisonArchitecture.Models.Workers;
using PrisonArchitecture.Repos;
using PrisonArchitecture.Utilities;
using Logger = PrisonArchitecture.Utilities.Logger;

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

            /*//Tests
            Prison prison = new FederalPrison("Bronks",100);
            PrisonWorker prisonWorker = new Guard("Bla","asdad",DateTime.Now-TimeSpan.FromDays(1000));*/

            //Database seeding
            /*using (var dbContext = new MyDbContext())
            {
                IDatabaseSeeder databaseSeeder = new DatabaseSeeder(dbContext);
                databaseSeeder.SeedAsync().GetAwaiter().GetResult();
            }*/

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
        catch (Exception e)
        {
            Logger.Fatal( "Application crashed",e);
            throw;
        }
    }
}