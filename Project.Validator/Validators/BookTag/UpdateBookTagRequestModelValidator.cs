using FluentValidation;
using Project.Contracts.Models.RequestModels.BookTags;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Validator.Validators.BookTag
{
    public class UpdateBookTagRequestModelValidator : AbstractValidator<UpdateBookTagRequestModel>
    {
        public UpdateBookTagRequestModelValidator()
        {
            RuleFor(x => x.BookId)
                .GreaterThan(0).WithMessage("Book ID must be greater than zero.");
            RuleFor(x => x.TagId)
                .GreaterThan(0).WithMessage("Tag ID must be greater than zero.");
        }
    }
}
