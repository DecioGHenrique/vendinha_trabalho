using Vendinha.Models;
using Vendinha.Services;

namespace Vendinha.Desktop.Screens
{
    public partial class ListarDividas : Form
    {
        private readonly DividaService service;
        private readonly Cliente cliente;

        public ListarDividas(DividaService service, Cliente cliente)
        {
            InitializeComponent();
            this.service = service;
            this.cliente = cliente;
            lblCliente.Text = "Cliente: " + cliente.NomeCompleto;
            CarregarDadosTabela();
        }

        public void CarregarDadosTabela()
        {
            var dividas = service.Consultar(cliente.Id);

            dgvDividas.Rows.Clear();

            foreach (var divida in dividas)
            {
                var linha = dgvDividas.Rows.Add(
                    divida.Id,
                    divida.Valor.ToString("C"),
                    divida.Paga ? "Paga" : "Em aberto",
                    divida.DataCriacao.ToString("dd/MM/yyyy HH:mm"),
                    divida.DataPagamento?.ToString("dd/MM/yyyy HH:mm")
                    );

                dgvDividas.Rows[linha].Tag = divida;
            }

            var total = dividas.Where(d => !d.Paga).Sum(d => d.Valor);
            lblTotal.Text = "Total devido: " + total.ToString("C");
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            var divida = new Divida() { Valor = nudValor.Value };

            var sucesso = service.Criar(cliente.Id, divida, out var erros);
            if (sucesso)
            {
                nudValor.Value = 0;
                CarregarDadosTabela();
            }
            else
            {
                MessageBox.Show(
                    string.Join("\n", erros.Select(erro => erro.ErrorMessage)),
                    "Falha ao cadastrar a dívida");
            }
        }

        private void btnPagar_Click(object sender, EventArgs e)
        {
            var divida = dgvDividas.CurrentRow?.Tag as Divida;
            if (divida == null)
            {
                MessageBox.Show("Selecione uma dívida na tabela.");
                return;
            }

            var sucesso = service.Pagar(cliente.Id, divida.Id, out var erros);
            if (sucesso)
            {
                MessageBox.Show("Pagamento registrado com sucesso");
                CarregarDadosTabela();
            }
            else
            {
                MessageBox.Show(
                    string.Join("\n", erros.Select(erro => erro.ErrorMessage)),
                    "Falha ao registrar o pagamento");
            }
        }
    }
}
