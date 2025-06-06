using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using PrisonArchitecture.Interfaces;
using PrisonArchitecture.Models.Prison.Parking;
using PrisonArchitecture.Models.Prisoners;
using PrisonArchitecture.Models.Share;
using PrisonArchitecture.Models.Workers;
using PrisonArchitecture.Repos;
using PrisonArchitecture.Utilities;
//Będzie to jedyne klasa która przy tworzeniu nie dodaje się automatycznie do bazy, ze wzgledu, że dużo 
//Jest customizacji i nie chce od razu więzienia zapsywać, mogę to zrobić ewentauknie metodą
namespace PrisonArchitecture.Models.Prison;
[Table("Prison")]
public abstract class Prison : BasicEntity
{
    [Required]
    public string Name { get; set; }
    public Address? Address { get; set; }
    [Range(0, 1000000)]
    public int Capacity { get; set; }
    public int NumberOfPrisoners {
        get => Prisoners.Count;   
    }

    public PrisonParking? Parking { get; set; } = null;
    public List<Prisoner> Prisoners { get; set; } = new List<Prisoner>();
    public List<Contract> Contracts { get; set; } = new List<Contract>();
    public List<Cell> Cells { get; set; } = new List<Cell>();
    protected Prison()
    {
        
    }
    protected Prison(string name, Address address, int capacity)
    {
        Name = name;
        Address = address;
        Capacity = capacity;
    }

    protected Prison(string name, int capacity)
    {
        Name = name;
        Capacity = capacity;
    }
    
    public abstract void AddPrisoner(Prisoner prisoner,bool assignToCell = true);
    public abstract void ReleasePrisoner(Prisoner prisoner);
    
    public abstract void CreateCell(int maxCapacity);
    public abstract void DestroyCell(Cell cell);
    
    public abstract void AssignPrisonerToCell(Prisoner prisoner,Cell cell);
    public abstract void ChangePrisonerCell(Prisoner prisoner,Cell cell,bool setNull = false);
    public abstract void AddContract(Contract contract);
    public abstract void RemoveContract(Contract contract);
    
    public abstract void DestroyPrisonWithCells();

    public virtual void HirePrisonWorker(PrisonWorker prisonWorker,int salary)
    {
        if (!Contracts.Select(e => e.PrisonWorker).Contains(prisonWorker))
        {
            new Contract(this,prisonWorker,salary);
        }
    }

    public virtual void FirePrisonWorker(PrisonWorker prisonWorker)
    {
        var contract = Contracts.FirstOrDefault(c => c.PrisonWorkerId == prisonWorker.Id);
        if (contract != null)
        {
            contract.Terminate();
        }
    }
    public override string ToString()
    {
        return $"Prison: {Name}\n" +
               $"Address: {(Address != null ? Address.ToString() : "No address")}\n" +
               $"Capacity: {Capacity}\n" +
               $"Number of Prisoners: {NumberOfPrisoners}\n" +
               $"Number of Cells: {Cells.Count}\n" +
               $"Number of Active Contracts: {Contracts.Count}";
    }
    
}    