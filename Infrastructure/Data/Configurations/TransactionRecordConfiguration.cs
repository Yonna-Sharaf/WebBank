using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistance.Data.Configurations
{
    public class TransactionRecordConfiguration : IEntityTypeConfiguration<TransactionRecord>
    {
        public void Configure(EntityTypeBuilder<TransactionRecord> builder)
        {
            builder.HasKey(t => t.Id);
            builder.Property(t => t.Type).IsRequired();
            builder.Property(t => t.Timestamp).HasDefaultValueSql("GETUTCDATE()");
            builder.HasIndex(t => t.AccountCode);
        }
    }
}
