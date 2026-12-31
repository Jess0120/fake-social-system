using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FakeSocialWebClean.Models;

namespace FakeSocialWebClean.Pages;

[Authorize(Roles = "Admin,User")]
public class EditModel : PageModel
{
    [BindProperty]
    public CaseRecord Input { get; set; } = new();

    public IActionResult OnGet(string id)
    {
        var found = CaseRepository.GetById(id);
        if (found == null)
        {
            return NotFound();
        }

        Input = found;
        return Page();
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (CaseRepository.GetById(Input.CaseId) == null)
        {
            return NotFound();
        }

        CaseRepository.Update(Input,User.Identity!.Name!);
        return RedirectToPage("/Index");
    }
}
