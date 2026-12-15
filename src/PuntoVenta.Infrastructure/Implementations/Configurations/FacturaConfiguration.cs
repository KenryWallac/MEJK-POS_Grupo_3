using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PuntoVenta.Domain.Models;

namespace PuntoVenta.Infrastructure.Implementations.Configurations
{
    public class FacturaConfiguration : IEntityTypeConfiguration<Factura>
    {
        public void Configure(EntityTypeBuilder<Factura> builder)
        {
            builder.HasKey(f => f.Id);

            builder.Property(f => f.Fecha)
                .IsRequired();

            builder.Property(f => f.Total)
                .HasPrecision(18, 2);

            builder.HasOne(f => f.Venta)
                .WithOne(v => v.Factura)
                .HasForeignKey<Factura>(f => f.VentaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(f => f.Estado)
                .HasMaxLength(20)
                .IsRequired()
                .HasDefaultValue("Emitida");
        }
    }
}
