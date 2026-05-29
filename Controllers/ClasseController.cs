using Microsoft.AspNetCore.Mvc;
using RPGame.Models;
using RPGame.Services;

namespace RPGame.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // A rota ficará: api/classe
    public class ClasseController : ControllerBase
    {
        private readonly ClasseService _service;

        public ClasseController(ClasseService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var classes = await _service.ObterTodasAsync();
            return Ok(classes);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Classe classe)
        {
            var resultado = await _service.AdicionarAsync(classe);

            if (resultado != "Sucesso")
            {
                return BadRequest(new { mensagem = resultado });
            }

            return Ok(new { mensagem = "Classe criada com sucesso!" });
        }
    }
}