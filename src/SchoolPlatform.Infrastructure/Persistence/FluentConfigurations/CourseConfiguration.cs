using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolPlatform.Domain.Entities;
using SchoolPlatform.Infrastructure.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Infrastructure.Persistence.FluentConfigurations
{
    public class CourseConfiguration : BuilderEntityConfiguration<Course>
    {

        public override void Configure(EntityTypeBuilder<Course> builder)
        {
            base.Configure(builder);
            builder.ToTable("courses");
            builder.Property(x => x.IdSchool).HasColumnName("id_school").IsRequired();
            builder.Property(x => x.Name).HasColumnName("name").HasColumnType("varchar(50)").IsRequired().HasMaxLength(50);
            builder.Property(x => x.Description).HasColumnName("description").HasColumnType("varchar(700)").IsRequired().HasMaxLength(700);
            builder.Property(x => x.CoverUrl).HasColumnName("cover_url").HasColumnType("varchar(900)").IsRequired().HasMaxLength(900);
            builder.Property(x => x.Price)
            .HasColumnName("price")
            .HasColumnType("decimal(18,2)");
   
            builder.Property(x => x.Type).HasColumnName("type_course").IsRequired().HasConversion<int>();


            builder.HasOne(x => x.School)
           .WithMany(x => x.Courses)
           .HasForeignKey(x => x.IdSchool)
           .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.Modules)
            .WithOne(x => x.Course)
            .HasForeignKey(x => x.IdCourse)
            .OnDelete(DeleteBehavior.Cascade);


        }
    }
}
