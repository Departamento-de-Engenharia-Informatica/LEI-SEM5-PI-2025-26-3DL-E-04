using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DDDSample.Domain.Qualifications;

namespace DDDSample.Infrastructure.Qualifications
{
    public class QualificationEntityTypeConfiguration : IEntityTypeConfiguration<Qualification>
    {
        public void Configure(EntityTypeBuilder<Qualification> builder)
        {
            builder.ToTable("Qualifications", SchemaNames.Port);
            
            builder.HasKey(q => q.Id);
            builder.Property(q => q.Id)
                .HasConversion(id => id.Value, value => new QualificationId(value))
                .HasColumnName("Id");
            
            builder.Property(q => q.Code).IsRequired().HasMaxLength(50);
            builder.Property(q => q.Name).IsRequired().HasMaxLength(200);
        }
    }
}