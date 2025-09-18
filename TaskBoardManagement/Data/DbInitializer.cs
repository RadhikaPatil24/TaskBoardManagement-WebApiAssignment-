using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using TaskBoardManagement.Data;
using TaskBoardManagement.Models.Domain;
using TaskBoardManagement.Models.Domain;
namespace TaskBoardManagement.Data
{
   

    public static class DbInitializer
    {
        public static void Seed(AppDbContext context)
        {
            // Apply any pending migrations
            context.Database.Migrate();

            // --- Seed Roles if not exist ---
            if (!context.Roles.Any())
            {
                context.Roles.AddRange(
                    new Role { Id = 1, Name = "Admin" },
                    new Role { Id = 2, Name = "Manager" },
                    new Role { Id = 3, Name = "Developer" }
                );
                context.SaveChanges();
            }

            // --- Seed Super Admin if not exist ---
            if (!context.Users.Any(u => u.Email == "superadmin@example.com"))
            {
                // Runtime GUID
                var superAdminId = Guid.NewGuid();

                // Runtime password hash using BCrypt
                string passwordHash = BCrypt.Net.BCrypt.HashPassword("SuperAdmin123!");

                // Create User
                var superAdmin = new User
                {
                    Id = superAdminId,
                    Email = "superadmin@example.com",
                    PasswordHash = passwordHash,
                    RoleId = 1 // Admin role
                };
                context.Users.Add(superAdmin);

                // Create UserProfile (ensure property names match your model)
                context.UserProfiles.Add(new UserProfile
                {
                    UserId = superAdminId,
                    FullName = "Super Admin",
                    Phone = "9999999999" // Use exact property from your model
                });

                context.SaveChanges();
            }
        }
    }
}
