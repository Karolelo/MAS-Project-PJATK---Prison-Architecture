namespace PrisonArchitecture.Models.Workers;

public class Group : BasicEntity
{
    public String Name { get; set; }
    public PrisonWorker Leader { get; set; }
    public List<PrisonWorker> Members { get; set; }
    public List<String> Responsibilities { get; set; }

    protected Group()
    {
    }

    public Group(string name, PrisonWorker leader, List<PrisonWorker> members, List<string> responsibilities)
    {
        Name = name;
        Leader = leader;
        Members = members;
        Responsibilities = responsibilities;
    }

    public void AddResponsibility(String responsibility)
    {
        Responsibilities.Add(responsibility);
    }

    public void RemoveResponsibility(String responsibility)
    {
        Responsibilities.Remove(responsibility);
    }
}