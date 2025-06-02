using PrisonArchitecture.DbContext;
using PrisonArchitecture.Models.Workers;
using PrisonArchitecture.Utilities;

namespace PrisonArchitecture.Models.Prison;

public class Contract : BasicEntity
{
    //public Prison _prison { get; set; }
    //public PrisonWorker _prisonWorker { get; set;}
    //TODO pomysleć nad zmiana tych id na coś innego
    public int PrisonId { get; set; }
    public int PrisonWorkerId { get; set; }
    public Prison Prison { get; private set; }
    public PrisonWorker PrisonWorker { get; private set;}
    public int Salary { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    private readonly Microsoft.EntityFrameworkCore.DbContext _context = DbContextProvider.Context;
    protected Contract()
    {
        
    }
    public Contract(Prison prison, PrisonWorker prisonWorker, int salary) {
        
        Prison = prison;
        PrisonWorker = prisonWorker;
        Salary = salary;
        StartDate = DateTime.Now;
        PrisonId = prison.Id;
        PrisonWorkerId = prisonWorker.Id;
        
        prisonWorker.AddContract(this);
        Prison.AddContract(this);
        _context.SaveChanges();
        
    }
    //TODO spytać czy to jest okey 
    public void Terminate()
    {
        _context.Remove(this);
        _context.SaveChanges();
    }
    
    public override string ToString()
    {
        return "Contract{" +
               "prison=" + Prison.Name +
               ", prisonWorker=" + PrisonWorker.Name +
               ", salary=" + Salary +
               ", startDate=" + StartDate +
               '}';
    }
}