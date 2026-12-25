using Ddd.App.Commands.User;
using Ddd.App.Entities;
using Ddd.App.Repositories;
using Ddd.App.Repositories.Dtos;
using Ddd.App.UnitOfWork;

using DotNetApiAppCore.Services;

using DotNetApiLogging;

using Microsoft.Extensions.Logging;

namespace Ddd.App.Services;

public class UsersService : BaseService<IUsersRepository, User, UserDto, Guid>, IUsersService
{
    public UsersService(IUsersRepository repository,
        IEventPublisherUnitOfWork eventPublisher,
        ILogger<IUsersRepository> logger)
        : base(repository, eventPublisher, logger)
    {
    }
    public async Task<User> CreateAsync(UserCreateCmd cmd)
    {
        _logger.LogInformationCaller("CreateAsync: command {@cmd}", args: [cmd]);
        using (var unitOfWorks = new UnitOfWorks(_unitOfWorks, _logger))
        {
            return await unitOfWorks.RunAsync(async () =>
            {
                User user = new User(cmd.UserName, cmd.Email);
                await _repository.InsertAsync(user);
                await PublishEvents(user);
                return user;
            });
        }
    }
}