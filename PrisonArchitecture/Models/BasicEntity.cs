using System.ComponentModel.DataAnnotations;
using PrisonArchitecture.Forms;

namespace PrisonArchitecture.Models;

public class BasicEntity : IAuditableEntity
{
    public int Id { get; set; }
    
    [MaxLength(40)]
    public string? CreatedBy { get; set; }
    
    [MaxLength(40)]
    public string? UpdatedBy { get; set; }
    
    public DateTime UpdatedDate { get; set; }
    
    public DateTime CreatedDate { get; set; }
    
}