using FluentValidation;
using OnlineEdu.WebUI.DTOs.BlogDTOs;

namespace OnlineEdu.WebUI.Validators.BlogValidators
{
    public class UpdateBlogValidator : AbstractValidator<UpdateBlogDto>
    {
        public UpdateBlogValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Blog başlığı boş geçilemez.")
                .MaximumLength(50).WithMessage("Blog başlığı 50 karakterden fazla olamaz.");

            RuleFor(x => x.Content)
                .NotEmpty().WithMessage("Blog içeriği boş geçilemez.");

            RuleFor(x => x.ImageUrl)
                .NotEmpty().WithMessage("Blog görseli boş geçilemez.");

            RuleFor(x => x.BlogCategoryId)
                .GreaterThan(0).WithMessage("Lütfen bir blog kategorisi seçiniz.");
        }
    }
}
