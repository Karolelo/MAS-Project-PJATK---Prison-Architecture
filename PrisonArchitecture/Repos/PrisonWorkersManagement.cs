using Microsoft.EntityFrameworkCore;
using PrisonArchitecture.DbContext;
using PrisonArchitecture.Interfaces;
using PrisonArchitecture.Models.Prison;
using PrisonArchitecture.Models.Workers;
using PrisonArchitecture.Utilities;

namespace PrisonArchitecture.Repos;

public class PrisonWorkersManagement : IPrisonWorkersManagement
{
    private readonly Microsoft.EntityFrameworkCore.DbContext _context = DbContextProvider.Context;
    private static  DbSet<Prison> Prisons;
    private static DbSet<PrisonWorker> Workers;

    public PrisonWorkersManagement()
    {
        Prisons = _context.Set<Prison>();
        Workers = _context.Set<PrisonWorker>();
    }

    public ICollection<Prison> GetPrisons()
    {
        return Prisons
            .AsTracking()
            .Include(e=>e.Contracts)
            .ToList();
    }

    public ICollection<PrisonWorker> GetPrisonWorkers()
    { 
        return _context.Set<PrisonWorker>()
            .Include(w => w.Contract)
            .ToList();
    }

    public ICollection<PrisonWorker> GetPrisonWorkersWithoutJob()
    {
        return GetPrisonWorkers()
            .Where(e=>e.Contract==null)
            .ToList();
    }
    //Tutaj chyba średnio
    public ICollection<PrisonWorker> GetPrisonWorkersFromPrison(Prison selectedPrison)
    {
        return GetPrisonWorkers()
            .Where(e => selectedPrison.Contracts.Contains(e.Contract))
            .ToList();
    }

   
}