using FluentValidation;
using OnlineEdu.WebUI.DTOs.TestimonialDTOs;

namespace OnlineEdu.WebUI.Validators.TestimonialValidators
{
    public class CreateTestimonialValidator:AbstractValidator<CreateTestimonialDto>
    {
        public CreateTestimonialValidator()
        {
            RuleFor(x => x.Name)
                 .NotEmpty()
                 .WithMessage("İsim alanı boş bırakılamaz.")
                 .MaximumLength(50)
                 .WithMessage("İsim alanı en fazla 50 karakter olabilir.");

            RuleFor(x => x.Title)
                .NotEmpty()
                .WithMessage("Ünvan alanı boş bırakılamaz.")
                .MaximumLength(100)
                .WithMessage("Ünvan alanı en fazla 100 karakter olabilir.");

            RuleFor(x => x.ImageUrl)
                .NotEmpty()
                .WithMessage("Resim URL'si boş bırakılamaz.")
                .Must(BeAValidUrl)
                .WithMessage("Lütfen geçerli bir resim URL'si giriniz.");

            RuleFor(x => x.Comment)
                .NotEmpty()
                .WithMessage("Yorum alanı boş bırakılamaz.")
                .MaximumLength(1000)
                .WithMessage("Yorum alanı en fazla 1000 karakter olabilir.");

            RuleFor(x => x.Star)
                .InclusiveBetween(1, 5)
                .WithMessage("Yıldız sayısı 1 ile 5 arasında olmalıdır.");
        }

        private static bool BeAValidUrl(string? url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out var uri)
                   && (uri.Scheme == Uri.UriSchemeHttp
                       || uri.Scheme == Uri.UriSchemeHttps);
        }
    }
}


