namespace opentelegram.Models;
public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string AvatarPath { get; set; } = string.Empty;
    public UserRole UserRole { get; set; } = UserRole.User;
}

public enum UserRole
{
    User = 0,
    Moderator = 1,
    Admin = 2
}