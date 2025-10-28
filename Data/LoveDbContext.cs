using Microsoft.EntityFrameworkCore;
using LoveCalculator.Models;

namespace LoveCalculator.Data
{
    public class LoveDbContext : DbContext
    {
        public LoveDbContext(DbContextOptions<LoveDbContext> options) : base(options)
        {
        }

        public DbSet<Person> Persons { get; set; } = null!;
        public DbSet<LoveResult> LoveResults { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Person>(b =>
            {
                b.HasKey(p => p.Id);
                b.Property(p => p.Name).HasMaxLength(50).IsRequired();
            });

            modelBuilder.Entity<LoveResult>(b =>
            {
                b.HasKey(r => r.Id);
                b.Property(r => r.Me).HasMaxLength(50).IsRequired();
                b.Property(r => r.BoyfriendOrGirlfriend).HasMaxLength(50).IsRequired();
                b.Property(r => r.Score).IsRequired();
                b.Property(r => r.ResultText).IsRequired();
            });
        }
    }
}
