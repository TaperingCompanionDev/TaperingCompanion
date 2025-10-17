using Microsoft.EntityFrameworkCore;
using TaperingCompanion.Core.Entities;

namespace TaperingCompanion.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
        
    }

    public DbSet<User> Users { get; set; }
}