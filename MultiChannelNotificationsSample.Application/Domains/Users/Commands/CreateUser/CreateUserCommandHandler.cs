using MediatR;
using MultiChannelNotificationsSample.Application.Common;
using MultiChannelNotificationsSample.Application.Features.Users.Notifications;
using MultiChannelNotificationsSample.Domain.Common;
using MultiChannelNotificationsSample.Domain.Entities;
using MultiChannelNotificationsSample.Domain.Repositories;

namespace MultiChannelNotificationsSample.Application.Domains.Users.Commands.CreateUser;

/// <summary>
/// Обробник команди створення користувача
/// </summary>
public sealed class CreateUserCommandHandler : ICommandHandler<CreateUserCommand, Result<int>>
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMediator _mediator;

    public CreateUserCommandHandler(
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        IMediator mediator)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _mediator = mediator;
    }

    public async Task<Result<int>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Перевіряємо, чи не існує користувач з таким email
            if (!string.IsNullOrWhiteSpace(request.Email))
            {
                var existingUser = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
                if (existingUser != null)
                {
                    return Result.Failure<int>($"Користувач з email {request.Email} вже існує");
                }
            }

            // Отримуємо наступний доступний ID
            var nextId = await _userRepository.GetNextIdAsync(cancellationToken);

            // Створюємо користувача
            var user = User.Create(nextId, request.Name, request.Email, request.Age);

            // Зберігаємо в репозиторії
            await _userRepository.AddAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Відправляємо нотифікацію про реєстрацію
            await _mediator.Publish(new UserRegisteredNotification
            {
                UserId = user.Id.Value,
                UserName = user.Name,
                UserEmail = user.Email ?? string.Empty,
                RegisteredAt = user.RegisteredAt
            }, cancellationToken);

            return Result.Success(user.Id.Value);
        }
        catch (Exception ex)
        {
            return Result.Failure<int>($"Помилка при створенні користувача: {ex.Message}");
        }
    }
}
