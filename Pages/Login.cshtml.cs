using FakeSocialWebClean.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace FakeSocialWebClean.Pages;

[AllowAnonymous]
public class LoginModel : PageModel
{
    [BindProperty]
    public string Username { get; set; } = "";
    [BindProperty]
    public string Password { get; set; } = "";
    public string? Error { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        var lockedUntil = CaseRepository.GetLockedUntil(Username);
        if (lockedUntil != null && lockedUntil > DateTime.Now)
        {
            Error = $"帳號已鎖定，請於 {lockedUntil:HH:mm} 後再試";
            return Page();
        }

        string? role = CaseRepository.ValidateUser(Username, Password);

        if (role != null)
        {
            CaseRepository.ResetLoginFailures(Username);
            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, Username),
            new Claim(ClaimTypes.Role, role)
        };
            var identity = new ClaimsIdentity(claims, "Cookies");
            await HttpContext.SignInAsync("Cookies", new ClaimsPrincipal(identity));
            return RedirectToPage(role == "Engineer" ? "/MyRepairs" : "/Index");
        }

        CaseRepository.RegisterLoginFailure(Username);
        Error = "帳號或密碼錯誤";
        return Page();
    }
}