using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Vendinha.Contexts;
using Vendinha.Models;

namespace Vendinha.Services
{
    public class ClienteService
    {
        private VendinhaDbContext context;

        public ClienteService(VendinhaDbContext context)
        {
            this.context = context;
        }

        public List<Cliente> Consultar(string? busca, int pagina)
        {
            var texto = (busca ?? "").ToLower();

            return context.Clientes.AsNoTracking().Include(c => c.Dividas).ToList()
                .Where(c => c.NomeCompleto.ToLower().Contains(texto))
                .OrderByDescending(c => c.TotalDevido)
                .ThenBy(c => c.NomeCompleto)
                .Skip((Math.Max(pagina, 1) - 1) * 10)
                .Take(10)
                .ToList();
        }

        public Cliente? Obter(int id)
        {
            return context.Clientes.Include(c => c.Dividas).AsNoTracking().FirstOrDefault(c => c.Id == id);
        }

        public bool Criar(Cliente cliente, out List<ValidationResult> erros)
        {
            if (!Validar(cliente, 0, out erros))
            {
                return false;
            }

            cliente.Id = 0;
            cliente.Dividas.Clear();
            context.Add(cliente);
            context.SaveChanges();
            return true;
        }

        public bool Atualizar(int id, Cliente cliente, out List<ValidationResult> erros)
        {
            if (!Validar(cliente, id, out erros))
            {
                return false;
            }

            var atual = context.Clientes.Find(id);

            if (atual == null)
            {
                erros.Add(new ValidationResult("Cliente não encontrado."));
                return false;
            }

            atual.NomeCompleto = cliente.NomeCompleto;
            atual.Cpf = cliente.Cpf;
            atual.DataNascimento = cliente.DataNascimento;
            atual.Email = cliente.Email;
            context.SaveChanges();
            return true;
        }

        public bool Excluir(int id)
        {
            var cliente = context.Clientes.Find(id);

            if (cliente == null)
            {
                return false;
            }

            context.Remove(cliente);
            context.SaveChanges();
            return true;
        }

        public bool Validar(Cliente cliente, int idAtual, out List<ValidationResult> erros)
        {
            var vcontext = new ValidationContext(cliente);
            erros = new List<ValidationResult>();
            Validator.TryValidateObject(cliente, vcontext, erros, true);

            if (cliente.DataNascimento == default)
            {
                erros.Add(new ValidationResult("A data de nascimento é obrigatória.", ["DataNascimento"]));
            }

            if (cliente.Cpf != "" && !CpfValido(cliente.Cpf))
            {
                erros.Add(new ValidationResult("O CPF informado é inválido.", ["Cpf"]));
            }

            var existe = context.Clientes.Any(c => c.Cpf == cliente.Cpf && c.Id != idAtual);

            if (existe)
            {
                erros.Add(new ValidationResult($"Já existe um cliente com o CPF {cliente.Cpf}.", ["Cpf"]));
            }

            return erros.Count == 0;
        }

        private bool CpfValido(string cpf)
        {
            if (cpf.Length != 11 || cpf.Distinct().Count() == 1)
            {
                return false;
            }

            return cpf[9] - '0' == CalcularDigito(cpf, 9)
                && cpf[10] - '0' == CalcularDigito(cpf, 10);
        }

        private int CalcularDigito(string cpf, int quantidade)
        {
            var soma = 0;

            for (int i = 0; i < quantidade; i++)
            {
                soma += (cpf[i] - '0') * (quantidade + 1 - i);
            }

            var resto = soma % 11;
            return resto < 2 ? 0 : 11 - resto;
        }
    }
}
