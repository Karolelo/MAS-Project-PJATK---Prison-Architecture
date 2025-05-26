namespace PrisonArchitecture.Models.Workers;

public class AdministrationWorker(string name, string surname, DateTime dateOfBirth) 
    : PrisonWorker(name, surname, dateOfBirth)
{
   
    public override string ToString()
    {
        return $"AdministrationWorker: {Name} {Surname}, DOB: {DateOfBirth.ToShortDateString()}, Salary: {Salary}";
    }
}