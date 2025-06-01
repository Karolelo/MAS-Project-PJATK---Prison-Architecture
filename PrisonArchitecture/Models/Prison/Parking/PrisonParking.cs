using System.ComponentModel.DataAnnotations.Schema;
using PrisonArchitecture.Interfaces;
using PrisonArchitecture.Utilities;

namespace PrisonArchitecture.Models.Prison.Parking;

public class PrisonParking : BasicEntity,IDataBaseOperations
{
    public int AvailableSpaces { get; set; }
    [NotMapped]
    public Dictionary<string, Car> Cars => CarsList.ToDictionary(x => x.LicensePlate);

    public List<Car> CarsList { get; private set; }
    
    public int? IdPrison { get; set; }
    public Prison Prison { get; set; }
    protected PrisonParking()
    {
    }
    public PrisonParking(Prison prison,int places)
    {
        Prison = prison;
        IdPrison = prison.Id;
        AvailableSpaces = places;
        CarsList = new List<Car>();
        SaveToDatabase();
    }

    public Car FindCar(string licensePlate)
    {
        var car = CarsList.FirstOrDefault(x => x.LicensePlate == licensePlate);
        ArgumentNullException.ThrowIfNull(car, "Brak takiego samochodu na parkingu");
        return car;
    }
    public void AddCar(Car car)
    {
        if (CarsList.Count >= AvailableSpaces)
            throw new InvalidOperationException("Brak wolnych miejsc na parkingu");

        CarsList.Add(car);
        UpdateInDatabase();
    }
    
    public void RemoveCar(Car car)
    {
        CarsList.Remove(car);
        UpdateInDatabase();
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
        return $"PrisonParking: \n" +
               $"- Available Spaces: {AvailableSpaces}\n" +
               $"- Occupied Spaces: {CarsList.Count}\n" +
               $"- Cars Parked: {string.Join(", ", CarsList.Select(car => car.LicensePlate))}";
    }
}