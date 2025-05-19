using System.Security.Cryptography;
using PrisonArchitecture.DbContext;
using PrisonArchitecture.Models.Prisoners;
using PrisonArchitecture.Models.Share;

namespace PrisonArchitecture.Models.Prison;

public class FederalPrison(string name,int capacity) : Prison(name,capacity)
{
    private readonly Microsoft.EntityFrameworkCore.DbContext _context = new MyDbContext();
    
    public override void AddPrisoner(Prisoner prisoner,bool assignToCell = true)
    {
        if (prisoner == null)
            throw new ArgumentNullException(nameof(prisoner));
        
        if (base.NumberOfPrisoners >= base.Capacity)
            throw new Exception("Prison is full");
        try
        {
            _context.Add(prisoner);
            _context.SaveChanges();
        }
        catch (Exception e)
        {
            throw new Exception(e.Message);
        }
    }

    public override void ReleasePrisoner(Prisoner prisoner)
    {
        
    }

    public override void CreateCell()
    {
        throw new NotImplementedException();
    }

    public override void DestroyCell(int cellId)
    {
        throw new NotImplementedException();
    }

    public override void AssignPrisonerToCell(Prisoner prisoner, Cell cell)
    {
        throw new NotImplementedException();
    }

    public override void ChangePrisonerCell(Prisoner prisoner, Cell cell)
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
}