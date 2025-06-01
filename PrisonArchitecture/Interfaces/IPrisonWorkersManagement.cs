using PrisonArchitecture.Models.Prison;
using PrisonArchitecture.Models.Workers;

namespace PrisonArchitecture.Interfaces;

public interface IPrisonWorkersManagement
{
    ICollection<Prison> GetPrisons();
    ICollection<PrisonWorker>  GetPrisonWorkers();
    ICollection<PrisonWorker> GetPrisonWorkersWithoutJob();
    ICollection<PrisonWorker> GetPrisonWorkersFromPrison(Prison selectedPrison);
    HashSet<string> GetGunLicencesIds();

}