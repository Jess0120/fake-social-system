using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FakeSocialWebClean.Models;

namespace FakeSocialWebClean.Pages;

[Authorize]
public class ChangePasswordModel : PageModel
{
    [BindProperty]
    public string OldPassword { get; set; } = "";

    [BindProperty]
    public string NewPassword { get; set; } = "";

    [BindProperty]
    public string ConfirmPassword { get; set; } = "";

    public string Message { get; set; } = "";

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        var username = User.Identity!.Name!;

        if (CaseRepository.ValidateUser(username, OldPassword) == null)
        {
            Message = "舊密碼不正確。";
            return Page();
        }

        if (NewPassword.Length < 4)
        {
            Message = "新密碼至少要 4 個字。";
            return Page();
        }

        if (NewPassword != ConfirmPassword)
        {
            Message = "新密碼兩次輸入不一致。";
            return Page();
        }

        CaseRepository.ChangePassword(username, NewPassword);
        Message = "密碼已變更，下次登入請用新密碼。";
        return Page();
    }
}