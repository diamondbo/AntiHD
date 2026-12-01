using System.Data;
using System.Text.RegularExpressions;
using AntiHD.Shared.Services;
using FluentValidation;
namespace AntiHD.DTOs;
public class CreateUserDto
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public required string Username { get; set; }
    public required string Password { get; set; }
    public string? Email { get; set; }
    public string CreateUser { get; set; } = "AntiHd";
    public int? RoleId { get; set; } 

}
public class ViewUserDto
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public required string Username { get; set; }
    public string? Email { get; set; }
    public int RoleId { get; set; } 
}

public partial class CreateUserValidator : AbstractValidator<CreateUserDto>
{
    // 1. The compiler auto-generates the matching engine code into this partial method at compile time.
    [GeneratedRegex(@"^(?<NoSpaces>^\S+$)(?<Upper>.*[A-Z])(?<Lower>.*[a-z])(?<Digits>(.*\d){2})(?<Special>.*[\W_]).{8,}$")]
    private static partial Regex PasswordMasterRegex();
    private readonly IUserServices _userService;
    public CreateUserValidator(IUserServices userServices)
    {
        _userService = userServices;

        RuleFor(user => user)
           .Must(user => !string.IsNullOrEmpty(user.FirstName) || !string.IsNullOrEmpty(user.LastName));
        
        RuleFor(user => user.Username)
           .Cascade(CascadeMode.Stop)//prevents from continuing if one fails
           .NotEmpty().WithMessage("Username cannot be Null or Empty")
           .Matches(@"^\S+$").WithMessage("Username cannot contain spaces")
           .Length(6, 25).WithMessage("Username must be between 6 and 25 characters long")
           .MustAsync(async (username, cancellation) => !await _userService.UsernameExists(username)).WithMessage("Username already exists");

        RuleFor(user => user.Password)
            .Custom((password, context) => {
                if (string.IsNullOrEmpty(password)) return;

                // 2. Call the generator method to run the single-pass match
                var match = PasswordMasterRegex().Match(password);

                if (match.Success) return;

                // 3. Pinpoint exactly what failed using the named groups
                if (password.Length < 8) 
                    context.AddFailure("Password must be at least 8 characters long.");
                if (!match.Groups["NoSpaces"].Success) 
                    context.AddFailure("Password cannot contain spaces.");
                if (!match.Groups["Upper"].Success) 
                    context.AddFailure("Password must contain at least one uppercase letter.");
                if (!match.Groups["Lower"].Success) 
                    context.AddFailure("Password must contain at least one lowercase letter.");
                if (!match.Groups["Digits"].Success) 
                    context.AddFailure("Password must contain at least 2 digits.");
                if (!match.Groups["Special"].Success) 
                    context.AddFailure("Password must contain at least one special character.");
            });

        RuleFor(user => user.Email)
           .NotEmpty().WithMessage("Cannot be empty")
           .EmailAddress().WithMessage("Please enter a valid email address");
    }
}