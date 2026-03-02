namespace Ged.Domain.Entities;

public class User : BaseEntity
{
    public string Username { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public int RoleId { get; private set; }
    public bool IsActive { get; private set; } = true;
    
    public Role Role { get; set; } = null!;
    public ICollection<Document> Documents { get; set; } = new List<Document>();

    private User() { }

    public User(string username, string email, string passwordHash, int roleId)
    {
        SetUsername(username);
        SetEmail(email);
        PasswordHash = passwordHash;
        RoleId = roleId;
    }

    public void SetUsername(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username cannot be empty");
        Username = username;
    }

    public void SetEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new ArgumentException("Invalid email");
        Email = email;
    }

    public void SetPassword(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Password hash cannot be empty");
        PasswordHash = passwordHash;
    }

    public void Deactivate() => IsActive = false;
    public void Activate() => IsActive = true;
}
