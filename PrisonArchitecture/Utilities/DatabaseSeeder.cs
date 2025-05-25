using PrisonArchitecture.DbContext;
using PrisonArchitecture.Interfaces;
using PrisonArchitecture.Models.Prison;
using PrisonArchitecture.Models.Share;

namespace PrisonArchitecture.Utilities;

public class DatabaseSeeder(MyDbContext dbContext) : IDatabaseSeeder
{
    public async Task SeedAsync()
    {
        await SeedPrisons();
        await dbContext.SaveChangesAsync();
    }

    public async Task SeedPrisons()
    {
        var prisonPraska = new FederalPrison("Praski Areszt",100)
        {
            Address = new Address("Praski 123", "Praski", "00-000")
        };
        var prisonKolska = new FederalPrison("Kolski Osrodek wytrzezwien",50);
        var sluzeewskieWiezienie = new FederalPrison("Sluzewski zaklad karny", 10);
        await dbContext.AddRangeAsync(new List<Prison> { prisonPraska, prisonKolska, sluzeewskieWiezienie });
    }
}