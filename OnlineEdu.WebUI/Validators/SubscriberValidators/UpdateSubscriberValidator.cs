using FluentValidation;
using OnlineEdu.WebUI.DTOs.SubscriberDTOs;

namespace OnlineEdu.WebUI.Validators.SubscriberValidators
{
    public class UpdateSubscriberValidator:AbstractValidator<UpdateSubscriberDto>
    {
        public UpdateSubscriberValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("E-posta alanı boş bırakılamaz.")
                .EmailAddress()
                .WithMessage("Lütfen geçerli bir e-posta adresi giriniz.")
                .MaximumLength(100)
                .WithMessage("E-posta adresi en fazla 100 karakter olabilir.");
        }
    }
}
