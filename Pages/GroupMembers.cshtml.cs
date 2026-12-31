using Microsoft.AspNetCore.Authorization;
using FakeSocialWebClean.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FakeSocialWebClean.Pages;

[Authorize(Roles = "Admin,User")]
public class GroupMembersModel : PageModel
{
    public GroupRecord? Group { get; set; }
    public List<MemberRecord> Members { get; set; } = new();
    public string? Error { get; set; }

    public IActionResult OnGet(int id)
    {
        Group = CaseRepository.GetGroupById(id);
        if (Group == null) return NotFound();
        Members = CaseRepository.GetMembers(id);
        return Page();
    }

    public IActionResult OnPostAdd(int id, string name, string role)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            Error = "成員姓名要填。";
            Group = CaseRepository.GetGroupById(id);
            Members = CaseRepository.GetMembers(id);
            return Page();
        }
        CaseRepository.AddMember(new MemberRecord
        {
            GroupId = id,
            Name = name.Trim(),
            Role = string.IsNullOrWhiteSpace(role) ? "成員" : role.Trim()
        });
        TempData["Toast"] = "成員新增成功";
        return RedirectToPage(new { id });
    }

    public IActionResult OnPostDelete(int id, int memberId)
    {
        if (!User.IsInRole("Admin"))
        {
            return Forbid();
        }

        CaseRepository.DeleteMember(memberId, id);
        TempData["Toast"] = "成員已刪除";
        return RedirectToPage(new { id });
    }
}