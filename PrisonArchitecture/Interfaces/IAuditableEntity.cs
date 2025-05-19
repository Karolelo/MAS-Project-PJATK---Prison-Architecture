using System.ComponentModel.DataAnnotations;
namespace PrisonArchitecture.Forms;

public interface IAuditableEntity
{
     [MaxLength(40)]
     public string? CreatedBy { get; set; }
            
     [MaxLength(40)]
     public string? UpdatedBy { get; set; }
            
     public DateTime UpdatedDate { get; set; }
            
     public DateTime CreatedDate { get; set; }
}
    