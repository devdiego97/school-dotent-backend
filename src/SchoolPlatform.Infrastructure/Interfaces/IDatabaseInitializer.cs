using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Infrastructure.Interfaces
{
    public interface IDatabaseInitializer
    {
        Task InitializeAsync();
    }
}
