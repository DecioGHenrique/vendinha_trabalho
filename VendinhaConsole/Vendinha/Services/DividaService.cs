using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Vendinha.Contexts;
using Vendinha.Models;

namespace Vendinha.Services
{
    public class DividaService
    {
        private VendinhaDbContext context;

        public DividaService(VendinhaDbContext context)
        {
            this.context = context;
        }

        public List<Divida> Consultar(int clienteId)
        {
            return context.Dividas
                .AsNoTracking()
                .Where(d => d.ClienteId == clienteId)
                .OrderByDescending(d => d.DataCriacao)
                .ToList();
        }

        public bool Criar(int clienteId, Divida divida, out List<ValidationResult> erros)
        {
            var vcontext = new ValidationContext(divida);
            erros = new List<ValidationResult>();
            Validator.TryValidateObject(divida, vcontext, erros, true);

            if (!context.Clientes.Any(c => c.Id == clienteId))
            {
                erros.Add(new ValidationResult("Cliente não encontrado.", ["ClienteId"]));
            }

            if (context.Dividas.Any(d => d.ClienteId == clienteId && !d.Paga))
            {
                erros.Add(new ValidationResult("O cliente já possui uma dívida em aberto.", ["Valor"]));
            }

            if (erros.Count > 0)
            {
                return false;
            }

            divida.Id = 0;
            divida.ClienteId = clienteId;
            divida.Paga = false;
            divida.DataCriacao = DateTime.Now;
            divida.DataPagamento = null;

            context.Add(divida);
            context.SaveChanges();
            return true;
        }

        public bool Pagar(int clienteId, int dividaId, out List<ValidationResult> erros)
        {
            erros = new List<ValidationResult>();
            var divida = context.Dividas.FirstOrDefault(d => d.Id == dividaId && d.ClienteId == clienteId);

            if (divida == null)
            {
                erros.Add(new ValidationResult("Dívida não encontrada para este cliente."));
                return false;
            }

            if (divida.Paga)
            {
                erros.Add(new ValidationResult("Esta dívida já está paga."));
                return false;
            }

            divida.Paga = true;
            divida.DataPagamento = DateTime.Now;
            context.SaveChanges();
            return true;
        }
    }
}
