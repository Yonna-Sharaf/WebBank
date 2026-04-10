using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Persistance.Data.Context
{
    public class BankDbContext : DbContext
    {
        public BankDbContext(DbContextOptions<BankDbContext> options) : base(options) { }


        public DbSet<Account> Accounts => Set<Account>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<TransactionRecord> TransactionRecords => Set<TransactionRecord>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new AccountConfiguration());
            modelBuilder.ApplyConfiguration(new TransactionRecordConfiguration());
            base.OnModelCreating(modelBuilder);
        }
    }
}
