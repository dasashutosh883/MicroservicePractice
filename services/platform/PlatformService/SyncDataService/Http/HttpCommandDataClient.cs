using System.Text;
using System.Text.Json;
using platformservice.Dtos;
using platformservice.SyncDataService.Http;

namespace platformservice.SyncDataService.Http
{
    public class HttpCommandDataClient : ICommandDataClient
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public HttpCommandDataClient(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _httpClient.BaseAddress = new Uri(_configuration["CommandServiceURL"]!);
        }
        

        public Task SendPlatformToCommand(PlatformReadDto platform)
        {
            var httpContent = new StringContent(
                JsonSerializer.Serialize(platform),
                Encoding.UTF8,
                "application/json"
            );
           var response= _httpClient.PostAsync(_configuration["CommandServiceEndpoint"]!, httpContent);
           if(response.IsCompletedSuccessfully)
           {
                Console.WriteLine("--> Sync POST to CommandService was OK!");
           }
           else
           {
                Console.WriteLine("--> Sync POST to CommandService was NOT OK!");
           }
            return Task.CompletedTask;
        }
    }
}