using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolPlatform.Domain.Entities;
using SchoolPlatform.Infrastructure.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Infrastructure.Persistence.FluentConfigurations
{
    public class ApplicationCourseConfiguration : BuilderEntityConfiguration<ApplicationsCourse>
    {
        public override void Configure(EntityTypeBuilder<ApplicationsCourse> builder)
        {
            base.Configure(builder);
            builder.Property(x => x.IdCourse).IsRequired();
            builder.Property(x => x.IdStudent).IsRequired();


            builder.Property(x => x.IdCourse)
               .HasColumnName("id_course")
               .IsRequired();

            builder.Property(x => x.IdStudent)
                   .HasColumnName("id_student")
                   .IsRequired();

            // FK -> Course
            builder.HasOne(x => x.Course)
                   .WithMany(x => x.Students)
                   .HasForeignKey(x => x.IdCourse)
                   .OnDelete(DeleteBehavior.Cascade);

            // FK -> Student
            builder.HasOne(x => x.Student)
                 .WithMany(x => x.ApplicationsCourses)
                 .HasForeignKey(x => x.IdStudent)
                 .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
