using System.Diagnostics.Eventing.Reader;
using System.Globalization;
using System.Security.Cryptography;
using CsvHelper;
using Microsoft.EntityFrameworkCore;
using PrisonArchitecture.DbContext;
using PrisonArchitecture.Models.Prisoners;
using PrisonArchitecture.Models.Share;
using PrisonArchitecture.Utilities;

namespace PrisonArchitecture.Models.Prison;

public class FederalPrison: Prison
{
   private readonly Microsoft.EntityFrameworkCore.DbContext _context = DbContextProvider.Context;

   protected FederalPrison()
   {
   }

   public FederalPrison(string name, Address address, int capacity) : base(name, address, capacity)
   {
   }

   public FederalPrison(string name, int capacity) : base(name, capacity)
   {
   }

   public override void AddPrisoner(Prisoner prisoner, bool assignToCell = true)
    {
        ArgumentNullException.ThrowIfNull(prisoner);
    
        if (NumberOfPrisoners >= Capacity)
            throw new Exception("Prison is full");

        if (Prisoners.Contains(prisoner))
            throw new Exception("Prisoner already exists in this prison");
        
        try
        {
            Prisoners.Add(prisoner);
        
            if (assignToCell)
            {
                var cell = Cells.FirstOrDefault(c => c.MaxCapacity > c.Prisoners.Count);
                if (cell == null)
                    throw new Exception("No available cells");
                
                AssignPrisonerToCell(prisoner, cell);
            }
        
            _context.SaveChanges();
        }
        catch (Exception e)
        {
            Logger.Error("Error during adding prisoner to prison", e);
            throw;
        }
    }

    public override void ReleasePrisoner(Prisoner prisoner)
    {
        ArgumentNullException.ThrowIfNull(prisoner);
        
        if (!Prisoners.Contains(prisoner))
            throw new Exception("Prisoner aren't in this prison");
        
        if (prisoner.Cell != null)
        {
            ChangePrisonerCell(prisoner, prisoner.Cell, true);    
        }
        
        Prisoners.Remove(prisoner);
        prisoner.Prison = null;
        
        try 
        {
            _context.Remove(prisoner);
            _context.SaveChanges();
        }
        catch (Exception e)
        {
            Logger.Error("Error during releasing prisoner", e);
            throw;
        }
    }

    public override void CreateCell(int maxCapacity)
    {
        try
        {
            var cell = new Cell(maxCapacity, this);
            _context.Add(cell);
            _context.SaveChanges();
        }
        catch (Exception e)
        {
           Logger.Error("Error during creating cell", e);
           throw;
        }
    }

    public override void DestroyCell(Cell cell)
    {
        try
        {
            Cells.Remove(cell);
            _context.Remove(cell);
            _context.SaveChanges();
        }
        catch (Exception e)
        {
            Logger.Error("Error during destroying cell", e);
            throw;
        }
    }

    public override void AssignPrisonerToCell(Prisoner prisoner, Cell cell)
    {
        
        ArgumentNullException.ThrowIfNull(cell);
        ArgumentNullException.ThrowIfNull(prisoner);
        if (prisoner.Cell != null)
            throw new Exception("Prisoner already in cell");
        
        if (cell.MaxCapacity > cell.Prisoners.Count)
        {
            try
            {
                cell.Prisoners.Add(prisoner);
                prisoner.Cell = cell;
                _context.SaveChanges();
            }catch (Exception e)
            {
                Logger.Error("Error during assigning prisoner to cell", e);
                throw;
            }
        }
        else
        {
            Logger.Warning("Cell is full");
        } 
    }

    public override void ChangePrisonerCell(Prisoner prisoner, Cell cell, bool setNull = false)
    {
        ArgumentNullException.ThrowIfNull(cell);
        ArgumentNullException.ThrowIfNull(prisoner);
        ArgumentNullException.ThrowIfNull(prisoner.Cell);
        try 
        {
            if (setNull)
            {
                prisoner.Cell = null;
                _context.SaveChanges();
            }
            else
            {
                if (prisoner.Cell == cell)
                    return;

                prisoner.Cell.Prisoners.Remove(prisoner);
                AssignPrisonerToCell(prisoner, cell);
            }

            _context.SaveChanges();
        }
        catch (Exception e)
        {
            Logger.Error("Error during changing prisoner cell", e);
            throw;
        }
    }

    public override void DestroyPrisonWithCells()
    {
        if (Prisoners.Count > 0)
            throw new Exception("Cannot delete prison because it still has prisoners.");
        
        if (Contracts.Count > 0)
            throw new Exception("Cannot delete prison because it still has active contracts.");

        var context = DbContextProvider.Context;

        try
        {
            foreach (var cell in Cells.ToList())
            {
                DestroyCell(cell);
            }
            Address?.RemoveFromDatabase();
            context.Remove(this);
            context.SaveChanges(); 

            Logger.Info($"Prison '{Name}' has been successfully deleted from the database.");
        }
        catch (Exception e)
        {
            Logger.Error("Error during deleting prison", e);
            throw;
        }
    }


    public override void AddContract(Contract contract)
    {
        if (!Contracts.Contains(contract))
        {
            Contracts.Add(contract);
            _context.SaveChanges();
        }
    }

    public override void RemoveContract(Contract contract)
    {
        if (Contracts.Contains(contract))
        {
            Contracts.Remove(contract);
            _context.SaveChanges();
        }
    }
    
    public void ReportToFederalBureau(string filePath = "../../../FederalReports/FederalReport.csv")
    {
        try
        {

            using (var writer = new StreamWriter(filePath))
            using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {
                var prisonReport = new
                {
                    PrisonName = Name,
                    Capacity = Capacity,
                    NumberOfPrisoners = Prisoners.Count,
                    NumberOfCells = Cells.Count,
                    ActiveContracts = Contracts.Count
                };

                csv.WriteRecords(new[] { prisonReport });
                
                csv.NextRecord();
                
                var cellReports = Cells.Select(cell => new 
                {
                    CellId = cell.Id,
                    MaxCapacity = cell.MaxCapacity,
                    PrisonerCount = cell.Prisoners.Count
                });

                csv.WriteRecords(cellReports);
            }

            Logger.Info($"Report has been successfully generated at {filePath}");
        }
        catch (Exception e)
        {
            Logger.Error("Error during generating the report to federal bureau", e);
            throw;
        }
    }
}