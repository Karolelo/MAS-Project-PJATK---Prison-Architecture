using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using PrisonArchitecture.Interfaces;
using PrisonArchitecture.Utilities;

namespace PrisonArchitecture.Models;
//TODO Przemyśleć dodanie Adress
[Table("Person")]
public abstract class PersonAbstract : BasicEntity,IDataBaseOperations
{
    [Required]
    [MaxLength(30)]
    public string Name { get; set; }
    [Required]
    [MaxLength(50)]
    public string Surname { get; set; }
    [Range(0, 100)]
    public int Age
    {
        get =>(int)(DateTime.Now.Subtract(DateOfBirth).TotalDays / 365);
    }
    //TODO zrobić adnotacje tutaj AgeAnnotation
    public DateTime DateOfBirth { get; set; }
    
    public void SaveToDatabase()
    {
        var context = DbContextProvider.Context;
        context.Add(this);
        context.SaveChanges();
    }

    public virtual void RemoveFromDatabase()
    {
        var context = DbContextProvider.Context;
        context.Remove(this);
        context.SaveChanges();
    }

    public virtual void UpdateInDatabase()
    {
        var context = DbContextProvider.Context;
        context.Update(this);
        context.SaveChanges();
    }
    
}