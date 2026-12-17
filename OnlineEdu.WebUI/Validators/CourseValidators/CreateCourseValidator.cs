
using FluentValidation;
using OnlineEdu.WebUI.DTOs.CourseDTOs;

namespace OnlineEdu.WebUI.Validators.CourseValidators
{
    public class CreateCourseValidator : AbstractValidator<CreateCourseDto>
    {
        public CreateCourseValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Kurs adı boş bırakılamaz.")
                .Must(name => !string.IsNullOrWhiteSpace(name))
                .WithMessage("Kurs adı yalnızca boşluk karakterlerinden oluşamaz.")
                .MaximumLength(50)
                .WithMessage("Kurs adı en fazla 50 karakter olabilir.");

            RuleFor(x => x.ImageUrl)
                .NotEmpty()
                .WithMessage("Kurs görseli boş bırakılamaz.")
                .Must(BeAValidUrl)
                .WithMessage("Lütfen geçerli bir kurs görseli URL'si giriniz.");

            RuleFor(x => x.Price)
                .GreaterThan(0)
                .WithMessage("Kurs fiyatı 0'dan büyük olmalıdır.")
                .PrecisionScale(10, 2, false)
                .WithMessage("Kurs fiyatı en fazla 2 ondalık basamak içerebilir.");

            RuleFor(x => x.CourseCategoryId)
                .GreaterThan(0)
                .WithMessage("Lütfen geçerli bir kurs kategorisi seçiniz.");
        }

        private static bool BeAValidUrl(string? url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out var uri)
                   && (uri.Scheme == Uri.UriSchemeHttp
                       || uri.Scheme == Uri.UriSchemeHttps);
        }
    }
}
