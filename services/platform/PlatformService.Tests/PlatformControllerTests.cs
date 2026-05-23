using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Moq;
using platformservice.Controllers;
using platformservice.Dtos;
using platformservice.Models;
using platformservice.Repository.Interface;
using platformservice.SyncDataService.Http;
using System.Collections.Generic;
using Xunit;

namespace PlatformService.Tests
{
    public class PlatformControllerTests
    {
        private readonly Mock<IPlatformRepo> _mockRepo;
        private readonly Mock<IMapper> _mockMapper;
        private readonly Mock<ICommandDataClient> _mockCommandDataClient;
        private readonly PlatformController _controller;

        public PlatformControllerTests()
        {
            _mockRepo = new Mock<IPlatformRepo>();
            _mockMapper = new Mock<IMapper>();
            _mockCommandDataClient = new Mock<ICommandDataClient>();
            _controller = new PlatformController(_mockRepo.Object, _mockMapper.Object,_mockCommandDataClient.Object);
        }

        [Fact]
        public void GetPlatforms_ReturnsOkResult_WithListOfPlatforms()
        {
            // Arrange
            var platforms = new List<Platform> { new Platform { Id = 1, Name = "Test" } };
            _mockRepo.Setup(repo => repo.GetAllPlatforms()).Returns(platforms);
            _mockMapper.Setup(mapper => mapper.Map<IEnumerable<PlatformReadDto>>(platforms))
                       .Returns(new List<PlatformReadDto> { new PlatformReadDto { Id = 1, Name = "Test" } });

            // Act
            var result = _controller.GetPlatforms();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnValue = Assert.IsType<List<PlatformReadDto>>(okResult.Value);
            Assert.Single(returnValue);
        }

        [Fact]
        public void CreatePlatform_ReturnsCreatedAtRouteResult()
        {
            // Arrange
            var createDto = new PlatformCreateDto { Name = "Test", Publisher = "TestPublisher", Cost = "Free" };
            var platform = new Platform { Id = 1, Name = "Test", Publisher = "TestPublisher", Cost = "Free" };
            var readDto = new PlatformReadDto { Id = 1, Name = "Test" };

            _mockMapper.Setup(mapper => mapper.Map<Platform>(createDto)).Returns(platform);
            _mockMapper.Setup(mapper => mapper.Map<PlatformReadDto>(platform)).Returns(readDto);

            // Act
            var result = _controller.CreatePlatform(createDto);

            // Assert
            var createdAtRouteResult = Assert.IsType<CreatedAtRouteResult>(result.Result);
            Assert.Equal("GetPlatformById", createdAtRouteResult.RouteName);

            // Add a null check for RouteValues
            Assert.NotNull(createdAtRouteResult.RouteValues);
            Assert.Equal(1, createdAtRouteResult.RouteValues["id"]);
        }

        // Additional tests for GetPlatformById, UpdatePlatform, and DeletePlatform can be added here.
    }
}