using SchoolPlatform.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace SchoolPlatform.Domain.Entities
{
    public class Course : Base
    {
        public Guid IdSchool { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public string? CoverUrl { get; private set; } = string.Empty;
        public decimal? Price {  get; private set; }
 
         public TypeCourse Type { get; private set; } = TypeCourse.Free;
        public School School { get; private set; }
        public ICollection<ApplicationsCourse> Students { get; set; } = new List<ApplicationsCourse>();

        public ICollection<Module> Modules { get; set; } = new List<Module>();

        public void Update(string? name,string? description,string? coverUrl,TypeCourse? type,decimal? price)
        {
            if (name is not null)
                this.Name = name;
            if (description is not null)
                this.Description = description;
            if (coverUrl is not null)
                this.CoverUrl = coverUrl;
            if (price is not null)
                this.Price = price;
            if (type is not null)
                this.Type = type.Value;

        }
        protected Course()
        {

        }

        public Course(Guid idSchool,string name, string description, string? coverUrl, decimal? price,TypeCourse typeCourse)
        {
            this.IdSchool = idSchool;
            this.Name = name;
            this.Description = description;
            this.CoverUrl = coverUrl;
            this.Price = price;
            this.Type = typeCourse;
        }


    }
}
