using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FakeSocialWebClean.Models;

namespace FakeSocialWebClean.Pages;

[Authorize(Roles = "Admin,User")]
public class CreateModel : PageModel
{
    [BindProperty]
    public CaseRecord Input { get; set; } = new();

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        Input.CaseId = CaseRepository.NextCaseId();
        Input.Status = "待審核";
        CaseRepository.Add(Input, User.Identity!.Name!);
        TempData["Toast"] = "個案新增成功";
        return RedirectToPage("/Index");
    }
}
