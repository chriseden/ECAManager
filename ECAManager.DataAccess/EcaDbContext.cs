using ECAManager.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECAManager.DataAccess
{
    public class EcaDbContext : DbContext
    {
        public EcaDbContext(DbContextOptions<EcaDbContext> options) : base(options) { }

        public DbSet<Account> Accounts { get; set; }
        public DbSet<MeterReading> MeterReadings { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Account>()
                .Property(a => a.DateCreated)
                .HasDefaultValueSql("GETUTCDATE()");

            modelBuilder.Entity<MeterReading>()
                .Property(a => a.DateCreated)
                .HasDefaultValueSql("GETUTCDATE()");

            modelBuilder.Entity<MeterReading>()
                .HasIndex(m => new { m.AccountId, m.MeterReadingDateTime })
                .IsUnique();
        }
    }
}