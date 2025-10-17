using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using TaperingCompanion.Core.Constants;
using TaperingCompanion.Core.Entities;

namespace TaperingCompanion.Infrastructure.Data;

public class DataSeeder
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;

    public DataSeeder(ApplicationDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public void Seed()
    {
        if (_context.Users.Any())
        {
            return;
        }

        var username = _configuration.GetValue<string>("SeedUser:Username");
        var password = _configuration.GetValue<string>("SeedUser:Password");

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            return;
        }

        var passwordHasher = new PasswordHasher<User>();
        var passwordHash = passwordHasher.HashPassword(null!, password);
        
        var adminUser = new User
        {
            Id = Guid.Parse("a1b2c3d4-e5f6-4a9b-8c7d-1e2f3a4b5c6d"),
            Username = username,
            Role = UserRoles.Admin,
            CreatedAt = new DateTime(2025, 10, 15, 0, 0, 0, DateTimeKind.Utc),
            PasswordHash = passwordHash
        };

        _context.Users.Add(adminUser);
        _context.SaveChanges();
    }
}