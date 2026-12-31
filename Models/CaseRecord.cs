using System.ComponentModel.DataAnnotations;

namespace FakeSocialWebClean.Models;

public class CaseRecord
{
    public string CaseId { get; set; } = "";

    [Required(ErrorMessage = "請輸入申請人姓名")]
    public string ApplicantName { get; set; } = "";

    public string ServiceType { get; set; } = "";
    public string Status { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
