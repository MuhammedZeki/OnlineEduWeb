
using FluentValidation;
using OnlineEdu.WebUI.DTOs.BlogDTOs;

namespace OnlineEdu.WebUI.Validators.BlogValidators
{
    public class CreateBlogValidator : AbstractValidator<CreateBlogDto>
    {
        public CreateBlogValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty()
                .WithMessage("Blog başlığı boş bırakılamaz.")
                .MaximumLength(50)
                .WithMessage("Blog başlığı en fazla 50 karakter olabilir.");

            RuleFor(x => x.Content)
                .NotEmpty()
                .WithMessage("Blog içeriği boş bırakılamaz.")
                .Must(content => !string.IsNullOrWhiteSpace(content))
                .WithMessage("Blog içeriği yalnızca boşluk karakterlerinden oluşamaz.")
                .MaximumLength(10000)
                .WithMessage("Blog içeriği en fazla 10000 karakter olabilir.");

            RuleFor(x => x.ImageUrl)
                .NotEmpty()
                .WithMessage("Blog görseli boş bırakılamaz.")
                .Must(BeAValidUrl)
                .WithMessage("Lütfen geçerli bir blog görseli URL'si giriniz.");

            RuleFor(x => x.BlogCategoryId)
                .GreaterThan(0)
                .WithMessage("Lütfen geçerli bir blog kategorisi seçiniz.");
        }

        private static bool BeAValidUrl(string? url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out var uri)
                   && (uri.Scheme == Uri.UriSchemeHttp
                       || uri.Scheme == Uri.UriSchemeHttps);
        }
    }
}
