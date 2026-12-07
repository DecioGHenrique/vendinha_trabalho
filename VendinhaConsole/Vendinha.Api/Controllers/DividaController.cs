using Microsoft.AspNetCore.Mvc;
using Vendinha.Models;
using Vendinha.Services;

namespace Vendinha.Api.Controllers
{
    [Route("api/cliente/{clienteId}/dividas")]
    public class DividaController : ControllerBase
    {
        private DividaService service;
        public DividaController(DividaService service)
        {
            this.service = service;
        }

        [HttpGet]
        public IActionResult Listar(int clienteId)
        {
            var dividas = service.Consultar(clienteId);
            return Ok(dividas);
        }

        [HttpPost]
        public IActionResult Cadastrar(int clienteId, [FromBody] Divida divida)
        {
            var sucesso = service.Criar(clienteId, divida, out var erros);
            if (sucesso)
            {
                return Ok(divida);
            }
            return UnprocessableEntity(erros);
        }

        [HttpPut("{id}/pagar")]
        public IActionResult Pagar(int clienteId, int id)
        {
            var sucesso = service.Pagar(clienteId, id, out var erros);
            if (sucesso)
            {
                return NoContent();
            }
            return UnprocessableEntity(erros);
        }
    }
}
