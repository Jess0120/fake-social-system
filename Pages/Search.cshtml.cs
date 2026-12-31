using FakeSocialWebClean.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FakeSocialWebClean.Pages;

[Authorize]
public class SearchModel : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string Keyword { get; set; } = "";

    public List<CaseRecord> Cases { get; set; } = new();
    public List<GroupRecord> Groups { get; set; } = new();
    public List<RepairRecord> Repairs { get; set; } = new();
    public bool CanSeeCasesAndGroups { get; set; }

    public void OnGet()
    {
        bool isAdmin = User.IsInRole("Admin");
        bool isEngineer = User.IsInRole("Engineer");
        string username = User.Identity?.Name ?? "";
        CanSeeCasesAndGroups = !isEngineer;

        if (string.IsNullOrWhiteSpace(Keyword))
        {
            return;
        }

        string k = Keyword.Trim();

        if (CanSeeCasesAndGroups)
        {
            Cases = CaseRepository.GetAll()
                .Where(c => c.CaseId.Contains(k, StringComparison.OrdinalIgnoreCase)
                    || c.ApplicantName.Contains(k, StringComparison.OrdinalIgnoreCase)
                    || c.ServiceType.Contains(k, StringComparison.OrdinalIgnoreCase)
                    || c.Status.Contains(k, StringComparison.OrdinalIgnoreCase))
                .ToList();

            Groups = CaseRepository.GetGroups()
                .Where(g => g.Name.Contains(k, StringComparison.OrdinalIgnoreCase)
                    || g.Leader.Contains(k, StringComparison.OrdinalIgnoreCase)
                    || g.District.Contains(k, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        Repairs = CaseRepository.GetRepairs()
            .Where(r => isAdmin
                || (isEngineer ? r.AssignedTo == username : r.CreatedBy == username))
            .Where(r => r.Title.Contains(k, StringComparison.OrdinalIgnoreCase)
                || r.Location.Contains(k, StringComparison.OrdinalIgnoreCase)
                || r.District.Contains(k, StringComparison.OrdinalIgnoreCase)
                || r.Status.Contains(k, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}