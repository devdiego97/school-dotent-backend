using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolPlatform.Domain.Entities;
using SchoolPlatform.Infrastructure.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Infrastructure.Persistence.FluentConfigurations
{
    public  class ClassRoomConfiguration : BuilderEntityConfiguration<ClassRoom>
    {
        public override void Configure(EntityTypeBuilder<ClassRoom> builder)
        {

            base.Configure(builder);
            builder.ToTable("classrooms");

            builder.Property(x => x.IdModule)
                .HasColumnName("id_module")
                .IsRequired();

            builder.Property(x => x.Name)
                .HasColumnName("name")
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Description)
                .HasColumnName("description")
                .HasMaxLength(1000);

            builder.Property(x => x.TypeClassRoom)
                 .HasColumnName("type_classroom")
                .IsRequired()
                .HasConversion<int>();

            builder.Property(x => x.UrlClassRoom)
                .HasColumnName("urL_classroom_video")
               .HasMaxLength(500);

            builder.Property(x => x.UrlFileRoom)
                 .HasColumnName("urL_classroom_file")
                .HasMaxLength(500);

            builder.HasIndex(x => x.IdModule);
        }
    }
}
