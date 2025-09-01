using BE.TodoAppNTier.Dtos.WorkDtos;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.TodoAppNTier.Business.ValidationRules
{
    public class WorkCreateDtoValidator : AbstractValidator<WorkCreateDto>
    {
        public WorkCreateDtoValidator()
        {
            RuleFor(x => x.Definition).NotEmpty();
            //    RuleFor(x => x.Definition).NotEmpty().WithMessage("Definition is reguired").When(x=>x.IsCompleted).Must(NotBeBatu).WithMessage("Batuhan olamaz");
            //}
            //private bool NotBeBatu(string arg)
            //{
            //    return arg!= "Batuhan" && arg != "batuhan";  
            //}
        }
    }

}