using PrisonArchitecture.Models.Prisoners;
using PrisonArchitecture.Models.Share;

namespace PrisonArchitecture.Models.Prison;

public class HighSecurityPrison : Prison, IHighSecurityPrison
{
    public HighSecurityPrison(string name, Address address, int capacity) : base(name, address, capacity)
    {
    }

    public HighSecurityPrison(string name, int capacity) : base(name, capacity)
    {
    }

    public override void AddPrisoner(Prisoner prisoner, bool assignToCell = true)
    {
        if (!prisoner.TypesOfPrisoner.Contains(TypeOfPrisoner.DangerousPrisoner))
            throw new Exception("Prisoner isn't dangerous");
        
    }

    public override void ReleasePrisoner(Prisoner prisoner)
    {
        throw new NotImplementedException();
    }

    public override void CreateCell(int maxCapacity)
    {
        throw new NotImplementedException();
    }

    public override void DestroyCell(Cell cell)
    {
        throw new NotImplementedException();
    }

    public override void AssignPrisonerToCell(Prisoner prisoner, Cell cell)
    {
        throw new NotImplementedException();
    }

    public override void ChangePrisonerCell(Prisoner prisoner, Cell cell, bool setNull = false)
    {
        throw new NotImplementedException();
    }

    public override void AddContract(Contract contract)
    {
        throw new NotImplementedException();
    }

    public override void RemoveContract(Contract contract)
    {
        throw new NotImplementedException();
    }

    public void SetSecurityLevel()
    {
        throw new NotImplementedException();
    }
}