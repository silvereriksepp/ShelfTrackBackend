using App.Domain;
using App.Domain.Identity;
using Base.DAL.Interfaces;
using Base.Interfaces;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace App.DAL.EF;

public class AppDbContext : IdentityDbContext<AppUser, AppRole, Guid>
{
    public DbSet<Item> Items { get; set; } = default!;
    public DbSet<Category> Categories { get; set; } = default!;
    public DbSet<Space> Spaces { get; set; } = default!;
    public DbSet<WishList> WishLists { get; set; } = default!;
    public DbSet<LentOut> LentOuts { get; set; } = default!;
    public DbSet<ItemInCategory> ItemInCategories { get; set; } = default!;
    public DbSet<ItemInSpace> ItemInSpaces { get; set; } = default!;

    public DbSet<AppRefreshToken> AppRefreshTokens { get; set; } = default!;

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Set self-referencing Category relationship to SetNull on delete
        modelBuilder.Entity<Category>()
            .HasOne(c => c.UpperCategory)
            .WithMany(c => c.SubCategories)
            .HasForeignKey(c => c.UpperCategoryId)
            .OnDelete(DeleteBehavior.SetNull);

        // Set self-referencing Category relationship to SetNull on delete
        modelBuilder.Entity<Space>()
            .HasOne(c => c.UpperSpace)
            .WithMany(c => c.SubSpaces)
            .HasForeignKey(c => c.UpperSpaceId)
            .OnDelete(DeleteBehavior.SetNull);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
    {
        var addedEntries =  ChangeTracker.Entries()
            .Where(e => e is { Entity: IDomainMeta});
        foreach (var addedEntry in addedEntries)
        {
            if (addedEntry.State == EntityState.Added)
            {
                (addedEntry.Entity as IDomainMeta)!.CreatedAt = DateTime.UtcNow;
                (addedEntry.Entity as IDomainMeta)!.CreatedBy = "system";
            } else if (addedEntry.State == EntityState.Modified)
            {
                (addedEntry.Entity as IDomainMeta)!.ChangedAt = DateTime.UtcNow;
                (addedEntry.Entity as IDomainMeta)!.ChangedBy = "system";

                addedEntry.Property("CreatedAt").IsModified = false;
                addedEntry.Property("CreatedBy").IsModified = false;
                addedEntry.Property("UserId").IsModified = false;
            }

        }
        return base.SaveChangesAsync(cancellationToken);
    }

    public async Task<int> GetUsersCountAsync()
    {
        var users = await Users.ToListAsync();
        return users.Count;
    }
}