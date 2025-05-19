using PrisonArchitecture.Models.Prison;

namespace PrisonArchitecture.Models.Workers;

public class PrisonWorker : PersonAbstract
{
    private Contract? contract { get; set; }
    public int Salary { get; set; }
    
    private static int MinSalary { get; set; } = 1000;
    protected PrisonWorker(string name, string surname, DateTime dateOfBirth) 
        : base()  
    {
        Name = name;
        Surname = surname;
        DateOfBirth = dateOfBirth;
    }

    public void AddContract(Contract contract)
    {
        if (contract.Salary < MinSalary)
        {
            throw new ArgumentException($"Salary can't be less than {MinSalary}");
        }
        this.contract = contract;
        Salary = contract.Salary;
    }

    public void RemoveContract()
    {
        this.contract = null;
        Salary = 0;
    }
    

    public static void ChangeMinSalary(int newSalary)
    {
        if (newSalary < MinSalary || newSalary > (MinSalary * 2))
            throw new ArgumentException($"Minimal salary can't be less than {MinSalary} or more than {MinSalary * 2}");
    }
    
    public override string ToString()
    {
        return $"PrisonWorker: {Name} {Surname}, DOB: {DateOfBirth.ToShortDateString()}, Salary: {Salary}";
    }
}