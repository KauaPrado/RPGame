using Microsoft.AspNetCore.Mvc;
using RPGame.Models;
using RPGame.Services;

namespace RPGame.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ItemController : ControllerBase
    {
        private readonly ItemService _service;

        public ItemController(ItemService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _service.ObterTodosAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Item item)
        {
            var resultado = await _service.AdicionarAsync(item);

            if (resultado != "Sucesso")
                return BadRequest(new { mensagem = resultado });

            return Ok(new { mensagem = "Item adicionado ao arsenal com sucesso!" });
        }
    }
}