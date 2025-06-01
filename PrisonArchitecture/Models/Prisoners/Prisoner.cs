using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Logging;
using PrisonArchitecture.Models.Prison;
using PrisonArchitecture.Utilities;

namespace PrisonArchitecture.Models.Prisoners;

public class Prisoner : PersonAbstract
{
    public string? Alias { get; set; }
    public Cell? Cell { get; set; }
    public Prison.Prison? Prison { get; set; }
    [Range(1,5)]
    public int LevelOfDanger { get; set; }

    public List<string>? TypeOfDisorder { get; set; } = null;
    public HashSet<TypeOfPrisoner> TypesOfPrisoner { get; set; }
    public List<Sentence> Sentences 
    { 
        get => _sentences.OrderBy(s => s.DateOfEstablishment).ToList(); 
        set => _sentences = value; 
    }

    private List<Sentence> _sentences = new List<Sentence>();
    
    protected Prisoner()
    {
        TypesOfPrisoner = new HashSet<TypeOfPrisoner>();
    }
    public Prisoner(string name, string surname, DateTime dateOfBirth,HashSet<TypeOfPrisoner> typeOfPrisoner,string alias = null) : 
        this()
    {
        Name = name;
        Surname = surname;
        DateOfBirth = dateOfBirth;
        if (typeOfPrisoner.Contains(TypeOfPrisoner.LowRiskPrisoner) &&
            typeOfPrisoner.Contains(TypeOfPrisoner.DangerousPrisoner))
        {
            throw new ArgumentException("Prisoner can't be both low risk and dangerous");
        }

        if (typeOfPrisoner.Count < 0)
        {
            throw new ArgumentException("Prisoner must have at least one type of prisoner");
        }
        TypesOfPrisoner = typeOfPrisoner;
        Alias = alias;
        AssignAttributes();   
        SaveToDatabase();
    }
    
    public void ShorterSentence()
    {
        try
        {
            if (!TypesOfPrisoner.Contains(TypeOfPrisoner.LowRiskPrisoner))
                throw new ArgumentException("Prisoner can't be shorter sentence");

            if (Prison == null)
                throw new ArgumentException("Prisoner doesn't have prison");

            Prison.ReleasePrisoner(this);
        }catch(Exception e)
        {
            Logger.Warning(e.Message);
            throw;
        }
        RemoveFromDatabase();
    }

    public void ReleasePrisonerToHospital()
    {
        try
        {
            if (Prison == null)
                throw new ArgumentException("Prisoner doesn't have prison");
            Prison.ReleasePrisoner(this);
        }catch(Exception e)
        {
            Logger.Warning(e.Message);
            throw;
        }
        RemoveFromDatabase();
    }

    public void AddDisorder(string disorder)
    {
        if (TypeOfDisorder == null)
        {
            throw new ArgumentException("Prisoner is not Psychiatric");
        }
        TypeOfDisorder.Add(disorder);
        UpdateInDatabase();
    }
    public void RemoveDisorder(string disorder)
    {
        if (TypeOfDisorder == null)
        {
            throw new ArgumentException("Prisoner is not Psychiatric");
        }
        TypeOfDisorder.Remove(disorder);
        UpdateInDatabase();
    }

    public void SetLevelOfDanger(int level)
    {
        if (level < 1 || level > 5)
        {
            throw new ArgumentException("Level of danger must be between 1 and 5");
        }
        LevelOfDanger = level;
        UpdateInDatabase();
    }

    public bool NeedIsolate()
    {
        return LevelOfDanger >= 3;
    }
    public void AssignAttributes()
    {
        if(TypesOfPrisoner.Contains(TypeOfPrisoner.DangerousPrisoner))
            LevelOfDanger = 1;
        if (TypesOfPrisoner.Contains(TypeOfPrisoner.PsychiatricPrisoner))
        {
            TypeOfDisorder = new List<string>();
        }
        Sentences = new List<Sentence>();
    }

    public void AddSentence(Sentence sentence)
    {
        _sentences.Add(sentence);
        UpdateInDatabase();
    }

    public void RemoveSentence(Sentence sentence)
    {
        _sentences.Remove(sentence);
        sentence.RemoveFromDatabase();
        UpdateInDatabase();
    }
    
    public override string ToString()
    {
        return $"Prisoner: {Name} {Surname}" +
               $", DOB: {DateOfBirth.ToShortDateString()}" +
               $", Prison: {Prison?.Name}" +
               $", Cell: {Cell?.Id}" +
               $", Type of prisoner: {string.Join(", ", TypesOfPrisoner)}";
    }
}

public enum TypeOfPrisoner
{
    LowRiskPrisoner,
    DangerousPrisoner,
    PsychiatricPrisoner
}