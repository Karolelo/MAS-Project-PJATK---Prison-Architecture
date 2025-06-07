using System.ComponentModel.DataAnnotations;

namespace PrisonArchitecture.Utilities;
[AttributeUsage(AttributeTargets.Property, Inherited = true)]
public class AgeAnnotation : ValidationAttribute
{
    private readonly int _minAge;
    
    public AgeAnnotation(int minAge)
    {
        _minAge = minAge;
    }

    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        if (value == null)
            return new ValidationResult("Age can't be null");

        if (value is DateTime date)
        {
            var today = DateTime.Today;
            var age = today.Year - date.Year;
            
            if (date.Date > today.AddYears(-age))
            {
                age--;
            }
            
            if (age < _minAge)
                return new ValidationResult("Age must be greater than or equal to " + _minAge);
            return ValidationResult.Success;
        }
        
        return new ValidationResult("Age must be a date");
    }
}