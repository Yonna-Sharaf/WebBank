using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistance.Data.Configurations
{
    internal class AccountConfiguration : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
          
            builder.ToTable("Accounts");


            builder.HasKey(a => a.Id);


            builder.Property(a => a.Id)
            .UseIdentityColumn();


            builder.Property(a => a.AccountCode)
            .HasComputedColumnSql("'ACC-1935-' + CAST([Id] AS varchar(10))", stored: true)
            .ValueGeneratedOnAdd()
            .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);


            builder.Property(a => a.Password)
            .IsRequired()
            .HasMaxLength(100);


            builder.Property(a => a.Balance)
            .HasPrecision(18, 2);

            builder.Property(a => a.DateOfCreation)
            .HasDefaultValueSql("GETDATE()");


            builder.HasOne(a => a.Customer)
            .WithMany(c => c.Accounts)
            .HasForeignKey(a => a.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
