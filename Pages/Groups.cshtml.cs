using Microsoft.AspNetCore.Authorization;
using FakeSocialWebClean.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FakeSocialWebClean.Pages;

[Authorize(Roles = "Admin,User")]
public class GroupsModel : PageModel
{
    public List<GroupRecord> Groups { get; set; } = new();

    [BindProperty]
    public GroupRecord NewGroup { get; set; } = new();

    public string? Error { get; set; }

    public void OnGet()
    {
        Groups = CaseRepository.GetGroups();
    }

    public IActionResult OnPost()
    {
        Groups = CaseRepository.GetGroups();
        if (string.IsNullOrWhiteSpace(NewGroup.Name) ||
            string.IsNullOrWhiteSpace(NewGroup.Leader) ||
            string.IsNullOrWhiteSpace(NewGroup.District))
        {
            Error = "團體名稱、負責人、所在地都要填。";
            return Page();
        }
        CaseRepository.AddGroup(NewGroup);
        return RedirectToPage();
    }

    public IActionResult OnPostDelete(int id)
    {
        if (!User.IsInRole("Admin"))
        {
            return Forbid();
        }

        CaseRepository.DeleteGroup(id);
        return RedirectToPage();
    }
}