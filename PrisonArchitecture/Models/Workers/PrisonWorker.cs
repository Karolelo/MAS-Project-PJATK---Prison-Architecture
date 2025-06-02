using PrisonArchitecture.DbContext;
using PrisonArchitecture.Models.Prison;

namespace PrisonArchitecture.Models.Workers;
public class PrisonWorker : PersonAbstract
{
    public Contract? Contract { get; private set; }
    
    public List<Group> Memberships { get; private set; } = new List<Group>(); // Grupy, do których należy
    public List<Group> Leaderships { get; private set; } = new List<Group>();
    public static int MinSalary { get; private set; } = 1000;
    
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

        if (Contract != null)
        {
            throw new ArgumentException("Worker already has contract");
        }
        Contract = contract;
        UpdateInDatabase();
    }

    public void RemoveContract()
    {
        if (Contract == null)
        {
            throw new ArgumentException("Worker doesn't have contract");
        }
        Contract.Terminate();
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
    
    public void AddMembership(Group group)
    {
        if (!Memberships.Contains(group))
        {
            Memberships.Add(group);
            UpdateInDatabase();
        }
    }

    public void AddLeadership(Group group)
    {
        if (!Leaderships.Contains(group))
        {
            Leaderships.Add(group);
            UpdateInDatabase();
        }
    }

    public void RemoveMembership(Group group)
    {
        Memberships.Remove(group);
        UpdateInDatabase();
    }

    public void RemoveLeadership(Group group)
    {
        Leaderships.Remove(group);
        UpdateInDatabase();
    }
    
    public override string ToString()
    {
        return $"PrisonWorker: {Name} {Surname}, DOB: {DateOfBirth.ToShortDateString()}";
    }
}