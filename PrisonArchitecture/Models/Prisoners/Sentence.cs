using PrisonArchitecture.Interfaces;
using PrisonArchitecture.Utilities;

namespace PrisonArchitecture.Models.Prisoners;

public class Sentence : BasicEntity, IDataBaseOperations
{
    public string Name { get; set; }
    public DateTime DateOfEstablishment { get; set; }
    public int LengthOfPenaalty { get; set; }

    public Sentence(string name, DateTime dateOfEstablishment, int lengthOfPenaalty)
    {
        Name = name;
        DateOfEstablishment = dateOfEstablishment;
        LengthOfPenaalty = lengthOfPenaalty;
        SaveToDatabase();
    }

    public void SaveToDatabase()
    {
        var context = DbContextProvider.Context;
        context.Add(this);
        context.SaveChanges();
    }

    public virtual void RemoveFromDatabase()
    {
        var context = DbContextProvider.Context;
        context.Remove(this);
        context.SaveChanges();
    }

    public virtual void UpdateInDatabase()
    {
        var context = DbContextProvider.Context;
        context.Update(this);
        context.SaveChanges();
    }
}