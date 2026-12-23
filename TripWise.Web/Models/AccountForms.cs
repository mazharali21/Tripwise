using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace TripWise.Web.Models;

/// <summary>Validation rules shared by the account forms. wwwroot/js/forms.js mirrors them in the browser.</summary>
public static partial class AccountRules
{
    public const string NamePattern = @"^\s*\p{L}[\p{L}\p{M} .'\-]{2,}$";
    public const string NameMessage = "Enter your full name using 3 to 80 letters.";
    public const string EmailPattern = @"^\s*[^@\s]+@[^@\s]+\.[^@\s]+\s*$";
    public const string EmailMessage = "Enter a valid email address, such as you@example.com.";

    public static string NormalizePhone(string value) => PhoneSeparators().Replace(value, "");

    public static (string First, string Last) SplitName(string fullName)
    {
        var parts = fullName.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return (parts[0], parts.Length > 1 ? parts[1] : "");
    }

    [GeneratedRegex(@"[\s()\-]")]
    private static partial Regex PhoneSeparators();
}

public sealed partial class PhoneNumberAttribute : ValidationAttribute
{
    public PhoneNumberAttribute() =>
        ErrorMessage = "Enter a valid phone number, such as 0300 1234567 or +92 300 1234567.";

    public override bool IsValid(object? value) =>
        value is not string { Length: > 0 } phone || Pattern().IsMatch(AccountRules.NormalizePhone(phone));

    [GeneratedRegex(@"^(0[0-9]{9,10}|\+[0-9]{8,15})$")]
    private static partial Regex Pattern();
}

public sealed class StrongPasswordAttribute : ValidationAttribute
{
    public StrongPasswordAttribute() =>
        ErrorMessage = "Use at least 8 characters with an uppercase letter, a lowercase letter, a number and a symbol.";

    public override bool IsValid(object? value) =>
        value is not string { Length: > 0 } password
        || (password.Length >= 8
            && password.Any(char.IsAsciiLetterUpper)
            && password.Any(char.IsAsciiLetterLower)
            && password.Any(char.IsAsciiDigit)
            && password.Any(c => !char.IsAsciiLetterOrDigit(c)));
}

public sealed class LoginForm
{
    [Required(ErrorMessage = "Enter your email address.")]
    [StringLength(256, ErrorMessage = "Email can be at most 256 characters.")]
    [RegularExpression(AccountRules.EmailPattern, ErrorMessage = AccountRules.EmailMessage)]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Enter your password.")]
    public string Password { get; set; } = "";

    public bool RememberMe { get; set; }
}

public sealed class RegisterForm
{
    [Required(ErrorMessage = "Enter your full name.")]
    [StringLength(80, ErrorMessage = AccountRules.NameMessage)]
    [RegularExpression(AccountRules.NamePattern, ErrorMessage = AccountRules.NameMessage)]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Enter your email address.")]
    [StringLength(256, ErrorMessage = "Email can be at most 256 characters.")]
    [RegularExpression(AccountRules.EmailPattern, ErrorMessage = AccountRules.EmailMessage)]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Enter your phone number."), PhoneNumber]
    public string PhoneNumber { get; set; } = "";

    [Required(ErrorMessage = "Create a password."), StrongPassword]
    [StringLength(100, ErrorMessage = "Password can be at most 100 characters.")]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Re-enter your password.")]
    [Compare(nameof(Password), ErrorMessage = "The passwords do not match.")]
    public string ConfirmPassword { get; set; } = "";

    [Range(typeof(bool), "true", "true", ErrorMessage = "Accept the terms to create an account.")]
    public bool AcceptTerms { get; set; }
}

public sealed class ProfileForm
{
    [Required, StringLength(80), RegularExpression(AccountRules.NamePattern)]
    public string FullName { get; set; } = "";

    [Required, PhoneNumber]
    public string PhoneNumber { get; set; } = "";
}

public sealed class ChangePasswordForm
{
    [Required]
    public string CurrentPassword { get; set; } = "";

    [Required, StrongPassword, StringLength(100)]
    public string NewPassword { get; set; } = "";

    [Required, Compare(nameof(NewPassword))]
    public string ConfirmNewPassword { get; set; } = "";
}
