using FluentValidation;
using OnlineEdu.WebUI.DTOs.AboutDTOs;

namespace OnlineEdu.WebUI.Validators.AboutValidators
{
    public class UpdateAboutValidator:AbstractValidator<UpdateAboutDto>
    {
        public UpdateAboutValidator()
        {
            RuleFor(x => x.Description).NotEmpty().WithMessage("Açıklama alanı boş bırakılamaz.");
            RuleFor(x => x.ImageUrl1).NotEmpty().WithMessage("Resim URL'si alanı boş bırakılamaz.");
            RuleFor(x => x.ImageUrl2).NotEmpty().WithMessage("Resim URL'si alanı boş bırakılamaz.");
            RuleFor(x => x.Item1).NotEmpty().WithMessage("İçerik alanı boş bırakılamaz.");
            RuleFor(x => x.Item2).NotEmpty().WithMessage("İçerik alanı boş bırakılamaz.");
            RuleFor(x => x.Item3).NotEmpty().WithMessage("İçerik alanı boş bırakılamaz.");
            RuleFor(x => x.Item4).NotEmpty().WithMessage("İçerik alanı boş bırakılamaz.");

        }
    }
}
