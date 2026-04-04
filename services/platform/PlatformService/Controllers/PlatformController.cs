using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using platformservice.Dtos;
using platformservice.Models;
using platformservice.Repository.Interface;

namespace platformservice.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class PlatformController : ControllerBase
    {
        private readonly IPlatformRepo _repository;
        private readonly IMapper _mapper;

        public PlatformController(IPlatformRepo repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        [HttpGet]
        public ActionResult<IEnumerable<PlatformReadDto>> GetPlatforms()
        {
            var platformItem = _repository.GetAllPlatforms();
            return Ok(_mapper.Map<IEnumerable<PlatformReadDto>>(platformItem));
        }

        [HttpPost]
        public ActionResult<PlatformReadDto> CreatePlatform(PlatformCreateDto platformCreateDto)
        {
            var platformModel = _mapper.Map<Platform>(platformCreateDto);
            _repository.CreatePlatform(platformModel);
            _repository.SaveChanges();

            var platformReadDto = _mapper.Map<PlatformReadDto>(platformModel);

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