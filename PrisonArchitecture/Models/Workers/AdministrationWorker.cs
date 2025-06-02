namespace PrisonArchitecture.Models.Workers;

public class AdministrationWorker : PrisonWorker
{
    public AdministrationWorker(string name, string surname, DateTime dateOfBirth)
        : base(name, surname, dateOfBirth)
    {
    }

    public override string ToString()
    {
        return $"AdministrationWorker: {Name} {Surname}, DOB: {DateOfBirth.ToShortDateString()}";
    }
}