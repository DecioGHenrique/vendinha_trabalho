using Vendinha.Models;
using Vendinha.Services;

namespace Vendinha.Desktop.Screens
{
    public partial class ListarClientes : Form
    {
        private readonly ClienteService clienteService;
        private readonly DividaService dividaService;
        private int pagina = 1;

        public ListarClientes(ClienteService clienteService, DividaService dividaService)
        {
            InitializeComponent();
            this.clienteService = clienteService;
            this.dividaService = dividaService;
            CarregarPagina(1);
        }

        public void CarregarPagina(int novaPagina)
        {
            var clientes = clienteService.Consultar(txtBusca.Text, novaPagina);

            if (clientes.Count == 0 && novaPagina > 1)
            {
                CarregarPagina(novaPagina - 1);
                return;
            }

            pagina = novaPagina;
            lblPagina.Text = "Página " + pagina;
            btnAnterior.Enabled = pagina > 1;
            CarregarDadosTabela(clientes);
        }

        public void CarregarDadosTabela(List<Cliente> clientes)
        {
            dgvClientes.Rows.Clear();

            foreach (var cliente in clientes)
            {
                var linha = dgvClientes.Rows.Add(
                    cliente.Id,
                    cliente.NomeCompleto,
                    ulong.Parse(cliente.Cpf).ToString(@"000\.000\.000\-00"),
                    cliente.DataNascimento.ToString("dd/MM/yyyy"),
                    cliente.Idade,
                    cliente.Email,
                    cliente.TotalDevido.ToString("C")
                    );

                dgvClientes.Rows[linha].Tag = cliente;
            }
        }

        private Cliente? ClienteSelecionado()
        {
            var cliente = dgvClientes.CurrentRow?.Tag as Cliente;

            if (cliente == null)
            {
                MessageBox.Show("Selecione um cliente na tabela.");
            }

            return cliente;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CarregarPagina(1);
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            CarregarPagina(pagina - 1);
        }

        private void btnProxima_Click(object sender, EventArgs e)
        {
            if (clienteService.Consultar(txtBusca.Text, pagina + 1).Count == 0)
            {
                MessageBox.Show("Não há mais clientes.");
                return;
            }

            CarregarPagina(pagina + 1);
        }

        private void btnDividas_Click(object sender, EventArgs e)
        {
            var cliente = ClienteSelecionado();
            if (cliente == null)
            {
                return;
            }

            var tela = new ListarDividas(dividaService, cliente);
            tela.ShowDialog(this);

            CarregarPagina(pagina);
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            var cliente = ClienteSelecionado();
            if (cliente == null)
            {
                return;
            }

            var tela = new CadastrarCliente(clienteService, cliente);
            tela.ShowDialog(this);

            CarregarPagina(pagina);
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            var cliente = ClienteSelecionado();
            if (cliente == null)
            {
                return;
            }

            var resposta = MessageBox.Show(
                "Excluir " + cliente.NomeCompleto + "? As dívidas dele também serão excluídas.",
                "Excluir cliente",
                MessageBoxButtons.YesNo);

            if (resposta != DialogResult.Yes)
            {
                return;
            }

            if (!clienteService.Excluir(cliente.Id))
            {
                MessageBox.Show("Cliente não encontrado.");
            }

            CarregarPagina(pagina);
        }
    }
}
