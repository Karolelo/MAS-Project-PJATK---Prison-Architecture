using PrisonArchitecture.Models.Prison;

namespace PrisonArchitecture.Models.Prisoners;

public class Prisoner : PersonAbstract
{
    public Prisoner(string name, string surname, DateTime dateOfBirth) : 
        base()
    {
        Name = name;
        Surname = surname;
        DateOfBirth = dateOfBirth;
    }

    public Cell? Cell { get; set; }
    public Prison.Prison? Prison { get; set; }
    
    public override string ToString()
    {
        return $"Prisoner: {Name} {Surname}, DOB: {DateOfBirth.ToShortDateString()}, Prison: {Prison?.Name}, Cell: {Cell?.Id}";
    }
}