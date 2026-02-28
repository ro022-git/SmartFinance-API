using Microsoft.EntityFrameworkCore;
using SmartFinance.API.Modules.Auth.Entities;
using SmartFinance.API.Modules.Finance.Entities;

namespace SmartFinance.API.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<User> Users { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Expense> Expenses { get; set; }
    public DbSet<Income> Incomes { get; set; }
    public DbSet<Loan> Loans { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Expense>()
            .HasOne(e => e.Category)
            .WithMany(c => c.Expenses)
            .HasForeignKey(e => e.CategoryId);

        modelBuilder.Entity<Expense>()
            .HasOne(e => e.Loan)
            .WithMany(l => l.Payments)
            .HasForeignKey(e => e.LoanId);

        modelBuilder.Entity<Income>()
            .HasOne(i => i.Category)
            .WithMany()
            .HasForeignKey(i => i.CategoryId);

        modelBuilder.Entity<Expense>()
            .Property(e => e.Amount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Income>()
            .Property(i => i.Amount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Loan>()
            .Property(l => l.TotalAmount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Loan>()
            .Property(l => l.RemainingAmount)
            .HasPrecision(18, 2);
    }
}