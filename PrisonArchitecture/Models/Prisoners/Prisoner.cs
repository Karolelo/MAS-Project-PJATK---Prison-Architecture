namespace PrisonArchitecture.Models.Prisoners;

public class Prisoner(string name, string surname, DateTime dateOfBirth) : PersonAbstract()
{
    public string Name { get; set; } = name;
    public string Surname { get; set; } = surname;
    public DateTime DateOfBirth { get; set; } = dateOfBirth;
}