using FakeSocialWebClean.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FakeSocialWebClean.Pages;

[Authorize(Roles = "Admin")]
public class RepairAdminModel : PageModel
{
    public List<RepairRecord> Repairs { get; set; } = new();
    public List<string> Engineers { get; set; } = new();
    public Dictionary<int, List<RepairComment>> CommentsByRepair { get; set; } = new();

    public void OnGet()
    {
        CaseRepository.MarkCommentsRead(User.Identity!.Name!, User.IsInRole("Admin"));
        Repairs = CaseRepository.GetRepairs();
        Engineers = CaseRepository.GetUsers()
            .Where(u => u.Role == "Engineer")
            .Select(u => u.Username)
            .ToList();
        CommentsByRepair = CaseRepository.GetRepairComments()
            .GroupBy(c => c.RepairId)
            .ToDictionary(g => g.Key, g => g.ToList());
    }

    public IActionResult OnPostStatus(int id, string status)
    {
        CaseRepository.UpdateRepairStatus(id, status);
        return RedirectToPage();
    }

    public IActionResult OnPostAssign(int id, string engineer)
    {
        if (!string.IsNullOrWhiteSpace(engineer))
        {
            CaseRepository.AssignRepair(id, engineer);
            TempData["Toast"] = $"已派工給{engineer}";
        }
        return RedirectToPage();
    }

    public IActionResult OnPostDelete(int id)
    {
        CaseRepository.DeleteRepair(id);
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