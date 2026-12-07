using System.ComponentModel.DataAnnotations;

namespace SupportHub.Web.Models;

public abstract class CreateAccountModelBase
{
    [Required, StringLength(150), Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), StringLength(100, MinimumLength = 8)]
    public string Password { get; set; } = string.Empty;

    [DataType(DataType.Password), Display(Name = "Confirm password")]
    [Compare(nameof(Password), ErrorMessage = "The passwords do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class AdminCreateModel : CreateAccountModelBase { }
public class UserCreateModel : CreateAccountModelBase { }
public class AgentCreateModel : CreateAccountModelBase { }
