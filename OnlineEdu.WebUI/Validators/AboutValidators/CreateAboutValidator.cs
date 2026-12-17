
using FluentValidation;
using OnlineEdu.WebUI.DTOs.AboutDTOs;

namespace OnlineEdu.WebUI.Validators.AboutValidators
{
    public class CreateAboutValidator : AbstractValidator<CreateAboutDto>
    {
        public CreateAboutValidator()
        {
            RuleFor(x => x.Description)
                .NotEmpty()
                .WithMessage("Açıklama alanı boş bırakılamaz.")
                .MaximumLength(1000)
                .WithMessage("Açıklama alanı en fazla 1000 karakter olabilir.");

            RuleFor(x => x.ImageUrl1)
                .NotEmpty()
                .WithMessage("Birinci resim URL'si boş bırakılamaz.")
                .Must(BeAValidUrl)
                .WithMessage("Lütfen geçerli bir birinci resim URL'si giriniz.");

            RuleFor(x => x.ImageUrl2)
                .NotEmpty()
                .WithMessage("İkinci resim URL'si boş bırakılamaz.")
                .Must(BeAValidUrl)
                .WithMessage("Lütfen geçerli bir ikinci resim URL'si giriniz.");

            RuleFor(x => x.Item1)
                .NotEmpty()
                .WithMessage("Birinci içerik alanı boş bırakılamaz.")
                .MaximumLength(200)
                .WithMessage("Birinci içerik en fazla 200 karakter olabilir.");

            RuleFor(x => x.Item2)
                .NotEmpty()
                .WithMessage("İkinci içerik alanı boş bırakılamaz.")
                .MaximumLength(200)
                .WithMessage("İkinci içerik en fazla 200 karakter olabilir.");

            RuleFor(x => x.Item3)
                .NotEmpty()
                .WithMessage("Üçüncü içerik alanı boş bırakılamaz.")
                .MaximumLength(200)
                .WithMessage("Üçüncü içerik en fazla 200 karakter olabilir.");

            RuleFor(x => x.Item4)
                .NotEmpty()
                .WithMessage("Dördüncü içerik alanı boş bırakılamaz.")
                .MaximumLength(200)
                .WithMessage("Dördüncü içerik en fazla 200 karakter olabilir.");
        }

        private static bool BeAValidUrl(string? url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out var uri)
                   && (uri.Scheme == Uri.UriSchemeHttp
                       || uri.Scheme == Uri.UriSchemeHttps);
        }
    }
}
