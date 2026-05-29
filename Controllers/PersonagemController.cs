using Microsoft.AspNetCore.Mvc;
using RPGame.Models;
using RPGame.Services;

namespace RPGame.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonagemController : ControllerBase
    {
        private readonly PersonagemService _service;

        public PersonagemController(PersonagemService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _service.ObterTodosAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Personagem personagem)
        {
            var resultado = await _service.AdicionarAsync(personagem);

            if (resultado != "Sucesso")
                return BadRequest(new { mensagem = resultado });

            return Ok(new { mensagem = $"{personagem.Nome} entrou para a equipe!" });
        }
    }
}