using FluentValidation;
using OnlineEdu.WebUI.DTOs.BannerDTOs;

namespace OnlineEdu.WebUI.Validators.BannerValidators
{
    public class CreateBannerValidator:AbstractValidator<CreateBannerDto>
    {
        public CreateBannerValidator()
        {
            RuleFor(x => x.Title).NotEmpty().WithMessage("Başlık alanı boş bırakılamaz.");
            RuleFor(x => x.Title).MaximumLength(30).WithMessage("Başlık alanı 30 karakterden fazla olamaz.");
            RuleFor(x => x.ImageUrl).NotEmpty().WithMessage("Resim URL'si alanı boş bırakılamaz.");
        }
    }
}
