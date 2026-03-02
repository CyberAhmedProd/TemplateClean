using FluentValidation;
using Ged.Application.Commands;

namespace Ged.Application.Validators;

public class CreateDocumentCommandValidator : AbstractValidator<CreateDocumentCommand>
{
    public CreateDocumentCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .MaximumLength(200).WithMessage("Title must not exceed 200 characters");

        RuleFor(x => x.FileName)
            .NotEmpty().WithMessage("File name is required");

        RuleFor(x => x.FilePath)
            .NotEmpty().WithMessage("File path is required");

        RuleFor(x => x.FileSize)
            .GreaterThan(0).WithMessage("File size must be greater than 0");

        RuleFor(x => x.DocumentTypeId)
            .GreaterThan(0).WithMessage("Document type is required");

        RuleFor(x => x.FolderId)
            .GreaterThan(0).WithMessage("Folder is required");
    }
}
