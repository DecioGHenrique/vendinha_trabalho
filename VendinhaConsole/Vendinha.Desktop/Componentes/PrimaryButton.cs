using System.ComponentModel;

namespace Vendinha.Desktop.Componentes
{
    public partial class PrimaryButton : Button
    {
        public PrimaryButton()
        {
            BackColor = Color.DarkBlue;
            ForeColor = Color.White;
            Font = new Font("Arial", 12);
            FlatStyle = FlatStyle.Flat;
            Height = 50;

            this.FlatAppearance.BorderSize = 0;

            InitializeComponent();
        }

        public PrimaryButton(IContainer container)
        {
            container.Add(this);

            InitializeComponent();
        }
    }
}
