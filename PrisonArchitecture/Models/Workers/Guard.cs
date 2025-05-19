using System.Runtime.InteropServices.JavaScript;

namespace PrisonArchitecture.Models.Workers;

public class Guard(string name, string surname, DateTime dateOfBirth) 
    : PrisonWorker(name, surname, dateOfBirth)
{
    public void GetGunLicences()
    {
        GenerateGunLicences();
    }
    
    
    private string GenerateGunLicences()
    {
        var random = new Random();
        string letters = new string(Enumerable.Range(0, 2).Select(_ => (char)random.Next('A', 'Z' + 1)).ToArray());
        string numbers = string.Concat(Enumerable.Range(0, 8).Select(_ => random.Next(0, 10).ToString()));
        return $"{letters}{numbers}";
    }

    public void RemoveFromDatabase()
    {
        throw new NotImplementedException();
    }

    
    public override string ToString()
    {
        return $"Guard: {Name} {Surname}, DOB: {DateOfBirth.ToShortDateString()}, Salary: {Salary}";
    }
}