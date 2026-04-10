using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Domain.Models;

namespace Persistance.Data.Configurations
{
    internal class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable("Customers");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Id)
                   .IsRequired()
                    .ValueGeneratedNever()
                   .HasColumnType("bigint");

            builder.Property(c => c.Name)
                   .IsRequired()
                   .HasMaxLength(50);



            builder.Property(c => c.Age)
                   .IsRequired();

            builder.Property(c => c.Address)
                   .HasMaxLength(150)
                   .HasDefaultValue("Cairo");
        }
    }
}
