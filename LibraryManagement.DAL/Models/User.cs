using Shared.Helpers;
using System.ComponentModel.DataAnnotations;

namespace DAL.Models;

public partial class User
{
    [Key]
    public int UserId { get; private set; }

    public string Username { get; private set; } = string.Empty;

    public string Email { get; private set; } = string.Empty;

    public byte[] PasswordHash { get; private set; } = Array.Empty<byte>();

    public byte[] PasswordSalt { get; private set; } = Array.Empty<byte>();

    public Roles Role { get; private set; }

    private User()
    {
    }

    public static User Create (
        string username,
           string email,
        byte[] passwordHash,
        byte[] passwordSalt,
        Roles role)
    {
        return new User
        {
            Username = username,
           Email = email,
            PasswordHash = passwordHash,
            PasswordSalt = passwordSalt,
            Role = role
        };
    }
}