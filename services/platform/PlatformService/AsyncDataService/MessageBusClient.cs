using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;
using PlatformService.Dtos;
using RabbitMQ.Client.Events;

namespace PlatformService.AsyncDataService
{
    public class MessageBusClient : IMessageBusClient
    {
        private readonly IConfiguration _configuration;
        private IConnection? _connection;
        private IChannel? _channel;
        public MessageBusClient(IConfiguration configuration)
        {
            _configuration = configuration;
            var eventBusHost = _configuration["EventBusHost.Host"] ?? throw new InvalidOperationException("EventBusHost.Host is not configured");
            var rabbitMQPort = _configuration.GetValue<int>("EventBusHost.Port");
            var factory = new ConnectionFactory() { HostName = eventBusHost, Port = rabbitMQPort };
            try
            {
                _connection = factory.CreateConnectionAsync().GetAwaiter().GetResult();
                _channel = _connection.CreateChannelAsync().GetAwaiter().GetResult();
                _channel.ExchangeDeclareAsync(exchange: "trigger", type: ExchangeType.Fanout).GetAwaiter().GetResult();
                _connection.ConnectionShutdownAsync += RabbitMQ_ConnectionShutdown;
                Console.WriteLine("--> Connected to Message Bus");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"--> Could not connect to the Message Bus: {ex.Message}");
            }
        }

        private async Task RabbitMQ_ConnectionShutdown(object sender, ShutdownEventArgs @event)
        {
            Console.WriteLine("--> RabbitMQ Connection Shutdown");
            await Task.CompletedTask;
        }


        public void PublishNewPlatform(PlatformPublishedDto platformPublishedDto)
        {
            var message = JsonSerializer.Serialize(platformPublishedDto);
            if (_connection != null && _connection.IsOpen)
            {
                Console.WriteLine("--> RabbitMQ Connection Open, sending message...");
                _ = SendMessage(message);
            }
            else
            {
                Console.WriteLine("--> RabbitMQ Connection is closed, not sending");
            }
        }
        private async Task SendMessage(string message)
        {
            if (_channel != null)
            {
                var body = Encoding.UTF8.GetBytes(message);
                await _channel.BasicPublishAsync(exchange: "trigger", routingKey: "", mandatory: false, basicProperties: new BasicProperties(), body: new ReadOnlyMemory<byte>(body));
                Console.WriteLine($"--> We have sent {message}");
            }
        }

        public async Task Dispose()
        {
            Console.WriteLine("MessageBus Disposed");
            if (_channel != null && _channel.IsOpen)
            {
                await _channel.CloseAsync();
            }
            if (_connection != null && _connection.IsOpen)
            {
                await _connection.CloseAsync();
            }
        }
    }
}