using CreditDataHub.Application.Interfaces;
using CreditDataHub.Application.Services;
using CreditDataHub.Domain.Entities;
using CreditDataHub.Shared.DTOs.Auth;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace CreditDataHub.Tests.Unit
{
    public class AuthServiceTests
    {
        private readonly Mock<IUserRepository> _userRepoMock;
        private readonly Mock<ITokenService> _tokenServiceMock;
        private readonly Mock<ILogger<AuthService>> _loggerMock;
        private readonly AuthService _authService;

        public AuthServiceTests()
        {
            _userRepoMock = new Mock<IUserRepository>();
            _tokenServiceMock = new Mock<ITokenService>();
            _loggerMock = new Mock<ILogger<AuthService>>();
            _authService = new AuthService(_userRepoMock.Object, _tokenServiceMock.Object , _loggerMock.Object);
        }

        [Fact]
        public async Task RegisterAsync_ShouldCreateUser_WhenDataIsValid()
        {
            // Arrange
            var dto = new RegisterRequestDto
            {
                Username = "test",
                Email = "test@mail.com",
                Password = "12345"
            };

            _userRepoMock.Setup(x => x.GetByEmailAsync(dto.Email)).ReturnsAsync((User?)null);
            _userRepoMock.Setup(x => x.GetByUsernameAsync(dto.Username)).ReturnsAsync((User?)null);

            // Act
            var result = await _authService.RegisterAsync(dto);

            // Assert
            Assert.True(result.Success);
        }
    }
}
