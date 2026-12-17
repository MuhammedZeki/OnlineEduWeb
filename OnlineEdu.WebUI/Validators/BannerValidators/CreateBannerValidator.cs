
using FluentValidation;
using OnlineEdu.WebUI.DTOs.BannerDTOs;

namespace OnlineEdu.WebUI.Validators.BannerValidators
{
    public class CreateBannerValidator : AbstractValidator<CreateBannerDto>
    {
        public CreateBannerValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty()
                .WithMessage("Başlık alanı boş bırakılamaz.")
                .MaximumLength(30)
                .WithMessage("Başlık alanı en fazla 30 karakter olabilir.");

            RuleFor(x => x.ImageUrl)
                .NotEmpty()
                .WithMessage("Resim URL'si alanı boş bırakılamaz.")
                .Must(BeAValidUrl)
                .WithMessage("Lütfen geçerli bir resim URL'si giriniz.");
        }

        private static bool BeAValidUrl(string? url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out var uri)
                   && (uri.Scheme == Uri.UriSchemeHttp
                       || uri.Scheme == Uri.UriSchemeHttps);
        }
    }
}
