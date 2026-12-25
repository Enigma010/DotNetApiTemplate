using Ddd.App.Core.Repositories;
using Ddd.App.Db;
using Ddd.App.Entities;
using Ddd.App.Repositories.Dtos;

using Microsoft.Extensions.Logging;

namespace Ddd.App.Repositories;

public interface IUsersRepository : IBaseRepository<User, UserDto, Guid>
{
}

public class UsersRepository : BaseRepository<IUsersRepository, User, UserDto, Guid>, IUsersRepository
{
    private readonly IDbClient _dbClient;
    private readonly ILogger<UsersRepository> _logger;
    public UsersRepository(IDbClient dbClient,
            ILogger<UsersRepository> logger) : base(dbClient, logger)
    {
        _dbClient = dbClient;
        _logger = logger;
    }
    public async Task<User?> GetByUsernameAsync(string username)
    {
        return await GetExpectedSingleAsync((dto) => dto.UserName == username);
    }
    public async Task<User?> GetByEmailAsync(string email)
    {
        return await GetExpectedSingleAsync((dto) => dto.Email == email);
    }
}