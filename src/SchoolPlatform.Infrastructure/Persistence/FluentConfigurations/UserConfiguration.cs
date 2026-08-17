using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolPlatform.Domain.Entities;
using SchoolPlatform.Domain.Enums;
using SchoolPlatform.Infrastructure.Persistence.Context;
using SchoolPlatform.Infrastructure.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Infrastructure.Persistence.FluentConfigurations
{
    public class UserConfiguration : BuilderEntityConfiguration<User>
    {
        public override void Configure(EntityTypeBuilder<User> builder)
        {
            base.Configure(builder);
            builder.ToTable("users");

            builder.Property(x => x.Name)
                .HasColumnName("name")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(x => x.Phone)
                .HasColumnName("phone")
                .HasColumnType("varchar(11)")
                .HasMaxLength(11);


            builder.Property(x => x.Email)
                .HasColumnName("email")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(x => x.PhotoProfileURL)
                .HasColumnName("photo_profile_url")
                .HasColumnType("varchar(255)")
                .HasMaxLength(255);

            builder.Property(x => x.Password)
                .HasColumnName("pass_hash")
                .HasColumnType("varchar(255)")
                .HasMaxLength(255)
                .IsRequired();

            builder.Property(x => x.Role)
                .HasColumnName("role")
                .HasConversion<int>()
                .HasDefaultValue(Role.Student)
                .IsRequired();



            builder.HasIndex(x => x.Email).IsUnique();
            builder.HasIndex(x => x.Phone).IsUnique();

            builder.HasOne(x => x.School)
              .WithMany(x => x.Teachers)
              .HasForeignKey(x => x.IdSchool)
              .OnDelete(DeleteBehavior.Cascade);




        }

    }
}
