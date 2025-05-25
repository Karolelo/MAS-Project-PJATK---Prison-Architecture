namespace PrisonArchitecture.Models.Share;

public class Address: BasicEntity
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
}