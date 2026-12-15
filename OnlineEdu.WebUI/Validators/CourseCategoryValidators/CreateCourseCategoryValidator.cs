using FluentValidation;
using OnlineEdu.WebUI.DTOs.CourseCategoryDTOs;

namespace OnlineEdu.WebUI.Validators.CourseCategoryValidators
{
    public class CreateCourseCategoryValidator:AbstractValidator<CreateCourseCategoryDto>
    {
        public CreateCourseCategoryValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Kategori adı boş geçilemez.")
                .MaximumLength(30).WithMessage("Kategori adı 30 karakterden fazla olamaz.");
            RuleFor(x => x.Icon)
                .NotEmpty().WithMessage("Kategori ikonu boş geçilemez.");
            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Kategori açıklaması boş geçilemez.")
                .MaximumLength(50).WithMessage("Kategori açıklaması 50 karakterden fazla olamaz.");
        }
    }       
}
