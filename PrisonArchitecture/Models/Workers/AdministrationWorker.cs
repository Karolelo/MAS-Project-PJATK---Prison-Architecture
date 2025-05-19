namespace PrisonArchitecture.Models.Workers;

public class AdministrationWorker(string name, string surname, DateTime dateOfBirth, int salary) 
    : PrisonWorker(name, surname, dateOfBirth)
{
    
    public int GetSalary()
    {
        return Salary;
    }
    
    public override string ToString()
    {
        return $"AdministrationWorker: {Name} {Surname}, DOB: {DateOfBirth.ToShortDateString()}, Salary: {Salary}";
    }
}