using PrisonArchitecture.Interfaces;
using PrisonArchitecture.Utilities;

namespace PrisonArchitecture.Models.Prison.Parking;

public class Car : BasicEntity,IDataBaseOperations
{
    public string LicensePlate { get; set; }
    string Model { get; set; }
    string Color { get; set; }
    
    protected Car()
    {
    }
    public Car(string licensePlate, string model,string color)
    {
        LicensePlate = licensePlate;
        Model = model;
        Color = color;
        SaveToDatabase();
    }
    public void SaveToDatabase()
    {
        var context = DbContextProvider.Context;
        context.Add(this);
        context.SaveChanges();
    }

    public void RemoveFromDatabase()
    {
        var context = DbContextProvider.Context;
        context.Remove(this);
        context.SaveChanges();
    }

    public void UpdateInDatabase()
    {
        var context = DbContextProvider.Context;
        context.Update(this);
        context.SaveChanges();
    }

    public override string ToString()
    {
        return $"Car Model: {Model}, License Plate: {LicensePlate}";
    }
}