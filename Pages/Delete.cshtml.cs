using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FakeSocialWebClean.Models;

namespace FakeSocialWebClean.Pages;

[Authorize(Roles = "Admin")]
public class DeleteModel : PageModel
{
    public CaseRecord? Case { get; set; }

    public IActionResult OnGet(string id)
    {
        Case = CaseRepository.GetById(id);
        if (Case == null)
        {
            return NotFound();
        }

        return Page();
    }

    public IActionResult OnPost(string id)
    {
        CaseRepository.Delete(id, User.Identity!.Name!);
        return RedirectToPage("/Index");
    }
}
