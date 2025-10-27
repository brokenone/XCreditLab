using CreditDataHub.Shared.DTOs.Auth;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using CreditDataHub.API;

namespace CreditDataHub.Tests.Integration
{
    public class AuthIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public AuthIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Register_Then_Login_ShouldReturnToken()
        {
            // Register
            var register = new RegisterRequestDto { Username = "demo", Email = "demo@mail.com", Password = "12345" };
            var regRes = await _client.PostAsJsonAsync("/api/auth/register", register);
            regRes.EnsureSuccessStatusCode();

            // Login
            var login = new LoginRequestDto { EmailOrUsername = "demo@mail.com", Password = "12345" };
            var loginRes = await _client.PostAsJsonAsync("/api/auth/login", login);

            var tokenResponse = await loginRes.Content.ReadFromJsonAsync<AuthResponseDto>();

            Assert.NotNull(tokenResponse);
            Assert.False(string.IsNullOrEmpty(tokenResponse.Token));
        }
    }
}
