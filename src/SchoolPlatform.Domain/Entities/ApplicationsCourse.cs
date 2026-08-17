using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Domain.Entities
{
    public class ApplicationsCourse : Base
    {
        public Guid IdCourse { get; private set; }
        public Guid IdStudent { get; private set; }

        public ICollection<ApplicationsCourse> Applications = new List<ApplicationsCourse>();
        public User Student { get; private set; }
        public Course Course { get; private set; }

        protected ApplicationsCourse() { }
        public ApplicationsCourse(Guid idCourse, Guid idStudent)
        {
            this.IdCourse = idCourse;
            this.IdStudent = idStudent;
        }
    }
}
