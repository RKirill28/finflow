using FinFlow.Domain.Models;
using Microsoft.EntityFrameworkCore;


namespace FinFlow.Data;

public class AppDbContext : DbContext
{
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<TransactionTag> TransactionTags => Set<TransactionTag>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<CardType> CardTypes => Set<CardType>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Category>()
            .ToTable(t => t.HasCheckConstraint("CK_ColorHexConstraint", "Color ~* '^#[a-f0-9]{6}$'"));
    }
}