namespace FakeSocialWebClean.Models;

public class RepairRecord
{
    public string Priority { get; set; } = "中";
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Location { get; set; } = "";
    public string ContactName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string District { get; set; } = "";
    public string Status { get; set; } = "待處理";
    public string CreatedAt { get; set; } = "";
    public string AssignedTo { get; set; } = "";
    public string CreatedBy { get; set; } = "";
}