using FluentValidation;
using Project.Contracts.Models.RequestModels.Tags;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Validator.Validators.Tag
{
    public class UpdateTagRequestModelValidator : AbstractValidator<UpdateTagRequestModel>
    {
        public UpdateTagRequestModelValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Tag ID must be greater than zero.");
            RuleFor(x => x.TagName)
                .NotEmpty().WithMessage("Tag name is required.")
                .MaximumLength(100).WithMessage("Tag name cannot exceed 100 characters.");
        }
    }
}
