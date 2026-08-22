using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Domain.Entities
{
    public class School : Base
    {
        public Guid IdAdmin { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string About { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string Phone { get; private set; } = string.Empty;
        public string ColorPrimary { get; private set; } = string.Empty;
        public string ColorSecondary { get; private set; } = string.Empty;
        public string? LogoUrl { get; private set; } = string.Empty;
        public User Admin { get; private set; }
        public ICollection<Course> Courses { get; private set; } = new List<Course>();
        public ICollection<User> Students { get; private set; } = new List<User>();
        public ICollection<User> Teachers { get; private set; } = new List<User>();

        public void Update(string? name, string? about, string? email, string? phone, string? colorPrimary, string? colorSecondary,
          string? logo
           )
        {
            if (name is not null)
                this.Name = name;
            if (about is not null)
                this.About = about;
            if (email is not null)
                this.Email = email;
            if (phone is not null)
                this.Phone = phone;
            if (colorPrimary is not null)
                this.ColorPrimary = colorPrimary;
            if (colorSecondary is not null)
                this.ColorSecondary = colorSecondary;
            if (logo is not null)
                this.LogoUrl = logo;

        }
        protected School()
        {

        }

        public School(Guid idAdmin, string name, string about,string email,string phone, string colorPrimary, string colorSecondary,
          string? logo
           )
        {
            this.IdAdmin = IdAdmin;
            this.Name = name;
            this.About = about;
            this.Email = email;
            this.Phone = phone;
            this.ColorPrimary = colorPrimary;
            this.ColorSecondary = colorSecondary;
            this.LogoUrl = logo;

        }

    }

    }
