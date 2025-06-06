using System.ComponentModel.DataAnnotations;
using PrisonArchitecture.Models.Prisoners;
using PrisonArchitecture.Models.Share;

namespace PrisonArchitecture.Models.Prison;

public class FederalHighSecurityPrison : FederalPrison, IHighSecurityPrison
{
    protected FederalHighSecurityPrison()
    {
    }

    public FederalHighSecurityPrison(string name, Address address, int capacity,int securityLevel) : base(name, address, capacity)
    {
        _securityLevel = securityLevel;
    }

    public FederalHighSecurityPrison(string name, int capacity,int securityLevel) : base(name, capacity)
    {
        _securityLevel = securityLevel;
    }

    [Range(1, 5)]
    private int _securityLevel;
    public void SetSecurityLevel(int level)
    {
        if (level < 1 || level > 5)
            throw new Exception("Security level must be between 1 and 5");
        _securityLevel = level;
    }

    public override void AddPrisoner(Prisoner prisoner, bool assignToCell = true)
    {
        if (!prisoner.TypesOfPrisoner.Contains(TypeOfPrisoner.DangerousPrisoner))
            throw new Exception("Prisoner isn't dangerous");
        
        if(prisoner.LevelOfDanger > _securityLevel)
            throw new Exception("Prisoner is too dangerous");
        base.AddPrisoner(prisoner, assignToCell);
    }
}