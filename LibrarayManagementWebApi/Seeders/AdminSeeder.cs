using DAL.Data;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Shared.Helpers;

namespace API.Seeders
{
    public static class AdminSeeder
    {
        public static async Task SeedAsync(APPDbContext context)
        {
            
            if (await context.GetDbSet<User>()
                .AnyAsync(u => u.Role == Roles.Admin))
                return;

           
            PasswordHasher.CreatePasswordHash(
                "Admin@123",
                out byte[] passwordHash,
                out byte[] passwordSalt);

            // Create Admin user
            var admin = User.Create(
                "admin",
                "admin@library.com",
                passwordHash,
                passwordSalt,
                Roles.Admin);

           
            context.GetDbSet<User>().Add(admin);

            await context.SaveChangesAsync();
        }
    }
}