using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Domain.Entities
{
    public  class Module : Base
    {
        public Guid IdCourse { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public bool Blocked { get; private set; } = true;

        public Course Course { get; private set; }

        public ICollection<ClassRoom> Classes { get; private set; } = new List<ClassRoom>();

        public void Update(string? name, bool? blocked)
        {
            if (name is not null)
                this.Name = name;
            if (blocked is not null)
                this.Blocked = blocked.Value;
                 

        }

        protected Module()
        {

        }

        public Module( Guid idCourse,string name,bool blocked)
        {
            this.IdCourse = idCourse;
            this.Name = name;
            this.Blocked = blocked;
        }
    }
}
