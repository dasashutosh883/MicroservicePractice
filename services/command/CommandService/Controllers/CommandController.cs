using AutoMapper;
using commandservice.Repository.Interface;
using CommandService.Dtos;
using CommandService.Models;
using Microsoft.AspNetCore.Mvc;

namespace CommandService.Controllers
{
    [Route("api/c/platforms/{platformid}/[controller]")]
    [ApiController]
    public class CommandController : ControllerBase
    {
        private readonly ICommandRepo _repo;
        private readonly IMapper _mapper;
        public CommandController(ICommandRepo repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        [HttpGet]
        public ActionResult<IEnumerable<CommandReadDto>> GetCommandsForPlatform(int platformid)
        {
            if (!_repo.PlatformExist(platformid))
            {
                return NotFound();
            }
            var commands = _repo.GetCommandsForPlatform(platformid);
            return Ok(_mapper.Map<IEnumerable<CommandReadDto>>(commands));
        }
        [HttpGet("{commandId}", Name = "GetCommandForPlatform")]
        public ActionResult<CommandReadDto> GetCommandForPlatform(
           int platformId, int commandId)
        {
            if (!_repo.PlatformExist(platformId))
            {
                return NotFound();
            }

            var command = _repo.GetCommand(platformId, commandId);
            if (command == null)
            {
                return NotFound();
            }

            return Ok(_mapper.Map<CommandReadDto>(command));
        }
        [HttpPost]
        public ActionResult<CommandReadDto> CreateCommandForPlatform(int platformId, CommandCreateDto dto)
        {
            if (!_repo.PlatformExist(platformId))
            {
                return NotFound();
            }
            var command = _mapper.Map<Command>(dto);
            _repo.CreateCommand(platformId, command);
            _repo.SaveChanges();

            var commandreaddto = _mapper.Map<CommandReadDto>(command);
            return CreatedAtAction(nameof(GetCommandForPlatform), new { platformId = platformId, commandId = command.Id }, commandreaddto);
        }
    }
}