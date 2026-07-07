using BankManagement.DTOs;
using BankManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace BankManagement.MyDbcontext
{
    public class BankDbContext:DbContext
    {
        public BankDbContext(DbContextOptions<BankDbContext> options) : base(options)
            
        {
        }
        public DbSet<User>users { get; set; }
        public DbSet<Role>roles { get; set; }
        public DbSet<Customer>customers { get; set; }
        public DbSet<Account> accounts { get; set; }
        public DbSet<Loan> loans { get; set; }
        public DbSet<Transaction> transactions { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId);

            base.OnModelCreating(modelBuilder);
        }
    }
}
