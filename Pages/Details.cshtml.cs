using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FakeSocialWebClean.Models;

namespace FakeSocialWebClean.Pages;

[Authorize(Roles = "Admin,User")]
public class DetailsModel : PageModel
{
    public CaseRecord? Case { get; set; }
    public List<AttachmentRecord> Attachments { get; set; } = new();

    private static readonly string[] AllowedExtensions =
        { ".pdf", ".jpg", ".jpeg", ".png", ".docx", ".xlsx" };
    private const long MaxFileSize = 10 * 1024 * 1024;

    public IActionResult OnGet(string id)
    {
        Case = CaseRepository.GetById(id);
        if (Case == null)
        {
            return NotFound();
        }
        Attachments = CaseRepository.GetAttachments(id);
        return Page();
    }

    public async Task<IActionResult> OnPostUploadAsync(string id, IFormFile upload)
    {
        Case = CaseRepository.GetById(id);
        if (Case == null)
        {
            return NotFound();
        }
        if (upload != null && upload.Length > 0)
        {
            var extension = Path.GetExtension(upload.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
            {
                TempData["Toast"] = "不允許的檔案類型，只接受 pdf、jpg、png、docx、xlsx";
                return RedirectToPage(new { id });
            }
            if (upload.Length > MaxFileSize)
            {
                TempData["Toast"] = "檔案太大，單檔上限 10MB";
                return RedirectToPage(new { id });
            }

            var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            Directory.CreateDirectory(folder);
            var storedName = Guid.NewGuid().ToString("N") + extension;
            var path = Path.Combine(folder, storedName);
            using var stream = new FileStream(path, FileMode.Create);
            await upload.CopyToAsync(stream);
            CaseRepository.AddAttachment(new AttachmentRecord
            {
                CaseId = id,
                FileName = upload.FileName,
                StoredName = storedName
            });
            TempData["Toast"] = "附件上傳成功";
        }
        return RedirectToPage(new { id });
    }
    public IActionResult OnPostDeleteAttachment(string id, int attachmentId)
    {
        if (!User.IsInRole("Admin"))
        {
            return Forbid();
        }

        CaseRepository.DeleteAttachment(attachmentId);
        return RedirectToPage(new { id });
    }
    public IActionResult OnGetDownload(string id, int attachmentId)
    {
        var attachment = CaseRepository.GetAttachmentById(attachmentId);
        if (attachment == null || attachment.CaseId != id)
        {
            return NotFound();
        }

        var path = Path.Combine(
            Directory.GetCurrentDirectory(),
            "wwwroot",
            "uploads",
            Path.GetFileName(attachment.StoredName));

        if (!System.IO.File.Exists(path))
        {
            return NotFound();
        }

        return PhysicalFile(path, "application/octet-stream", attachment.FileName);
    }
}