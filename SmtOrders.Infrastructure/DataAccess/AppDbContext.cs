using Microsoft.EntityFrameworkCore;
using SmtOrders.Domain.Entities;

namespace SmtOrders.Infrastructure.DataAccess;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Board> Boards => Set<Board>();
    public DbSet<Component> Components => Set<Component>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Order>(e =>
        {
            e.Property(o => o.Description)
             .IsRequired()
             .HasMaxLength(500);
            e.HasMany(o => o.Boards)
             .WithOne(b => b.Order)
             .HasForeignKey(b => b.OrderId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Board>(e =>
        {
            e.Property(b => b.Description)
             .IsRequired()
             .HasMaxLength(500);

            e.HasMany(o => o.Components)
             .WithOne(b => b.Board)
             .HasForeignKey(b => b.BoardId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Component>(e =>
        {
            e.Property(c => c.Description)
             .IsRequired()
             .HasMaxLength(500);
        });
    }
}
