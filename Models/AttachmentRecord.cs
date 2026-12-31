namespace FakeSocialWebClean.Models;

public class AttachmentRecord
{
    public int Id { get; set; }
    public string CaseId { get; set; } = "";
    public string FileName { get; set; } = "";
    public string StoredName { get; set; } = "";
    public string UploadedAt { get; set; } = "";
}