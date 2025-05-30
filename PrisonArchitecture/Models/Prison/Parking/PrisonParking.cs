namespace PrisonArchitecture.Models.Prison.Parking;

public class PrisonParking : BasicEntity
{
    public int AvailableSpaces { get; set; }
    Dictionary<string, Car> Cars { get; set; }

    private readonly Prison _prison;

    public void AddCar(Car car)
    {
        Cars.Add(car.LicensePlate, car);
    }

    public void RemoveCar(Car car)
    {
        Cars.Remove(car.LicensePlate);
    }
}