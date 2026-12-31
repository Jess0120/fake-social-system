using FakeSocialWebClean.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FakeSocialWebClean.Pages;

[Authorize(Roles = "Admin")]
public class UsersModel : PageModel
{
    public List<(string Username, string Role)> Users { get; set; } = new();

    [BindProperty]
    public string NewUsername { get; set; } = "";

    [BindProperty]
    public string NewPassword { get; set; } = "";

    [BindProperty]
    public string NewRole { get; set; } = "User";

    public void OnGet()
    {
        Users = CaseRepository.GetUsers();
    }

    public IActionResult OnPostAdd()
    {
        var username = NewUsername.Trim();
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(NewPassword))
        {
            TempData["Toast"] = "帳號和密碼都要填";
            return RedirectToPage();
        }

        var role = NewRole switch { "Admin" => "Admin", "Engineer" => "Engineer", _ => "User" };
        var added = CaseRepository.AddUser(username, NewPassword, role);
        TempData["Toast"] = added ? "帳號新增成功" : "這個帳號已經存在";
        return RedirectToPage();
    }

    public IActionResult OnPostResetPassword(string username, string newPassword)
    {
        if (string.IsNullOrWhiteSpace(newPassword))
        {
            TempData["Toast"] = "新密碼不能空白";
            return RedirectToPage();
        }

        CaseRepository.ChangePassword(username, newPassword);
        CaseRepository.ResetLoginFailures(username);
        TempData["Toast"] = "密碼已重設";
        return RedirectToPage();
    }

    public IActionResult OnPostDelete(string username)
    {
        if (username == "admin" || username == User.Identity?.Name)
        {
            TempData["Toast"] = "不能刪除 admin 或自己";
            return RedirectToPage();
        }

        CaseRepository.DeleteUser(username);
        TempData["Toast"] = "帳號已刪除";
        return RedirectToPage();
    }
}