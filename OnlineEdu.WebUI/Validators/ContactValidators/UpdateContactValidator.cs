using FluentValidation;
using OnlineEdu.WebUI.DTOs.ContactDTOs;

namespace OnlineEdu.WebUI.Validators.ContactValidators
{
    public class UpdateContactValidator:AbstractValidator<UpdateContactDto>
    {
        public UpdateContactValidator()
        {
            RuleFor(x => x.MapUrl)
                   .NotEmpty().WithMessage("Harita bağlantısı boş geçilemez.")
                   .MinimumLength(10).WithMessage("Harita bağlantısı en az 10 karakter olmalıdır.")
                   .MaximumLength(500).WithMessage("Harita bağlantısı en fazla 500 karakter olabilir.")
                   .Must(BeAValidUrl).WithMessage("Geçerli bir harita bağlantısı giriniz.");

            RuleFor(x => x.Address)
                .NotEmpty().WithMessage("Adres boş geçilemez.")
                .MinimumLength(10).WithMessage("Adres en az 10 karakter olmalıdır.")
                .MaximumLength(300).WithMessage("Adres en fazla 300 karakter olabilir.");

            RuleFor(x => x.Phone)
                .NotEmpty().WithMessage("Telefon numarası boş geçilemez.")
                .MinimumLength(10).WithMessage("Telefon numarası en az 10 karakter olmalıdır.")
                .MaximumLength(15).WithMessage("Telefon numarası en fazla 15 karakter olabilir.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("E-posta adresi boş geçilemez.")
                .EmailAddress().WithMessage("Geçerli bir e-posta adresi giriniz.")
                .MaximumLength(100).WithMessage("E-posta adresi en fazla 100 karakter olabilir.");
        }

        private bool BeAValidUrl(string? url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return false;

            return Uri.TryCreate(url, UriKind.Absolute, out var uriResult)
                   && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
        }
    }
}
