using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using PrisonArchitecture.Models.Prisoners;
using PrisonArchitecture.Models.Share;
using PrisonArchitecture.Models.Workers;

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
    public List<Prisoner> Prisoners = new List<Prisoner>();
    List<Contract> PrisonWorkers = new List<Contract>();
    List<Cell> Cells = new List<Cell>();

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
    
    public abstract void CreateCell();
    public abstract void DestroyCell(int cellId);
    
    public abstract void AssignPrisonerToCell(Prisoner prisoner,Cell cell);
    public abstract void ChangePrisonerCell(Prisoner prisoner,Cell cell);
    public abstract void AddContract(Contract contract);
    public abstract void RemoveContract(Contract contract);

    public virtual void HirePrisonWorker(PrisonWorker prisonWorker,int salary)
    {
        if (!PrisonWorkers.Select(e => e.PrisonWorker).Contains(prisonWorker))
        {
            PrisonWorkers.Add(new Contract(this, prisonWorker, salary));
        }
    }

    public virtual void FirePrisonWorker(PrisonWorker prisonWorker)
    {
        PrisonWorkers.RemoveAll(e => e.PrisonWorker == prisonWorker);
    }
    
}    