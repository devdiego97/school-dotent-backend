using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SchoolPlatform.Application.DTOS.UserDTOs;
using SchoolPlatform.Domain.Enums;
using SchoolPlatform.Infrastructure.Persistence.Context;
using SchoolPlatform.IntegrationTests.Factories;
using SchoolPlatform.IntegrationTests.Shared;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Text;



namespace SchoolPlatform.IntegrationTests.Controllers.UserControllerTests
{
    public class PostUserTests : IntegrationTestAsync, IClassFixture<SchoolPlatformFactory>
    {
        
        public PostUserTests(SchoolPlatformFactory factory)
        : base(factory)
        {
        }
        

        [Fact]
        public async Task Should_Return201Created_When_RequestIsValid()
        {
            var random = new Random();

            //Arrange
            var request = new UserRequestCreateDto(
                 Name: "Diego",
                 Email: $"diego-{random.Next(1,90)}@gmail.com",
                  Password: "123456",
                  Phone: "123456789",
                  Role: Role.Admin
                );

            //Act
            var response = await Client.PostAsJsonAsync("api/users", request);

            // Assert Http - Response Body
            var createdUser = await response.Content.ReadFromJsonAsync<UserRequestCreateDto>();

            createdUser.Should().NotBeNull();
            createdUser!.Name.Should().Be(request.Name);
            createdUser.Email.Should().Be(request.Email);
            createdUser.Phone.Should().Be(request.Phone);
            createdUser.Role.Should().Be(request.Role);

            // Assert Database
            using var scope = Factory.Services.CreateScope();

            var dbContext = scope.ServiceProvider
                .GetRequiredService<AppDbContext>();

            var user = await dbContext.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Email == request.Email)
                ;

            user.Should().NotBeNull();
            user!.Name.Should().Be(request.Name);
            user.Email.Should().Be(request.Email);
            user.Phone.Should().Be(request.Phone);
            user.Role.Should().Be(request.Role);
        }


        [Fact]
        public async Task Should_Return400BadRequest_When_NameIsEmpty()
        {
            var randon = new Random();
            //Arranje
            var request = new UserRequestCreateDto(
              Name: "",
              Email: $"diego-{randon.Next(1,90)}@gmail.com",
              Password: "123456",
              Phone: "11999999999",
              Role: Role.Admin);


            //Act
            var response = await Client.PostAsJsonAsync("api/users", request);

            //Assertion
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
            var errors = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
            errors.Should().NotBeNull();
            errors!.Errors.Should().ContainKey("name");



        }
    }


}
