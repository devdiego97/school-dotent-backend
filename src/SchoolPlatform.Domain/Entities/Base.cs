using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Domain.Entities
{
    public abstract class Base
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public DateTimeOffset CreatedAt { get; private set; } = new DateTimeOffset().UtcDateTime;
        public DateTimeOffset UpdatedAt { get; private set; } = new DateTimeOffset().UtcDateTime;

    }
}
