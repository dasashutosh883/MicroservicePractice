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
    public class CommandControllerTests
    {
        private readonly Mock<ICommandRepo> _mockRepo;
        private readonly IMapper _mapper;
        private readonly CommandController _controller;

        public CommandControllerTests()
        {
            _mockRepo = new Mock<ICommandRepo>();

            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile(new CommandProfile());
            });
            _mapper = config.CreateMapper();

            _controller = new CommandController(_mockRepo.Object, _mapper);
        }

        [Fact]
        public void GetCommandsForPlatform_ReturnsNotFound_WhenPlatformDoesNotExist()
        {
            // Arrange
            int nonExistentPlatformId = 999;
            _mockRepo.Setup(repo => repo.PlatformExist(nonExistentPlatformId)).Returns(false);

            // Act
            var result = _controller.GetCommandsForPlatform(nonExistentPlatformId);

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public void GetCommandsForPlatform_ReturnsOk_WhenPlatformExists()
        {
            // Arrange
            int platformId = 1;
            var commands = new List<Command>
            {
                new Command { Id = 1, HowTo = "Build Docker Image", CommandLine = "docker build .", PlatformId = platformId },
                new Command { Id = 2, HowTo = "Run Docker Container", CommandLine = "docker run", PlatformId = platformId }
            };

            _mockRepo.Setup(repo => repo.PlatformExist(platformId)).Returns(true);
            _mockRepo.Setup(repo => repo.GetCommandsForPlatform(platformId)).Returns(commands);

            // Act
            var result = _controller.GetCommandsForPlatform(platformId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedCommands = Assert.IsAssignableFrom<IEnumerable<CommandReadDto>>(okResult.Value);
            Assert.Equal(2, returnedCommands.Count());

            var firstCommand = returnedCommands.First();
            Assert.Equal(1, firstCommand.Id);
            Assert.Equal("Build Docker Image", firstCommand.HowTo);
            Assert.Equal("docker build .", firstCommand.CommandLine);
            Assert.Equal(platformId, firstCommand.PlatformId);
        }
    }
}
