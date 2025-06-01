using PrisonArchitecture.Interfaces;
using PrisonArchitecture.Utilities;

namespace PrisonArchitecture.Models.Share;

public class Address: BasicEntity,IDataBaseOperations
{
    public string Street { get; set; } 
    public string City { get; set; } 
    public string Zip { get; set; }
    
    protected Address()
    {
    }

    public Address(string street, string city, string zip)
    {
        Street = street;
        City = city;
        Zip = zip;
    }

    public override string ToString()
    {
        return $"Address: {Street}, {City}, {Zip}";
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