using PrisonArchitecture.DbContext;
using PrisonArchitecture.Models.Prison;

namespace PrisonArchitecture.Models.Workers;
//TODO przemysłeć czy też tu dać metody odpowiedzialne za zakonczenie pracy itd czy tylko te z kontraktem 
public class PrisonWorker : PersonAbstract
{
    public Contract? Contract { get; private set; }
    public int Salary { get; private set; }
    public static int MinSalary { get; private set; } = 1000;

    private readonly Microsoft.EntityFrameworkCore.DbContext _context = new MyDbContext();
    protected PrisonWorker(string name, string surname, DateTime dateOfBirth) 
        : base()  
    {
        Name = name;
        Surname = surname;
        DateOfBirth = dateOfBirth;
    }

    public void AddContract(Contract contract)
    {
        /*if (this.Contract != null)
        {
            return;
        }*/
        if (contract.Salary < MinSalary)
        {
            throw new ArgumentException($"Salary can't be less than {MinSalary}");
        }

        if (Contract != null)
        {
            throw new ArgumentException("Worker already has contract");
        }
        Contract = contract;
        Salary = contract.Salary;
        _context.SaveChanges();
    }

    public void RemoveContract()
    {
        this.Contract = null;
        Salary = 0;
        _context.SaveChanges();
    }
    

    public static void ChangeMinSalary(int newSalary)
    {
        if (newSalary <= 0)
        {
            throw new ArgumentException("Salary must be positive");
        }
    
        if (newSalary < MinSalary || newSalary > (MinSalary * 2))
        {
            throw new ArgumentException($"Minimal salary must be between {MinSalary} and {MinSalary * 2}");
        }
    
        MinSalary = newSalary;
    }
    
    public override string ToString()
    {
        return $"PrisonWorker: {Name} {Surname}, DOB: {DateOfBirth.ToShortDateString()}, Salary: {Salary}";
    }
}