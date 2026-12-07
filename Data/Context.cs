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
    public DbSet<Budget> Budgets => Set<Budget>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Category>()
            .ToTable(t => t.HasCheckConstraint("CK_ColorHexConstraint", "Color ~* '^#[a-f0-9]{6}$'"));
        
        modelBuilder.Entity<CardType>()
            .ToTable(t => t.HasCheckConstraint("CK_StartHexColorHexConstraint", "StartHexColor ~* '^#[a-f0-9]{6}$'"));
        
        modelBuilder.Entity<CardType>()
            .ToTable(t => t.HasCheckConstraint("CK_StopHexColorHexConstraint", "StopHexColor ~* '^#[a-f0-9]{6}$'"));
        
        modelBuilder.Entity<CardType>()
            .ToTable(t => t.HasCheckConstraint("CK_BorderColorHexConstraint", "BorderHexColor ~* '^#[a-f0-9]{6}$'"));
        
        modelBuilder.Entity<CardType>()
            .ToTable(t => t.HasCheckConstraint("CK_TextColorHexConstraint", "TextHexColor ~* '^#[a-f0-9]{6}$'"));
        
        modelBuilder.Entity<Budget>().HasIndex(b => new { b.CategoryId, b.AccountId, b.Period }).IsUnique().AreNullsDistinct(); // составной уникальный индекс
            // который привязывается на три поля
            // AreNullsDistinct это чтобы учитывались null
    }
}