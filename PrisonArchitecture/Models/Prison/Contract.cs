using PrisonArchitecture.Models.Workers;

namespace PrisonArchitecture.Models.Prison;

public class Contract : BasicEntity
{
    //public Prison _prison { get; set; }
    //public PrisonWorker _prisonWorker { get; set;}
    
    public Prison Prison { get; private set; }
    public PrisonWorker PrisonWorker { get; private set;}
    public int Salary { get; set; }
    public DateTime StartDate { get; set; }
    
    //Tutaj nie było innej opcji, niestety musiałem zrobić ten konstruktor, żeby EF mi zmapował encje
    protected Contract()
    {
        
    }
    public Contract(Prison prison, PrisonWorker prisonWorker, int salary) {
        this.Prison = prison;
        this.PrisonWorker = prisonWorker;
        this.Salary = salary;
        this.StartDate = DateTime.Now;
        
        Prison.AddContract(this);
        PrisonWorker.AddContract(this);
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