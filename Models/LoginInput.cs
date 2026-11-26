using System.ComponentModel.DataAnnotations;

namespace WorkshopsSite.Models;

public class LoginInput
{
    [Required, Display(Name = "User name")]
    public string UserName { get; set; } = "";
    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = "";
    public string? ReturnUrl { get; set; }
}
