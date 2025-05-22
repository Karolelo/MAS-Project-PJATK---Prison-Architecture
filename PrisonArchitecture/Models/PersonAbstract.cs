using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using PrisonArchitecture.Utilities;

namespace PrisonArchitecture.Models;
//TODO Przemyśleć dodanie Adress
[Table("Person")]
public abstract class PersonAbstract : BasicEntity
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
}