namespace TaxaWebApi.Services.Interfaces;

public interface IRabbitMQService
{
    Task SendMessageAsync(string message);
}