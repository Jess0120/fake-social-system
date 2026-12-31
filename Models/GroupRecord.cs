namespace FakeSocialWebClean.Models;

public class GroupRecord
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Leader { get; set; } = "";
    public int MemberCount { get; set; }
    public string District { get; set; } = "";
    public string CreatedAt { get; set; } = "";
}