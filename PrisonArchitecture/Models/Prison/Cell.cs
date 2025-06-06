using System.ComponentModel.DataAnnotations;
using PrisonArchitecture.Interfaces;
using PrisonArchitecture.Models.Prisoners;

namespace PrisonArchitecture.Models.Prison;
//Nie tworzymy tutaj tylko w wiezieniu
//Przynajmiej tak założyłem
//Są metody w wiezieniu do tworzenia
public class Cell : BasicEntity
{
    [Required]
    [Range(1, 6)]
    public int MaxCapacity { get; set; }

    public Prison Prison { get; set; }
    public List<Prisoner> Prisoners { get; set; } = new List<Prisoner>();

    protected Cell()
    {
    }
    public Cell(int maxCapacity,Prison prison)
    {
        MaxCapacity = maxCapacity;
        Prison = prison;
    }
    public override string ToString()
    {
        return $"Cell Id: {Id}, Max Capacity: {MaxCapacity}, Prison: {Prison?.Name}, Prisoners Count: {Prisoners?.Count ?? 0}";
    }
}