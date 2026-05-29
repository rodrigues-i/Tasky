using FluentAssertions;
using Moq;
using Tasky.Application.DTOs;
using Tasky.Application.Interfaces;
using Tasky.Application.Services;
using Tasky.Domain.Entities;
using Tasky.Domain.Interfaces;

namespace Tasky.Tests.Tasky.Application
{
    public class UserServiceTests
    {
        private readonly Mock<IUserRepository> _repositoryMock;
        private readonly Mock<IPasswordHasher> _passwordHasherMock;
        private readonly UserService _service;

        public UserServiceTests()
        {
            _repositoryMock = new Mock<IUserRepository>();
            _passwordHasherMock = new Mock<IPasswordHasher>();

            _service = new UserService(
                _repositoryMock.Object,
                _passwordHasherMock.Object);
        }

        [Fact]
        public void GetAllUsers_Should_Return_All_Users()
        {
            // Arrange
            var users = new List<User>()
            {
                new User(Guid.NewGuid(), "John Doe", "johndoe@example.com", new byte[0], new byte[0]),
                new User(Guid.NewGuid(), "Jane Smith", "janesmith@example.com", new byte[0], new byte[0])
            };

            var userDtos = users.Select(u => new UserDto
            (
                u.Name,
                u.Email
            ));

            _repositoryMock.Setup(r => r.GetAllUsers()).Returns(users);

            // Act
            var result = _service.GetAllUsers();

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(users.Count);
            result.Should().BeEquivalentTo(userDtos);

            _repositoryMock.Verify(r => r.GetAllUsers(), Times.Once());
        }
    }
}
