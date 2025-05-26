using Microsoft.EntityFrameworkCore;
using PrisonArchitecture.DbContext;
using PrisonArchitecture.Interfaces;
using PrisonArchitecture.Models.Prison;
using PrisonArchitecture.Models.Workers;

namespace PrisonArchitecture.Repos;

public class PrisonWorkersManagement : IPrisonWorkersManagement
{
    private readonly MyDbContext _context = new MyDbContext();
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
            .ToList();
    }

    public ICollection<PrisonWorker> GetPrisonWorkers()
    {
        return Workers
            .AsTracking()
            .ToList();
    }

    public ICollection<PrisonWorker> GetPrisonWorkersWithoutJob()
    {
        return GetPrisonWorkers()
            .Where(e=>e.Contract==null)
            .ToList();
    }

   
}