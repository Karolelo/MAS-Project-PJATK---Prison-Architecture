using System.Diagnostics.Contracts;
using PrisonArchitecture.Utilities;

namespace PrisonArchitecture.Models.Workers;

public class ArmedGuard(string name, string surname, DateTime dateOfBirth) 
    : PrisonWorker(name, surname, dateOfBirth)
{
    public string GunLicenceId { get; private set; }
    public LicenceType? LicenceType { get; private set; }
    
    
    public ArmedGuard(Guard guard, string gunLicences, bool onlyForPistols = false) 
        : this(guard.Name, guard.Surname, guard.DateOfBirth)
    {
        guard.RemoveFromDatabase();
        GunLicenceId = gunLicences;
        SetGunLicences(onlyForPistols);
        SaveToDatabase();
    }

    public void SetGunLicences(bool onlyForPistols)
    {
        if (LicenceType.HasValue)
        {
            throw new InvalidOperationException("LicenceType is already set");
        }
        
        LicenceType = onlyForPistols ? Workers.LicenceType.Pistols : Workers.LicenceType.AllGuns;
    }

    public override string ToString()
    {
        return $"ArmedGuard: {Name} {Surname}, DOB: {DateOfBirth.ToShortDateString()}";
    }
}

public enum LicenceType
{
    Pistols,
    AllGuns
}