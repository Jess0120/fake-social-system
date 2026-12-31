using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FakeSocialWebClean.Models;
using System.Security.Cryptography.X509Certificates;

namespace FakeSocialWebClean.Pages;

[Authorize(Roles = "Admin,User")]
public class IndexModel : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string? Keyword { get; set; }
    [BindProperty(SupportsGet = true)]
    public string? StatusFilter { get; set; }

    [BindProperty(SupportsGet = true)]
    public int PageNumber { get; set; } = 1;
    public int TotalPages { get; set; }
    public const int PageSize = 5;
    [BindProperty(SupportsGet = true)]
    public string? SortBy { get; set; }

    public List<CaseRecord> Cases { get; set; } = new();
    public Dictionary<string, int> StatusCounts { get; set; } = new();
    public int TotalCases { get; set; }
    public int PendingCases { get; set; }
    public int OpenRepairs { get; set; }

    public void OnGet()
    {
        StatusCounts = CaseRepository.CountByStatus();
        Cases = CaseRepository.GetAll();
        TotalCases = Cases.Count;
        PendingCases = Cases.Count(c => c.Status == "待審核");
        OpenRepairs = CaseRepository.GetRepairs().Count(r => r.Status != "已結案");

        if (!string.IsNullOrWhiteSpace(Keyword))
        {
            var keyword = Keyword.Trim();
            Cases = Cases
                .Where(c => c.CaseId.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                    || c.ApplicantName.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                    || c.ServiceType.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        if (!string.IsNullOrWhiteSpace(StatusFilter))
        {
            Cases = Cases
                .Where(c => c.Status == StatusFilter)
                .ToList();
        }
        Cases = SortBy switch
        {
            "updated" => Cases.OrderByDescending(c => c.UpdatedAt).ToList(),
            "updated_asc" => Cases.OrderBy(c => c.UpdatedAt).ToList(),
            "id_desc" => Cases.OrderByDescending(c => c.CaseId).ToList(),
            _ => Cases.OrderBy(c => c.CaseId).ToList()
        };

        TotalPages = (int)Math.Ceiling(Cases.Count / (double)PageSize);
        if (PageNumber < 1) PageNumber = 1;
        if (PageNumber > TotalPages && TotalPages > 0) PageNumber = TotalPages;
        Cases = Cases.Skip((PageNumber - 1) * PageSize).Take(PageSize).ToList();
    }
    public IActionResult OnGetExport()
    {
        var cases = CaseRepository.GetAll();
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("編號,申請人,服務類型,狀態,建立時間,更新時間");
        foreach (var c in cases)
        {
            sb.AppendLine($"{c.CaseId},{c.ApplicantName},{c.ServiceType},{c.Status},{c.CreatedAt:yyyy-MM-dd HH:mm:ss},{c.UpdatedAt:yyyy-MM-dd HH:mm:ss}");
        }
        var bytes = System.Text.Encoding.UTF8.GetPreamble()
        .Concat(System.Text.Encoding.UTF8.GetBytes(sb.ToString()))
        .ToArray();
        return File(bytes, "text/csv", "cases.csv");
    }
}
