namespace FakeSocialWebClean.Models;

public class RepairComment
{
    public int Id { get; set; }
    public int RepairId { get; set; }
    public string Author { get; set; } = "";
    public string Content { get; set; } = "";
    public string CreatedAt { get; set; } = "";
}