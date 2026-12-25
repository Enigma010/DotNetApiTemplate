using Ddd.App.Core;
using Ddd.App.Events.User;
using Ddd.App.Repositories.Dtos;

namespace Ddd.App.Entities;

public class User : Entity<UserDto, Guid>
{
    /// <summary>
    /// Creates a user from the repository
    /// </summary>
    /// <param name="dto"></param>
    public User(UserDto dto) : base(dto)
    {
    }
    /// <summary>
    /// Creates a user based on a username and email
    /// </summary>
    /// <param name="username"></param>
    /// <param name="email"></param>
    public User(string username, string email) : base(Guid.NewGuid)
    {
        _dto.UserName = username;
        _dto.Email = email;
        AddEvent(new UserCreatedEvent(_dto.Id, _dto.UserName, _dto.Email));
    }
    /// <summary>
    /// The username
    /// </summary>
    public string Username
    {
        get
        {
            return _dto.UserName;
        }
    }
    /// <summary>
    /// The email address
    /// </summary>
    public string Email
    {
        get
        {
            return _dto.Email;
        }
    }
}