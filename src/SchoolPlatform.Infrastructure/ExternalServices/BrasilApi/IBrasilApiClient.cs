using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace SchoolPlatform.Infrastructure.ExternalServices.BrasilApi
{
    public interface IBrasilApiClient
    {
        Task<CepResponse?> ObterCepAsync(string cep);
    }
}
