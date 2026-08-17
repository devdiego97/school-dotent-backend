using SchoolPlatform.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Domain.Entities
{
    public  class ClassRoom : Base
    {
        public Guid IdModule { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string? Description { get; private set; }
        public TypeClassRoom TypeClassRoom { get; private set; } = TypeClassRoom.Video;
        public string? UrlClassRoom { get; private set; } = string.Empty;
        public string? UrlFileRoom { get; private set; } = string.Empty;
        public Module Module { get; private set; } = null!;


        public void Update(string? name, string? description, TypeClassRoom? typeClassRoom, string? urlClassRoom, string? urlFileRoom)
        {
            if (name is not null)
                this.Name = name;
            if (description is not null)
                this.Description = description;
            if (typeClassRoom is not null)
                this.TypeClassRoom = typeClassRoom.Value;
            if (urlClassRoom is not null)
                this.UrlClassRoom = urlClassRoom;
            if (urlFileRoom is not null)
                this.UrlFileRoom = urlFileRoom;
        }

        protected ClassRoom()
        {
        }

        public ClassRoom(Guid idModule, string name, string? description, TypeClassRoom typeClassRoom, string? urlClassRoom, string? urlFileRoom)
        {
            this.IdModule = idModule;
            this.Name = name;
            this.Description = description;
            this.TypeClassRoom = typeClassRoom;
            this.UrlClassRoom = urlClassRoom;
            this.UrlFileRoom = urlFileRoom;
        }

    }
}
