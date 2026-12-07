using Vendinha.Contexts;
using Vendinha.Desktop.Screens;
using Vendinha.Services;

namespace Vendinha.Desktop
{
    public partial class Form1 : Form
    {
        private readonly ClienteService clienteService;
        private readonly DividaService dividaService;

        public Form1()
        {
            var context = new VendinhaDbContext(VendinhaDbContext.ConnectionString);
            context.CriarBanco();

            clienteService = new ClienteService(context);
            dividaService = new DividaService(context);
            InitializeComponent();
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            var tela = new ListarClientes(clienteService, dividaService);
            tela.ShowDialog(this);
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            var tela = new CadastrarCliente(clienteService);
            tela.ShowDialog(this);
        }
    }
}
