using System.Security.Cryptography;
using System.Text;

namespace Shared.Helpers;

public static class PasswordHasher
{
    public static void CreatePasswordHash(
        string password,
        out byte[] passwordHash,
        out byte[] passwordSalt)
    {
        using var hmac = new HMACSHA512();

        passwordSalt = hmac.Key;

        passwordHash = hmac.ComputeHash(
            Encoding.UTF8.GetBytes(password));
    }

    public static bool VerifyPasswordHash(
        string password,
        byte[] storedHash,
        byte[] storedSalt)
    {
        using var hmac = new HMACSHA512(storedSalt);//using same salt of registration at that time

        var computedHash = hmac.ComputeHash(
            Encoding.UTF8.GetBytes(password));//convert in bytes

        return computedHash.SequenceEqual(storedHash);//compare
    }
}