using PrisonArchitecture.Models.Prisoners;

namespace PrisonArchitecture.Models.Prison;

public class Cell : BasicEntity
{
    public int MaxCapacity { get; set; }
    public Prison Prison { get; set; }
    public List<Prisoner> Prisoners { get; set; }

    public override string ToString()
    {
        return $"Cell Id: {Id}, Max Capacity: {MaxCapacity}, Prison: {Prison?.Name}, Prisoners Count: {Prisoners?.Count ?? 0}";
    }
}