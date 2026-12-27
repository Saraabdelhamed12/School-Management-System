using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace SchoolProject1.Validations
{
    public class UniqueNameValidation : ValidationAttribute, IClientModelValidator
    {
        public void AddValidation(ClientModelValidationContext context)
        {
            context.Attributes.Add(
                "data-val",
                "true");

            context.Attributes.Add(
                "data-val-uniquename",
                "This name already exists.");
        }

        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            // Server-side
            return ValidationResult.Success;
        }
    }
}