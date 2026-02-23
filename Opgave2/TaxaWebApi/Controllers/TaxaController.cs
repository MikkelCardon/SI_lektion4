using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaxaWebApi.Services;
using TaxaWebApi.Services.Interfaces;

namespace TaxaWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaxaController : ControllerBase
    {
        private readonly IRabbitMQService _rabbitMqService;

        public TaxaController(IRabbitMQService rabbitMqService)
        {
            _rabbitMqService = rabbitMqService;
        }
        
        [HttpGet]
        public async Task<string> Get([FromHeader(Name = "address")] string address)
        {
            string info = $"Address: {address}";
            
            await _rabbitMqService.SendMessageAsync(info);

            return info;
        }
    }
}
