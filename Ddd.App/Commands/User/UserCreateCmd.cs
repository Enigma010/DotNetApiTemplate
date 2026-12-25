using System.ComponentModel.DataAnnotations;

namespace Ddd.App.Commands.User;

public class UserCreateCmd
{
    /// <summary>
    /// The username of the user
    /// </summary>
    [Length(1, 50, ErrorMessage = "The username must be between 1 and 50 characters")]
    [Required(AllowEmptyStrings = false, ErrorMessage = "The username is required")]
    public string UserName { get; set; } = string.Empty;
    /// <summary>
    /// The email of the user
    /// </summary>
    [EmailAddress(ErrorMessage = "The email is not valid")]
    [Required(AllowEmptyStrings = false, ErrorMessage = "The email is required")]
    public string Email { get; set; } = string.Empty;

}