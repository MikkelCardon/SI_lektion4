using System.Text;
using TaxaWebApi.Services.Interfaces;
using RabbitMQ.Client;

namespace TaxaWebApi.Services;

public class RabbitMQService : IRabbitMQService
{
    public async Task SendMessageAsync(string message)
    {
        var factory = new ConnectionFactory { HostName = "localhost" };
        using var connection = await factory.CreateConnectionAsync();
        using var channel = await connection.CreateChannelAsync();

        await channel.ExchangeDeclareAsync(exchange: "taxaService", type: ExchangeType.Fanout);
        
        var body = Encoding.UTF8.GetBytes(message);
        await channel.BasicPublishAsync(exchange: "taxaService", routingKey: string.Empty, body: body);
        Console.WriteLine($"[X] sent: {message}");
    }
}