namespace FakeSocialWebClean.Models;

public class MemberRecord
{
    public int Id { get; set; }
    public int GroupId { get; set; }
    public string Name { get; set; } = "";
    public string Role { get; set; } = "";
    public string JoinedAt { get; set; } = "";
}