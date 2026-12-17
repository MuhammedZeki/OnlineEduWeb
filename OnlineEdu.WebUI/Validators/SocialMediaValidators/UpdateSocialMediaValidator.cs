
using FluentValidation;
using OnlineEdu.WebUI.DTOs.SocialMediaDTOs;

namespace OnlineEdu.WebUI.Validators.SocialMediaValidators
{
    public class UpdateSocialMediaValidator : AbstractValidator<UpdateSocialMediaDto>
    {
        public UpdateSocialMediaValidator()
        {
            RuleFor(x => x.Icon)
                .NotEmpty()
                .WithMessage("İkon alanı boş bırakılamaz.")
                .MaximumLength(100)
                .WithMessage("İkon alanı en fazla 100 karakter olabilir.");

            RuleFor(x => x.Url)
                .NotEmpty()
                .WithMessage("URL alanı boş bırakılamaz.")
                .Must(BeAValidUrl)
                .WithMessage("Lütfen geçerli bir URL adresi giriniz.");

            RuleFor(x => x.Title)
                .NotEmpty()
                .WithMessage("Başlık alanı boş bırakılamaz.")
                .MaximumLength(50)
                .WithMessage("Başlık alanı en fazla 50 karakter olabilir.");
        }

        private static bool BeAValidUrl(string? url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out var uri)
                   && (uri.Scheme == Uri.UriSchemeHttp
                       || uri.Scheme == Uri.UriSchemeHttps);
        }
    }
}
