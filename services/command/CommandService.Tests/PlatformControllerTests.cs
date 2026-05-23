using AutoMapper;
using CommandService.Controllers;
using CommandService.Dtos;
using CommandService.Models;
using commandservice.Repository.Interface;
using Microsoft.AspNetCore.Mvc;
using Moq;
using CommandService.profiles;

namespace CommandService.Tests
{
    public class PlatformControllerTests
    {
        private readonly Mock<ICommandRepo> _mockRepo;
        private readonly IMapper _mapper;
        private readonly PlatformController _controller;

        public PlatformControllerTests()
        {
            _mockRepo = new Mock<ICommandRepo>();

            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile(new CommandProfile());
            });
            _mapper = config.CreateMapper();

            _controller = new PlatformController(_mockRepo.Object, _mapper);
        }

        [Fact]
        public void GetPlatforms_ReturnsOk_WhenPlatformsExist()
        {
            // Arrange
            var platforms = new List<Platform>
            {
                new Platform { Id = 1, ExternalId = 1, Name = "Dotnet" },
                new Platform { Id = 2, ExternalId = 2, Name = "K8s" }
            };
            _mockRepo.Setup(repo => repo.GetAllPlatform()).Returns(platforms);

            // Act
            var result = _controller.GetPlatforms();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedPlatforms = Assert.IsAssignableFrom<IEnumerable<PlatformReadDto>>(okResult.Value);
            Assert.Equal(2, returnedPlatforms.Count());
        }

        [Fact]
        public void TestInboundConnection_ReturnsOk()
        {
            // Act
            var result = _controller.TestInboundConnection();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal("Inbound test of from Platforms Controller", okResult.Value);
        }
    }
}
