using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace SchoolProject1.Validations
{
    public class NameValidation : ValidationAttribute, IClientModelValidator
    {
        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                return new ValidationResult("Name is required.");
            }

            string name = value.ToString()!.Trim();

            if (name.Length < 3)
            {
                return new ValidationResult(
                    "Name must be at least 3 characters.");
            }

            if (name.Contains("zz", StringComparison.OrdinalIgnoreCase))
            {
                return new ValidationResult(
                    "Name cannot contain zz.");
            }

            return ValidationResult.Success;
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            context.Attributes["data-val"] = "true";

            context.Attributes["data-val-namevalidation"] =
                "Name is invalid.";
        }
    }
}