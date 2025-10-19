using DDDSample1.Domain.ShippingAgents;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DDDSample1.Infrastructure.ShippingAgents
{
    public class ShippingAgentOEntityTypeConfiguration : IEntityTypeConfiguration<ShippingAgentOrganization>
    {
        public void Configure(EntityTypeBuilder<ShippingAgentOrganization> builder)
        {
            builder.ToTable("ShippingAgentOrganizations", SchemaNames.DDDSample1);
            builder.HasKey(b => b.Id);
            builder.Property(b => b.Id)
                .HasConversion(id => id.Value, value => new ShippingAgentOrganizationId(value));
            builder.OwnsOne(b => b.LegalName, name => name.Property(n => n.Value).HasColumnName("LegalName"));
            builder.OwnsMany(b => b.AlternativeNames, names =>
            {
                names.ToTable("AlternativeNames", SchemaNames.DDDSample1);
                names.Property(n => n.Value).HasColumnName("Name");
            });
            builder.OwnsOne(b => b.Address, addr => addr.Property(a => a.Value).HasColumnName("Address"));
            builder.OwnsOne(b => b.TaxNumber, tax => tax.Property(t => t.Value).HasColumnName("TaxNumber"));
            builder.HasMany(b => b.Representatives).WithOne();
        }
    }

    public class ShippingAgentRepresentativeEntityTypeConfiguration : IEntityTypeConfiguration<ShippingAgentRepresentative>
    {
        public void Configure(EntityTypeBuilder<ShippingAgentRepresentative> builder)
        {
            builder.ToTable("ShippingAgentRepresentatives", SchemaNames.DDDSample1);
            builder.HasKey(b => b.Id);
            builder.Property(b => b.Id)
                .HasConversion(id => id.Value, value => new ShippingAgentRepresentativeId(value));
            builder.OwnsOne(b => b.Name, name => name.Property(n => n.Value).HasColumnName("Name"));
            builder.OwnsOne(b => b.CitizenId, id => id.Property(i => i.Value).HasColumnName("CitizenId"));
            builder.OwnsOne(b => b.Nationality, nat => nat.Property(n => n.Value).HasColumnName("Nationality"));
            builder.OwnsOne(b => b.Email, email => email.Property(e => e.Value).HasColumnName("Email"));
            builder.OwnsOne(b => b.Phone, phone => phone.Property(p => p.Value).HasColumnName("Phone"));
        }
    }
}