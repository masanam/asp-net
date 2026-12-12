using FluentValidation;
using TaskManagerAPI.DTOs;

namespace TaskManagerAPI.Validators;

public class CreateTaskValidator : AbstractValidator<CreateTaskDto>
{
    public CreateTaskValidator()
    {
        RuleFor(x => x.Title)
        .NotEmpty().WithMessage("Judul tugas wajib diisi.")
        .Length(3,200).WithMessage("Judul minimal 3 karakter");
    }
}