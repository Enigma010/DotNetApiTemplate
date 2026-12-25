namespace Ddd.App.Events.User;

public class UserCreatedEvent
{
    /// <summary>
    /// The event when a user was created
    /// </summary>
    /// <param name="id">The ID of the user created</param>
    public UserCreatedEvent(Guid id, string username, string email)
    {
        Id = id;
        UserName = username;
        Email = email;
    }
    /// <summary>
    /// The ID of the config
    /// </summary>
    public Guid Id { get; set; } = Guid.Empty;
    /// <summary>
    /// The usernamme
    /// </summary>
    public string UserName { get; set; } = string.Empty;
    /// <summary>
    /// The email address
    /// </summary>
    public string Email { get; set; } = string.Empty;
}