
using FluentValidation;
using OnlineEdu.WebUI.DTOs.BlogCategoryDTOs;

namespace OnlineEdu.WebUI.Validators.BlogCategoryValidators
{
    public class CreateBlogCategoryValidator : AbstractValidator<CreateBlogCategoryDto>
    {
        public CreateBlogCategoryValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Kategori adı boş bırakılamaz.")
                .Must(name => !string.IsNullOrWhiteSpace(name))
                .WithMessage("Kategori adı yalnızca boşluk karakterlerinden oluşamaz.")
                .MaximumLength(30)
                .WithMessage("Kategori adı en fazla 30 karakter olabilir.");
        }
    }
}
