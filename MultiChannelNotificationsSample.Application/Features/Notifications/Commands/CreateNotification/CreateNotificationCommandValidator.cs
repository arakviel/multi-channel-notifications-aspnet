using FluentValidation;

namespace MultiChannelNotificationsSample.Application.Features.Notifications.Commands.CreateNotification;

/// <summary>
/// Валідатор для команди створення повідомлення
/// </summary>
public sealed class CreateNotificationCommandValidator : AbstractValidator<CreateNotificationCommand>
{
    public CreateNotificationCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Заголовок повідомлення не може бути порожнім")
            .MaximumLength(200)
            .WithMessage("Заголовок повідомлення не може перевищувати 200 символів");

        RuleFor(x => x.Content)
            .NotEmpty()
            .WithMessage("Зміст повідомлення не може бути порожнім")
            .MaximumLength(2000)
            .WithMessage("Зміст повідомлення не може перевищувати 2000 символів");

        RuleFor(x => x.RecipientEmail)
            .NotEmpty()
            .WithMessage("Email одержувача не може бути порожнім")
            .EmailAddress()
            .WithMessage("Некоректний формат email адреси");

        RuleFor(x => x.RecipientName)
            .NotEmpty()
            .WithMessage("Ім'я одержувача не може бути порожнім")
            .MaximumLength(100)
            .WithMessage("Ім'я одержувача не може перевищувати 100 символів");

        RuleFor(x => x.RecipientPhoneNumber)
            .Matches(@"^[\+]?[0-9\-\s\(\)]+$")
            .WithMessage("Некоректний формат номера телефону")
            .When(x => !string.IsNullOrWhiteSpace(x.RecipientPhoneNumber));
    }
}
