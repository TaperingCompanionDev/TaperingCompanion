using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TaperingCompanion.Core.Constants;
using TaperingCompanion.Core.Entities;

namespace TaperingCompanion.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    private readonly IConfiguration _configuration;
    
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IConfiguration configuration) : base(options)
    {
        _configuration = configuration;
    }

    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        SeedAdminUser(modelBuilder);
    }

    private void SeedAdminUser(ModelBuilder modelBuilder)
    {
        var seedUserSection = _configuration.GetSection("SeedUser");
        var username = seedUserSection["Username"];
        var password = seedUserSection["Password"];

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            return;
        }

        var passwordHasher = new PasswordHasher<User>();
        
        modelBuilder.Entity<User>().HasData(new 
        {
            Id = Guid.NewGuid(),
            Username = username,
            Role = UserRoles.Admin,
            CreatedAt = DateTime.UtcNow,
            PasswordHash = passwordHasher.HashPassword(null!, password) 
        });
    }
}