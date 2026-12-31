using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FakeSocialWebClean.Models;

namespace FakeSocialWebClean.Pages;

[Authorize(Roles = "Admin")]
public class AuditLogModel : PageModel
{
    public List<(string CaseId, string Action, string CreatedAt, string Operator)> Logs { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string Operator { get; set; } = "";

    [BindProperty(SupportsGet = true)]
    public string Action { get; set; } = "";

    public void OnGet()
    {
        Logs = CaseRepository.GetLogs(Operator, Action);
    }
    public IActionResult OnGetExport()
    {
        var logs = CaseRepository.GetLogs(Operator, Action);
        var builder = new System.Text.StringBuilder();
        builder.AppendLine("個案編號,操作,時間,操作者");
        foreach (var log in logs)
        {
            builder.AppendLine($"{log.CaseId},{log.Action},{log.CreatedAt},{log.Operator}");
        }
        var bytes = System.Text.Encoding.UTF8.GetPreamble()
            .Concat(System.Text.Encoding.UTF8.GetBytes(builder.ToString()))
            .ToArray();
        return File(bytes, "text/csv", "audit-log.csv");
    }
}