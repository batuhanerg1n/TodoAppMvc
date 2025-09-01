using BE.TodoAppNTier.Common.ResponseObjects;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace BE.TodoAppNTier.Business.Extensions
{
    public static class ValidationResultExtensions
    {
        public static List<CustomValidationError>
            ConvetToCustomValidationError(this ValidationResult validationResult)
        {
            List<CustomValidationError> errors = new();
            foreach (var error in validationResult.Errors)
            {
                errors.Add(new()
                {
                    ErrorMesage = error.ErrorMessage,
                    PropertyName = error.PropertyName
                });
            }
            return errors;
        }
           
        
    }
}
