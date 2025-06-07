using NLog;

using Logger = PrisonArchitecture.Utilities.Logger;
using Microsoft.Extensions.DependencyInjection;
using PrisonArchitecture.Models.Prison;
using PrisonArchitecture.Models.Prison.Parking;
using PrisonArchitecture.Models.Prisoners;
using PrisonArchitecture.Models.Share;
using PrisonArchitecture.Models.Workers;
using PrisonArchitecture.Repos;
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
            /*Guard guard = new Guard("Jan", "Blabla", new DateTime(2010, 10, 10));
            Guard guard1 = new Guard("Karol", "Blabla", new DateTime(2010, 10, 10));
            var guard2 = guard.GetGunLicencesAndBecomeArmedGuard();
            var guard3 = guard1.GetGunLicencesAndBecomeArmedGuard(true);
            var list = new PrisonWorkersManagement().GetPrisonWorkers().OfType<ArmedGuard>();
            foreach (PrisonWorker worker in list)
            {
                Console.WriteLine(worker.Name);
            }*/
            /*HashSet<TypeOfPrisoner> hashSet = new HashSet<TypeOfPrisoner>();
            hashSet.Add(TypeOfPrisoner.DangerousPrisoner);
            hashSet.Add(TypeOfPrisoner.PsychiatricPrisoner);
            
            Prisoner prisoner1 = new Prisoner("Karol", "Kowalski", new DateTime(2010, 10, 10),hashSet);
            prisoner1.AddSentence(new Sentence("Zabicie",new DateTime(2010, 10, 10),10));
            Console.WriteLine(prisoner1);*/
            
            /*FederalHighSecurityPrison prison = new FederalHighSecurityPrison("Nowe", 100,3)
            {
                Address = new Address("Obrzezna", "Krakow", "11-111")
            };
            
            prison.CreateCell(4);
            prison.CreateCell(10);
            prison.CreateCell(30);
            prison.DestroyPrisonWithCells();*/
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            /*var context = DbContextProvider.Context;
            var prison = new FederalHighSecurityPrison("Nowe", 100, 3);
            var parking = new PrisonParking(prison, 40);
            var car = new Car("Merol","Asdadasd");
            parking.AddCar(car);
            Console.WriteLine(parking);
             parking.RemoveCar(car);
            Console.WriteLine(parking);*/
            /*Group group = new Group("Grupa");
            PrisonWorker worker = new Guard("Jan", "Kowalski", new DateTime(2010, 10, 10));
            PrisonWorker worker1 = new Guard("Karol", "Kowalski", new DateTime(2010, 10, 10));
            group.AddMember(worker);
            group.AddMember(worker1);
            Console.WriteLine(group);
            group.RemoveMember(worker);
            worker.AddLeadership(group);
            worker1.AddMembership(group);*/
            
            /*Guard worker = new Guard("SSSSn", "KowalASski", new DateTime(2010, 10, 10));
            worker.SaveToDatabase();
            worker.GetGunLicencesAndBecomeArmedGuard();
            Guard worker1 = new Guard("Karol", "Artion", new DateTime(2010, 10, 10));
            worker1.SaveToDatabase();
            worker1.GetGunLicencesAndBecomeArmedGuard();*/
            
            //PrisonWorkersManagement pwm = new PrisonWorkersManagement();
            //List<PrisonWorker> workers = pwm.GetPrisons().Select(e=>e.Contracts.Select(c=>c.PrisonWorker)).SelectMany(e=>e).ToList();
            //Console.WriteLine(workers.Count);
            Application.ApplicationExit += (sender, args) =>
            {
                DbContextProvider.Dispose();
                GC.Collect();  
                GC.WaitForPendingFinalizers(); 
            };
            
            ApplicationConfiguration.Initialize();
            new MainForm().Show();
            Application.Run();
        }
        catch (Exception e)
        {
            Logger.Fatal( "Application crashed",e);
            throw;
        }
    }
}