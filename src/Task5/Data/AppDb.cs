using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Task5.Data;

public class AppDb(DbContextOptions<AppDb> options) : DbContext(options), IDataProtectionKeyContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<DataProtectionKey> DataProtectionKeys => Set<DataProtectionKey>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.HasPostgresExtension("citext");
        model.Entity<User>(user =>
        {
            user.Property(u => u.Email).HasColumnType("citext");
            user.HasIndex(u => u.Email).IsUnique();
            user.HasIndex(u => u.ConfirmationToken).IsUnique();
        });
    }
}
