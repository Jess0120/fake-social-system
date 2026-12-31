using FakeSocialWebClean.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FakeSocialWebClean.Pages;

public class RepairsModel : PageModel
{
    public List<RepairRecord> Repairs { get; set; } = new();

    [BindProperty]
    public RepairRecord NewRepair { get; set; } = new();

    public Dictionary<int, List<RepairComment>> CommentsByRepair { get; set; } = new();

    public string? Error { get; set; }

    public void OnGet()
    {
        CaseRepository.MarkCommentsRead(User.Identity!.Name!, User.IsInRole("Admin"));
        Repairs = CaseRepository.GetRepairs();
        CommentsByRepair = CaseRepository.GetRepairComments()
            .GroupBy(c => c.RepairId)
            .ToDictionary(g => g.Key, g => g.ToList());
    }

    public IActionResult OnPost()
    {
        Repairs = CaseRepository.GetRepairs();
        if (NewRepair.Title.Trim().Length < 5)
        {
            Error = "報修事項至少 5 個字，請寫清楚一點。";
            return Page();
        }
        if (string.IsNullOrWhiteSpace(NewRepair.Location) ||
            string.IsNullOrWhiteSpace(NewRepair.ContactName) ||
            string.IsNullOrWhiteSpace(NewRepair.District))
        {
            Error = "地點、聯絡人、所在地都要填。";
            return Page();
        }
        var phone = NewRepair.Phone.Replace("-", "").Replace(" ", "");
        if (phone.Length < 9 || !phone.All(char.IsDigit))
        {
            Error = "電話格式不正確，請填正確電話。";
            return Page();
        }
        NewRepair.CreatedBy = User.Identity!.Name ?? "";
        var duplicate = CaseRepository.GetRepairs().Any(r =>
    r.CreatedBy == NewRepair.CreatedBy &&
    r.Title == NewRepair.Title.Trim() &&
    DateTime.TryParse(r.CreatedAt, out var created) &&
    (DateTime.Now - created).TotalSeconds < 10);
        if (duplicate)
        {
            return RedirectToPage();
        }
        CaseRepository.AddRepair(NewRepair);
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
