using Microsoft.AspNetCore.Mvc;
using Vendinha.Models;
using Vendinha.Services;

namespace Vendinha.Api.Controllers
{
    [Route("api/[controller]")]
    public class ClienteController : ControllerBase
    {
        private ClienteService service;
        public ClienteController(ClienteService service)
        {
            this.service = service;
        }

        [HttpGet]
        public IActionResult Listar(string? busca, int pagina = 1)
        {
            var clientes = service.Consultar(busca, pagina);
            return Ok(clientes);
        }

        [HttpGet("{id}")]
        public IActionResult Obter(int id)
        {
            var cliente = service.Obter(id);
            if (cliente == null)
            {
                return NotFound();
            }
            return Ok(cliente);
        }

        [HttpPost]
        public IActionResult Cadastrar([FromBody] Cliente cliente)
        {
            var sucesso = service.Criar(cliente, out var erros);
            if (sucesso)
            {
                return Ok(cliente);
            }
            return UnprocessableEntity(erros);
        }

        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, [FromBody] Cliente cliente)
        {
            if (service.Obter(id) == null)
            {
                return NotFound();
            }
            var sucesso = service.Atualizar(id, cliente, out var erros);
            cliente.Id = id;
            if (sucesso)
            {
                return Ok(cliente);
            }
            return UnprocessableEntity(erros);
        }

        [HttpDelete("{id}")]
        public IActionResult Excluir(int id)
        {
            if (!service.Excluir(id))
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
