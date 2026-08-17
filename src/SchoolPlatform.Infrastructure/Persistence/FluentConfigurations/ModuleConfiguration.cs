using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolPlatform.Domain.Entities;
using SchoolPlatform.Infrastructure.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Infrastructure.Persistence.FluentConfigurations
{
    public  class ModuleConfiguration : BuilderEntityConfiguration<Module>
    {
        public override void Configure(EntityTypeBuilder<Module> builder)
        {
            base.Configure(builder);
            builder.ToTable("modules");
            builder.Property(x => x.IdCourse).HasColumnName("id_course").IsRequired();
            builder.Property(x => x.Name).HasColumnName("name").HasColumnType("varchar(50)").IsRequired().HasMaxLength(50);
            builder.Property(x => x.Blocked).HasColumnName("blocked").IsRequired();

            builder.HasMany(x => x.Classes)
           .WithOne(x => x.Module)
           .HasForeignKey(x => x.IdModule)
           .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
