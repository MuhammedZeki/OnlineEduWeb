using FluentValidation;
using OnlineEdu.WebUI.DTOs.CourseDTOs;

namespace OnlineEdu.WebUI.Validators.CourseValidators
{
    public class UpdateCourseValidator : AbstractValidator<UpdateCourseDto>
    {
        public UpdateCourseValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Kurs adı boş geçilemez.")
                .MaximumLength(50).WithMessage("Kurs adı 50 karakterden fazla olamaz.");

            RuleFor(x => x.ImageUrl)
                .NotEmpty().WithMessage("Kurs görseli boş geçilemez.");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Kurs fiyatı 0'dan büyük olmalıdır.");

            RuleFor(x => x.CourseCategoryId)
                .GreaterThan(0).WithMessage("Lütfen bir kurs kategorisi seçiniz.");

        }
    }
}