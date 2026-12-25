using Ddd.App.Commands.User;
using Ddd.App.Entities;

namespace Ddd.App.Services;

public interface IUsersService
{
    Task<User> CreateAsync(UserCreateCmd cmd);
}