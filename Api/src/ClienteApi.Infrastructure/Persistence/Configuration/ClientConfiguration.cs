using ClienteApi.Domain.Entities;
using ClienteApi.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClienteApi.Infrastructure.Persistence.Configuration;

public class ClientConfiguration : IEntityTypeConfiguration<Client>
{
    public void Configure(EntityTypeBuilder<Client> builder)
    {
        builder.ToTable("Clientes");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.NomeFantasia)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.CNPJ)
            .HasConversion(
                v => v.Numero,
                v => new Cnpj(v))
            .IsRequired()
            .HasMaxLength(14)
            .IsFixedLength();

        builder.Property(x => x.IsActive)
            .IsRequired();

        builder.HasIndex(x => x.CNPJ)
            .IsUnique();

        builder.HasQueryFilter(x => x.IsActive);
    }
}
