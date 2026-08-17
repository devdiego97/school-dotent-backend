using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.Infrastructure.ExternalServices.BrasilApi
{
    public class CepResponse
    {
        public string Cep { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Neighborhood { get; set; } = string.Empty;
        public string Street { get; set; } = string.Empty;
        public string Service { get; set; } = string.Empty;
    }
}
