using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TripWise.Domain;
using TripWise.Web.Models;

namespace TripWise.Web.Controllers;

[Route("account")]
public sealed class AccountController(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager) : Controller
{
    [HttpPost("profile")]
    [Authorize(Roles = "User")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateProfile([FromForm] ProfileForm request)
    {
        if (!ModelState.IsValid)
            return Redirect("/user/profile?profileError=invalid");

        var user = await userManager.GetUserAsync(User);
        if (user is null)
            return Challenge();

        var nameParts = AccountRules.SplitName(request.FullName);
        user.FirstName = nameParts.First;
        user.LastName = nameParts.Last;
        user.PhoneNumber = AccountRules.NormalizePhone(request.PhoneNumber);

        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
            return Redirect("/user/profile?profileError=save");

        await signInManager.RefreshSignInAsync(user);
        return Redirect("/user/profile?profileSaved=true");
    }

    [HttpPost("change-password")]
    [Authorize(Roles = "User")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword([FromForm] ChangePasswordForm request)
    {
        if (!ModelState.IsValid)
            return Redirect("/user/profile?passwordError=invalid");

        var user = await userManager.GetUserAsync(User);
        if (user is null)
            return Challenge();

        var result = await userManager.ChangePasswordAsync(
            user, request.CurrentPassword, request.NewPassword);
        if (!result.Succeeded)
        {
            var error = result.Errors.Any(identityError => identityError.Code == "PasswordMismatch")
                ? "current"
                : "policy";
            return Redirect($"/user/profile?passwordError={error}");
        }

        await signInManager.RefreshSignInAsync(user);
        return Redirect("/user/profile?passwordChanged=true");
    }

    [HttpPost("logout")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        // Ends the session on this site only. In the Admin Panel "/" then shows the admin login.
        await signInManager.SignOutAsync();
        return Redirect("/");
    }
}
