using FakeSocialWebClean.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FakeSocialWebClean.Pages;

[Authorize(Roles = "Engineer")]
public class MyRepairsModel : PageModel
{
    public List<RepairRecord> Repairs { get; set; } = new();

    public Dictionary<int, List<RepairComment>> CommentsByRepair { get; set; } = new();

    public void OnGet()
    {
        CaseRepository.MarkCommentsRead(User.Identity!.Name!, User.IsInRole("Admin"));
        Repairs = CaseRepository.GetRepairs()
            .Where(r => r.AssignedTo == User.Identity!.Name)
            .ToList();
        CommentsByRepair = CaseRepository.GetRepairComments()
            .GroupBy(c => c.RepairId)
            .ToDictionary(g => g.Key, g => g.ToList());
    }

    public IActionResult OnPostClose(int id)
    {
        var mine = CaseRepository.GetRepairs()
            .Any(r => r.Id == id && r.AssignedTo == User.Identity!.Name);
        if (mine)
        {
            CaseRepository.UpdateRepairStatus(id, "已結案");
            TempData["Toast"] = "已結案";
        }
        return RedirectToPage();
    }

    public IActionResult OnPostComment(int repairId, string commentContent)
    {
        CaseRepository.TryAddRepairComment(
            repairId,
            User.Identity!.Name ?? "",
            User.IsInRole("Admin"),
            commentContent);
        return RedirectToPage();
    }
}