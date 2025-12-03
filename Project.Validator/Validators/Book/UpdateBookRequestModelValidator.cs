using FluentValidation;
using Project.Contracts.Models.RequestModels.Books;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Validator.Validators.Book
{
    public class UpdateBookRequestModelValidator : AbstractValidator<UpdateBookRequestModel>
    {
        public UpdateBookRequestModelValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Book ID must be greater than zero.");
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required.")
                .MaximumLength(200).WithMessage("Title cannot exceed 200 characters.");
            RuleFor(x => x.AuthorId)
                .NotNull().WithMessage("AuthorId is not null.")
                .GreaterThan(0).WithMessage("AuthorID must be greater than zero.");
            RuleFor(x => x.CategoryId)
                .NotNull().WithMessage("CategoryId is not null.")
                .GreaterThan(0).WithMessage("CategoryId must be greater than zero.");
        }
    }
}
