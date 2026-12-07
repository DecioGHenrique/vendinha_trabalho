using System.ComponentModel.DataAnnotations;
using Vendinha.Models;
using Vendinha.Services;

namespace Vendinha.Desktop.Screens
{
    public partial class CadastrarCliente : Form
    {
        private readonly ClienteService service;
        private readonly Cliente? cliente;

        public CadastrarCliente(ClienteService service, Cliente? cliente = null)
        {
            InitializeComponent();
            this.service = service;
            this.cliente = cliente;

            dtpNascimento.Checked = false;

            if (cliente != null)
            {
                Text = "Editar Cliente";
                lblTitulo.Text = "Editar Cliente";
                txtNome.Text = cliente.NomeCompleto;
                txtCpf.Text = cliente.Cpf;
                txtEmail.Text = cliente.Email;
                dtpNascimento.Value = cliente.DataNascimento;
                dtpNascimento.Checked = true;
            }
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            var novo = new Cliente()
            {
                NomeCompleto = txtNome.Text,
                Cpf = txtCpf.Text,
                Email = txtEmail.Text,
                DataNascimento = dtpNascimento.Checked ? dtpNascimento.Value.Date : default,
            };

            List<ValidationResult> erros;
            bool sucesso;

            if (cliente == null)
            {
                sucesso = service.Criar(novo, out erros);
            }
            else
            {
                sucesso = service.Atualizar(cliente.Id, novo, out erros);
            }

            if (sucesso)
            {
                MessageBox.Show("Cliente salvo com sucesso");
                this.Close();
            }
            else
            {
                MessageBox.Show(
                    string.Join("\n", erros.Select(erro => erro.ErrorMessage)),
                    "Falha ao salvar o cliente");
            }
        }
    }
}
