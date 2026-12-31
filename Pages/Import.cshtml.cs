using ClosedXML.Excel;
using FakeSocialWebClean.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FakeSocialWebClean.Pages;

[Authorize(Roles = "Admin,User")]
public class ImportModel : PageModel
{
    [BindProperty]
    public IFormFile? UploadFile { get; set; }

    public bool HasResult { get; set; }
    public int SuccessCount { get; set; }
    public List<string> Errors { get; set; } = new();

    public void OnGet()
    {
    }

    public IActionResult OnGetTemplate()
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("個案匯入");
        sheet.Cell(1, 1).Value = "申請人姓名";
        sheet.Cell(1, 2).Value = "服務類型";
        sheet.Cell(1, 3).Value = "狀態";
        sheet.Cell(2, 1).Value = "假個案戊";
        sheet.Cell(2, 2).Value = "生活補助";
        sheet.Cell(2, 3).Value = "待審核";
        sheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return File(stream.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            "case-import-template.xlsx");
    }

    public IActionResult OnPost()
    {
        HasResult = true;

        if (UploadFile is null || UploadFile.Length == 0)
        {
            Errors.Add("請先選擇 Excel 檔案。");
            return Page();
        }

        if (!Path.GetExtension(UploadFile.FileName)
                .Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
        {
            Errors.Add("只接受 .xlsx 檔案。");
            return Page();
        }

        if (UploadFile.Length > 10 * 1024 * 1024)
        {
            Errors.Add("檔案不可超過 10MB。");
            return Page();
        }

        string[] allowedStatuses = { "待審核", "審核中", "已核准", "已駁回" };

        try
        {
            using var stream = UploadFile.OpenReadStream();
            using var workbook = new XLWorkbook(stream);
            var sheet = workbook.Worksheet(1);

            foreach (var row in sheet.RowsUsed().Skip(1))
            {
                string name = row.Cell(1).GetString().Trim();
                string serviceType = row.Cell(2).GetString().Trim();
                string status = row.Cell(3).GetString().Trim();

                if (name == "" && serviceType == "" && status == "")
                {
                    continue;
                }

                if (name == "" || serviceType == "")
                {
                    Errors.Add($"第 {row.RowNumber()} 列：申請人姓名與服務類型不可空白。");
                    continue;
                }

                if (status == "")
                {
                    status = "待審核";
                }
                else if (!allowedStatuses.Contains(status))
                {
                    Errors.Add($"第 {row.RowNumber()} 列：狀態「{status}」不正確。");
                    continue;
                }

                CaseRepository.Add(new CaseRecord
                {
                    CaseId = CaseRepository.NextCaseId(),
                    ApplicantName = name,
                    ServiceType = serviceType,
                    Status = status,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                });
                SuccessCount++;
            }
        }
        catch (Exception)
        {
            Errors.Add("檔案讀取失敗，請確認是正確的 Excel 檔案。");
        }

        return Page();
    }
}