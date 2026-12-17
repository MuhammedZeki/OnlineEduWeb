
using FluentValidation;
using OnlineEdu.WebUI.DTOs.MessaageDTOs;

namespace OnlineEdu.WebUI.Validators.MessageValidators
{
    public class UpdateMessageValidator : AbstractValidator<UpdateMessageDto>
    {
        public UpdateMessageValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("İsim alanı boş bırakılamaz.")
                .MaximumLength(50)
                .WithMessage("İsim alanı en fazla 50 karakter olabilir.");

            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("E-posta alanı boş bırakılamaz.")
                .EmailAddress()
                .WithMessage("Lütfen geçerli bir e-posta adresi giriniz.")
                .MaximumLength(100)
                .WithMessage("E-posta adresi en fazla 100 karakter olabilir.");

            RuleFor(x => x.Subject)
                .NotEmpty()
                .WithMessage("Konu alanı boş bırakılamaz.")
                .MaximumLength(30)
                .WithMessage("Konu alanı en fazla 30 karakter olabilir.");

            RuleFor(x => x.Content)
                .NotEmpty()
                .WithMessage("İçerik alanı boş bırakılamaz.")
                .MaximumLength(100)
                .WithMessage("İçerik alanı en fazla 100 karakter olabilir.");
        }
    }
}
