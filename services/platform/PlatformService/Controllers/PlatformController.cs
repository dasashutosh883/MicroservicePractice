using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using platformservice.Models;
using platformservice.Repository.Interface;
using platformservice.SyncDataService.Http;
using PlatformService.AsyncDataService;
using PlatformService.Dtos;

namespace platformservice.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class PlatformController : ControllerBase
    {
        private readonly IPlatformRepo _repository;
        private readonly IMapper _mapper;
        private readonly ICommandDataClient _commandDataClient;
        private readonly IMessageBusClient _messageBusClient;

        public PlatformController(IPlatformRepo repository, IMapper mapper, ICommandDataClient commandDataClient, IMessageBusClient messageBusClient)
        {
            _repository = repository;
            _mapper = mapper;
            _commandDataClient = commandDataClient;
            _messageBusClient = messageBusClient;
        }

        [HttpGet]
        public ActionResult<IEnumerable<PlatformReadDto>> GetPlatforms()
        {
            var platformItem = _repository.GetAllPlatforms();
            return Ok(_mapper.Map<IEnumerable<PlatformReadDto>>(platformItem));
        }

        [HttpPost]
        public async Task<ActionResult<PlatformReadDto>> CreatePlatform(PlatformCreateDto platformCreateDto)
        {
            var platformModel = _mapper.Map<Platform>(platformCreateDto);
            _repository.CreatePlatform(platformModel);
            _repository.SaveChanges();

            var platformReadDto = _mapper.Map<PlatformReadDto>(platformModel);
            // Send the platform data to the CommandService
            try
            {
                await _commandDataClient.SendPlatformToCommand(platformReadDto);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"--> Error sending platform data to CommandService: {ex.Message}");
            }
            //send async message to message bus
            try
            {
                var platformPublishedDto = _mapper.Map<PlatformPublishedDto>(platformReadDto);
                platformPublishedDto.Event = "Platform_Published";
                 _messageBusClient.PublishNewPlatform(platformPublishedDto);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"--> Error sending platform data to Message Bus: {ex.Message}");
            }
            // Return CreatedAtRoute for the GET by id route and pass the numeric Id
            return CreatedAtRoute("GetPlatformById", new { id = platformReadDto.Id }, platformReadDto);
        }
        [HttpGet("{id}", Name = "GetPlatformById")]
        public ActionResult<PlatformReadDto> GetPlatformById(int id)
        {
            var platformItem = _repository.GetPlatformById(id);
            if (platformItem != null)
            {
                return Ok(_mapper.Map<PlatformReadDto>(platformItem));
            }
            return NotFound();
        }
        [HttpPut("{id}")]
        public ActionResult UpdatePlatform(int id, PlatformCreateDto platformUpdateDto)
        {
            var plat = _repository.GetPlatformById(id);
            if (plat == null)
            {
                return NotFound();
            }
            _mapper.Map(platformUpdateDto, plat);
            _repository.UpdatePlatform(id,plat);
            _repository.SaveChanges();
            return NoContent();
        }
        [HttpDelete("{id}")]
        public ActionResult DeletePlatform(int id)
        {
            var plat = _repository.GetPlatformById(id);
            if (plat == null)
            {
                return NotFound();
            }
            _repository.DeletePlatform(id);
            _repository.SaveChanges();
            return NoContent();
        }

        // Add a health check endpoint
        [HttpGet("health")]
        public ActionResult<string> HealthCheck()
        {
            return Ok("Platform service is healthy.");
        }
    }
}