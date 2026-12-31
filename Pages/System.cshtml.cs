using FakeSocialWebClean.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FakeSocialWebClean.Pages;

[Authorize(Roles = "Admin")]
public class SystemModel : PageModel
{
    public int CaseCount { get; set; }
    public int RepairCount { get; set; }
    public int GroupCount { get; set; }
    public int PendingRepairs { get; set; }

    public void OnGet()
    {
        CaseCount = CaseRepository.GetAll().Count;
        var repairs = CaseRepository.GetRepairs();
        RepairCount = repairs.Count;
        PendingRepairs = repairs.Count(r => r.Status == "待處理");
        GroupCount = CaseRepository.GetGroups().Count;
    }
}