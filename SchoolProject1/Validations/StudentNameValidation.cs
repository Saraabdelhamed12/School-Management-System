using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace SchoolProject1.Validations
{
    public class StudentNameValidation : ValidationAttribute, IClientModelValidator
    {
        public StudentNameValidation()
        {
            ErrorMessage = "Student name cannot contain numbers.";
        }

        // Client-side
        public void AddValidation(ClientModelValidationContext context)
        {
            MergeAttribute(
                context.Attributes,
                "data-val",
                "true");

            MergeAttribute(
                context.Attributes,
                "data-val-studentname",
                ErrorMessage!);
        }

        // Server-side
        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            if (value == null)
            {
                return ValidationResult.Success;
            }

            string name = value.ToString()!;

            if (name.Any(char.IsDigit))
            {
                return new ValidationResult(
                    ErrorMessage);
            }

            return ValidationResult.Success;
        }

        private static bool MergeAttribute(
            IDictionary<string, string> attributes,
            string key,
            string value)
        {
            if (attributes.ContainsKey(key))
            {
                return false;
            }

            attributes.Add(key, value);
            return true;
        }
    }
}