using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolPlatform.Domain.Entities;
using SchoolPlatform.Infrastructure.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Infrastructure.Persistence.FluentConfigurations
{
    public class SchoolConfiguration : BuilderEntityConfiguration<School>
    {
        public override void Configure(EntityTypeBuilder<School> builder)
        {
            base.Configure(builder);
            builder.ToTable("schools");
            builder.Property(x => x.IdAdmin).HasColumnName("id_admin").IsRequired();
            builder.Property(x => x.Name).HasColumnName("name").HasColumnType("varchar(50)").IsRequired().HasMaxLength(50);
            builder.Property(x => x.About).HasColumnName("about").IsRequired().HasColumnType("varchar(700)").HasMaxLength(700);
            builder.Property(x => x.LogoUrl).HasColumnName("logo_url").IsRequired().HasColumnType("varchar(900)").HasMaxLength(900);
            builder.Property(x => x.ColorPrimary).HasColumnName("color_primary").IsRequired().HasColumnType("varchar(10)").HasMaxLength(10);
            builder.Property(x => x.ColorSecondary).HasColumnName("color_secondary").IsRequired().HasColumnType("varchar(10)").HasMaxLength(10);


        }
    }
}
