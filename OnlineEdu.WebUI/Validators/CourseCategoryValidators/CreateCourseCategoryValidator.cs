
using FluentValidation;
using OnlineEdu.WebUI.DTOs.CourseCategoryDTOs;

namespace OnlineEdu.WebUI.Validators.CourseCategoryValidators
{
    public class CreateCourseCategoryValidator : AbstractValidator<CreateCourseCategoryDto>
    {
        public CreateCourseCategoryValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Kategori adı boş bırakılamaz.")
                .Must(name => !string.IsNullOrWhiteSpace(name))
                .WithMessage("Kategori adı yalnızca boşluk karakterlerinden oluşamaz.")
                .MaximumLength(30)
                .WithMessage("Kategori adı en fazla 30 karakter olabilir.");

            RuleFor(x => x.Icon)
                .NotEmpty()
                .WithMessage("Kategori ikonu boş bırakılamaz.")
                .Must(icon => !string.IsNullOrWhiteSpace(icon))
                .WithMessage("Kategori ikonu yalnızca boşluk karakterlerinden oluşamaz.")
                .MaximumLength(100)
                .WithMessage("Kategori ikonu en fazla 100 karakter olabilir.");

            RuleFor(x => x.Description)
                .NotEmpty()
                .WithMessage("Kategori açıklaması boş bırakılamaz.")
                .Must(description => !string.IsNullOrWhiteSpace(description))
                .WithMessage("Kategori açıklaması yalnızca boşluk karakterlerinden oluşamaz.")
                .MaximumLength(250)
                .WithMessage("Kategori açıklaması en fazla 250 karakter olabilir.");
        }
    }
}
