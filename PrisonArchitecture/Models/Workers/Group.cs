using System;
using System.Collections.Generic;
using System.Linq;
using PrisonArchitecture.Interfaces;
using PrisonArchitecture.Utilities;

namespace PrisonArchitecture.Models.Workers;

public class Group : BasicEntity,IDataBaseOperations
{
    public string Name { get; set; }
    public List<PrisonWorker> Members { get; set; } = new List<PrisonWorker>();
    public List<PrisonWorker> Leaders { get; set; } = new List<PrisonWorker>();
    
    public List<String> Responsibilities { get; set; } = new List<String>();

    public Group(string name)
    {
        Name = name;
        SaveToDatabase();
    }
    public void AddMember(PrisonWorker person)
    {
        if (!Members.Contains(person))
        {
            Members.Add(person);
        }
        UpdateInDatabase();
    }
    
    public void AddLeader(PrisonWorker person)
    {
        if (!Members.Contains(person))
        {
            throw new InvalidOperationException("Person must be a member of the group to become a leader.");
        }
        if (Leaders.Contains(person))
        {
            throw new InvalidOperationException("The person is already a leader.");
        }

        Leaders.Add(person);
        UpdateInDatabase();
    }
    
    public void RemoveMember(PrisonWorker person)
    {
        if (Leaders.Contains(person))
        {
            RemoveLeader(person); 
        }

        Members.Remove(person);
        UpdateInDatabase();
    }
    
    public void RemoveLeader(PrisonWorker person)
    {
        if (!Leaders.Contains(person)) throw new InvalidOperationException("The person is not a leader.");
        Leaders.Remove(person);
        UpdateInDatabase();
    }

    public void AddResponsibility(string responsibility)
    {
        if(!Responsibilities.Contains(responsibility))
            Responsibilities.Add(responsibility);
        UpdateInDatabase();
    }

    public void RemoveResponsibility(string responsibility)
    {
        Responsibilities.Remove(responsibility);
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
        return $"Group:{Name},{string.Join(',', Members.Select(e => e.Name).ToList())}";
    }
}