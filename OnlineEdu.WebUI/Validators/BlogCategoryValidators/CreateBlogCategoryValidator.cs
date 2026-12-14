using FluentValidation;
using OnlineEdu.WebUI.DTOs.BlogCategoryDTOs;

namespace OnlineEdu.WebUI.Validators.BlogCategoryValidators
{
    public class CreateBlogCategoryValidator: AbstractValidator<CreateBlogCategoryDto>
    {
        public CreateBlogCategoryValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Kategori adı boş geçilemez."); 
            RuleFor(x => x.Name).MaximumLength(30).WithMessage("Kategori adı 30 karakterden fazla olamaz."); 

        }
    }
}
