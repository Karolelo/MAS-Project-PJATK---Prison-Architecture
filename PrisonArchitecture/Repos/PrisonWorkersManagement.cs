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

    public PrisonWorkersManagement()
    {
        Prisons = _context.Set<Prison>();
    }

    public ICollection<Prison> GetPrisons()
    {
        return Prisons
            .AsTracking()
            .Include(e => e.Contracts)
            .ThenInclude(c => c.PrisonWorker)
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
    public ICollection<PrisonWorker> GetPrisonWorkersFromPrison(Prison selectedPrison)
    {
        return GetPrisonWorkers()
            .Where(e => selectedPrison.Contracts.Contains(e.Contract))
            .ToList();
    }

    public HashSet<string> GetGunLicencesIds()
    {
        return _context.Set<PrisonWorker>().OfType<ArmedGuard>().Select(e => e.GunLicenceId).ToHashSet();
    }
}