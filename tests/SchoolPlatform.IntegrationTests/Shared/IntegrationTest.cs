using SchoolPlatform.IntegrationTests.Factories;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolPlatform.IntegrationTests.Shared
{
  

    public abstract class IntegrationTestAsync
        : IAsyncLifetime
    {
        protected readonly SchoolPlatformFactory Factory;
        protected readonly HttpClient Client;

        protected IntegrationTestAsync(SchoolPlatformFactory factory)
        {
            Factory = factory;
            Client = factory.CreateClient();
        }

        public async Task InitializeAsync()
        {
            await Factory.ResetDatabaseAsync();
            await Factory.SeedDatabaseAsync();

        }

        public Task DisposeAsync()
        {
            return Task.CompletedTask;
        }
    }
}
