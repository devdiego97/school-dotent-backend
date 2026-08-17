using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace SchoolPlatform.Infrastructure.ExternalServices.BrasilApi
{
    public class BrasilApiClient : IBrasilApiClient
    {

        private readonly HttpClient _httpClient;
           
       
        public BrasilApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }


        public async Task<CepResponse?> ObterCepAsync(string cep)
        {
            return await _httpClient.GetFromJsonAsync<CepResponse>($"cep/v2/{cep}");   
        }
    }
}
