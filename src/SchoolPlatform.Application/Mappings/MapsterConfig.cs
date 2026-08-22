using Mapster;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Application.Mappings
{
    public class MapsterConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.Default.PreserveReference(true);
            config.Default.IgnoreNullValues(true);

            new UserMappingConfig().Register(config);
            new SchoolMapping().Register(config);
        }
    }
}
