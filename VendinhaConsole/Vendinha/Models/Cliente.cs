using System.ComponentModel.DataAnnotations;

namespace Vendinha.Models
{
    public class Cliente
    {
        private string cpf = "";
        private string? email;

        public int Id { get; set; }

        [Required(ErrorMessage = "O nome completo é obrigatório.")]
        [StringLength(150, ErrorMessage = "O nome completo pode ter no máximo 150 caracteres.")]
        public string NomeCompleto { get; set; } = "";

        [Required(ErrorMessage = "O CPF é obrigatório.")]
        public string Cpf
        {
            get
            {
                return this.cpf;
            }
            set
            {
                this.cpf = new string((value ?? "").Where(char.IsDigit).ToArray());
            }
        }

        public DateTime DataNascimento { get; set; }

        [EmailAddress(ErrorMessage = "O e-mail informado é inválido.")]
        [StringLength(150, ErrorMessage = "O e-mail pode ter no máximo 150 caracteres.")]
        public string? Email
        {
            get
            {
                return this.email;
            }
            set
            {
                this.email = string.IsNullOrWhiteSpace(value) ? null : value.ToLower().Trim();
            }
        }

        public int Idade
        {
            get
            {
                var hoje = DateTime.Today;
                var idade = hoje.Year - DataNascimento.Year;
                var hojeAnoNascimento = hoje.AddYears(-idade);
                if (DataNascimento > hojeAnoNascimento)
                {
                    idade--;
                }
                return idade;
            }
        }

        public decimal TotalDevido
        {
            get
            {
                return Dividas.Where(d => !d.Paga).Sum(d => d.Valor);
            }
        }

        public List<Divida> Dividas { get; set; } = new List<Divida>();
    }
}
