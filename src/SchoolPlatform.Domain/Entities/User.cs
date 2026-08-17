using SchoolPlatform.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace SchoolPlatform.Domain.Entities
{
    public class User : Base
    {

        public Guid? IdSchool { get; private set; }
        public Guid? IdCourse { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string? Phone { get; private set; } = string.Empty;
        public string Password { get; private set; } = string.Empty;
        public string? PhotoProfileURL { get; private set; } = string.Empty;

        public Role Role { get; private set; } = Role.Student;

        public School? School { get; set; }

        public ICollection<ApplicationsCourse>? ApplicationsCourses { get; set; } = new List<ApplicationsCourse>();

        public void Update(string? name,string? email,string? password,string? phone,string? photoUrl)
        {
            if(name is not null)
              this.Name = name;
            if (email is not null)
                this.Email = email;
            if (password is not null)
                this.Password = password;
            if (phone is not null)
                this.Phone = phone;
            if (photoUrl is not null)
                this.PhotoProfileURL = photoUrl;
        }
        protected User()
        {

        }

        public User(string name, string email, string pass, string? photoProfileUrl, string? phone, Guid? idSchool, Guid? idCourse, Role role)
        {
            this.Name = name;
            this.Email = email;
            this.Phone = phone;
            this.Password = pass;
            this.PhotoProfileURL = photoProfileUrl;
            this.IdCourse = idCourse;
            this.IdSchool = idSchool;
            this.Role = role;

        }

    }
}
