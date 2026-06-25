using System;
using System.Collections.Generic;
using System.Text;
using BACaritas.Backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BACaritas.Backend.Infrastructure.EntityConfiguration;

   public class HomeEntityConfiguration : IEntityTypeConfiguration<HomeDto>
    {
        public void Configure(EntityTypeBuilder<HomeDto> builder)
        {
            builder.ToTable("home");

            builder.HasKey(a => a.IdHome);

            builder.Property(a => a.IdHome)
                   .HasColumnName("id_home")
                   .IsRequired()
                   .ValueGeneratedOnAdd();

            builder.Property(a => a.Descripcion)
                 .HasColumnName("descripcion")
                 .IsRequired();

        }
    }
