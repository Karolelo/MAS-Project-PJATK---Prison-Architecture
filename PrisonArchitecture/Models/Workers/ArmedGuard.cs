using System.Diagnostics.Contracts;

namespace PrisonArchitecture.Models.Workers;

public class ArmedGuard(string name, string surname, DateTime dateOfBirth, string gunLicences) 
    : PrisonWorker(name, surname, dateOfBirth)
{
    public string GunLicences { get; set; } = gunLicences;
    
    public ArmedGuard(Guard guard, String gunLicences) :
        this(guard.Name, guard.Surname, guard.DateOfBirth, gunLicences)
    {
        guard.RemoveFromDatabase();
        gunLicences = GunLicences;
        SaveToDatabase();
    }
    
}

public enum GunLicencesType
{
    OnlyPistols,
    AllGuns
}