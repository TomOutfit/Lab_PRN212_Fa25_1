namespace BusinessObjects.Models;

public class Account
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty; // Plaintext for demo only
    public string Role { get; set; } = "User"; // e.g., Admin/User
}

// Additional model aligned with provided schema
public class AccountMember
{
    public string MemberID { get; set; } = string.Empty;
    public string MemberPassword { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? EmailAddress { get; set; }
    public int? MemberRole { get; set; }
}