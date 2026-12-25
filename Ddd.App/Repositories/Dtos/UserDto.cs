using Ddd.App.Core;

namespace Ddd.App.Repositories.Dtos;

public class UserDto : EntityDto<Guid>
{
    public UserDto(Func<Guid> getNewId) : base(getNewId)
    {
    }
    public string UserName { get; internal set; } = string.Empty;
    public string Email { get; internal set; } = string.Empty;
}