using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.InteropServices.JavaScript;
using PrisonArchitecture.Repos;

namespace PrisonArchitecture.Models.Workers;

public class Guard: PrisonWorker
{
    [NotMapped] // nie mapuje tego, bo było by to bez sensu 
    private static readonly HashSet<String> _usedLicences = new PrisonWorkersManagement().GetGunLicencesIds();

    public Guard(string name, string surname, DateTime dateOfBirth) :
        base(name, surname, dateOfBirth)
    {
    }
    public ArmedGuard GetGunLicencesAndBecomeArmedGuard(bool onlyForPistols = false)
    {
        string licences = null;
        do
        {
            licences = GenerateGunLicences(onlyForPistols);
        }
        while (!_usedLicences.Add(licences));

        var result = new ArmedGuard(this, licences,onlyForPistols);
        return result;
    }
    
    
    private string GenerateGunLicences(bool onlyForPistols = false)
    {
        var random = new Random();
        string letters = new string(Enumerable.Range(0, 2).Select(_ => (char)random.Next('A', 'Z' + 1)).ToArray());
        string numbers = string.Concat(Enumerable.Range(0, 8).Select(_ => random.Next(0, 10).ToString()));
        return $"{letters}{numbers}";
    }
    
    public override string ToString()
    {
        return $"Guard: {Name} {Surname}, DOB: {DateOfBirth.ToShortDateString()}";
    }
}