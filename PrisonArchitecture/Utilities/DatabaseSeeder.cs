using Microsoft.EntityFrameworkCore;
using PrisonArchitecture.DbContext;
using PrisonArchitecture.Interfaces;
using PrisonArchitecture.Models.Prison;
using PrisonArchitecture.Models.Share;
using PrisonArchitecture.Models.Workers;

namespace PrisonArchitecture.Utilities;

public class DatabaseSeeder(MyDbContext dbContext) : IDatabaseSeeder
{
    //W razie dropniecia bazy lb jej braku warto odkomentować await, żey migracja się sama stworzyła w naszej bazie
    public async Task SeedAsync()
    {
        await SeedPrisons();
        await SeedPrisonWorkers();
        await dbContext.SaveChangesAsync();
        //await dbContext.Database.MigrateAsync();
    }

    private async Task SeedPrisons()
    {
        var prisonPraska = new FederalPrison("Praski Areszt",100)
        {
            Address = new Address("Praski 123", "Szczecin", "00-000")
        };
        var prisonKolska = new FederalPrison("Kolski Osrodek wytrzezwien", 50)
        {
            Address = new Address("Kolska 456", "Krakow", "11-111")
        };
        var sluzeewskieWiezienie = new FederalPrison("Sluzewski zaklad karny", 10)
        {
            Address = new Address("Sluzewska 789", "Warszawa", "22-222")
        };
        await dbContext.AddRangeAsync(new List<Prison> 
        { 
            prisonPraska, prisonKolska, sluzeewskieWiezienie 
        });

    }

    private async Task SeedPrisonWorkers()
    {
        var prisonWorker1 = new AdministrationWorker("Piotr", "Zielinski", new DateTime(1988, 7, 10));
        var prisonWorker2 = new Guard("Katarzyna", "Wojcik", new DateTime(1992, 11, 5));
        
    }
}