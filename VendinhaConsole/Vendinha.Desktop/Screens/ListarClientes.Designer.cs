namespace Vendinha.Desktop.Screens
{
    partial class ListarClientes
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer? components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblTitulo = new Label();
            lblBusca = new Label();
            txtBusca = new TextBox();
            btnBuscar = new Componentes.PrimaryButton(components);
            dgvClientes = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colNome = new DataGridViewTextBoxColumn();
            colCpf = new DataGridViewTextBoxColumn();
            colDataNascimento = new DataGridViewTextBoxColumn();
            colIdade = new DataGridViewTextBoxColumn();
            colEmail = new DataGridViewTextBoxColumn();
            colTotalDevido = new DataGridViewTextBoxColumn();
            btnAnterior = new Componentes.PrimaryButton(components);
            lblPagina = new Label();
            btnProxima = new Componentes.PrimaryButton(components);
            btnDividas = new Componentes.PrimaryButton(components);
            btnEditar = new Componentes.PrimaryButton(components);
            btnExcluir = new Componentes.PrimaryButton(components);
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Arial", 32F);
            lblTitulo.Location = new Point(20, 10);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(173, 49);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Clientes";
            // 
            // lblBusca
            // 
            lblBusca.AutoSize = true;
            lblBusca.Location = new Point(20, 76);
            lblBusca.Name = "lblBusca";
            lblBusca.Size = new Size(106, 15);
            lblBusca.TabIndex = 1;
            lblBusca.Text = "Buscar pelo nome";
            // 
            // txtBusca
            // 
            txtBusca.Location = new Point(20, 98);
            txtBusca.Name = "txtBusca";
            txtBusca.Size = new Size(320, 23);
            txtBusca.TabIndex = 2;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.DarkBlue;
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.Font = new Font("Arial", 12F);
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Location = new Point(350, 90);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(110, 38);
            btnBuscar.TabIndex = 3;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // dgvClientes
            // 
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.AllowUserToDeleteRows = false;
            dgvClientes.BackgroundColor = SystemColors.ButtonHighlight;
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.Columns.AddRange(new DataGridViewColumn[] { colId, colNome, colCpf, colDataNascimento, colIdade, colEmail, colTotalDevido });
            dgvClientes.Location = new Point(20, 140);
            dgvClientes.MultiSelect = false;
            dgvClientes.Name = "dgvClientes";
            dgvClientes.ReadOnly = true;
            dgvClientes.RowHeadersVisible = false;
            dgvClientes.RowTemplate.Height = 32;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.ShowCellErrors = false;
            dgvClientes.Size = new Size(860, 300);
            dgvClientes.TabIndex = 4;
            // 
            // colId
            // 
            colId.HeaderText = "Id";
            colId.Name = "colId";
            colId.ReadOnly = true;
            colId.Width = 50;
            // 
            // colNome
            // 
            colNome.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colNome.HeaderText = "Nome completo";
            colNome.Name = "colNome";
            colNome.ReadOnly = true;
            // 
            // colCpf
            // 
            colCpf.HeaderText = "CPF";
            colCpf.Name = "colCpf";
            colCpf.ReadOnly = true;
            colCpf.Width = 120;
            // 
            // colDataNascimento
            // 
            colDataNascimento.HeaderText = "Nascimento";
            colDataNascimento.Name = "colDataNascimento";
            colDataNascimento.ReadOnly = true;
            colDataNascimento.Width = 100;
            // 
            // colIdade
            // 
            colIdade.HeaderText = "Idade";
            colIdade.Name = "colIdade";
            colIdade.ReadOnly = true;
            colIdade.Width = 55;
            // 
            // colEmail
            // 
            colEmail.HeaderText = "E-mail";
            colEmail.Name = "colEmail";
            colEmail.ReadOnly = true;
            colEmail.Width = 190;
            // 
            // colTotalDevido
            // 
            colTotalDevido.HeaderText = "Total devido";
            colTotalDevido.Name = "colTotalDevido";
            colTotalDevido.ReadOnly = true;
            colTotalDevido.Width = 110;
            // 
            // btnAnterior
            // 
            btnAnterior.BackColor = Color.DarkBlue;
            btnAnterior.FlatAppearance.BorderSize = 0;
            btnAnterior.FlatStyle = FlatStyle.Flat;
            btnAnterior.Font = new Font("Arial", 12F);
            btnAnterior.ForeColor = Color.White;
            btnAnterior.Location = new Point(20, 455);
            btnAnterior.Name = "btnAnterior";
            btnAnterior.Size = new Size(110, 40);
            btnAnterior.TabIndex = 5;
            btnAnterior.Text = "< Anterior";
            btnAnterior.UseVisualStyleBackColor = false;
            btnAnterior.Click += btnAnterior_Click;
            // 
            // lblPagina
            // 
            lblPagina.AutoSize = true;
            lblPagina.Font = new Font("Arial", 12F);
            lblPagina.Location = new Point(145, 466);
            lblPagina.Name = "lblPagina";
            lblPagina.Size = new Size(68, 18);
            lblPagina.TabIndex = 6;
            lblPagina.Text = "Página 1";
            // 
            // btnProxima
            // 
            btnProxima.BackColor = Color.DarkBlue;
            btnProxima.FlatAppearance.BorderSize = 0;
            btnProxima.FlatStyle = FlatStyle.Flat;
            btnProxima.Font = new Font("Arial", 12F);
            btnProxima.ForeColor = Color.White;
            btnProxima.Location = new Point(235, 455);
            btnProxima.Name = "btnProxima";
            btnProxima.Size = new Size(110, 40);
            btnProxima.TabIndex = 7;
            btnProxima.Text = "Próxima >";
            btnProxima.UseVisualStyleBackColor = false;
            btnProxima.Click += btnProxima_Click;
            // 
            // btnDividas
            // 
            btnDividas.BackColor = Color.DarkBlue;
            btnDividas.FlatAppearance.BorderSize = 0;
            btnDividas.FlatStyle = FlatStyle.Flat;
            btnDividas.Font = new Font("Arial", 12F);
            btnDividas.ForeColor = Color.White;
            btnDividas.Location = new Point(500, 455);
            btnDividas.Name = "btnDividas";
            btnDividas.Size = new Size(120, 40);
            btnDividas.TabIndex = 8;
            btnDividas.Text = "Dívidas";
            btnDividas.UseVisualStyleBackColor = false;
            btnDividas.Click += btnDividas_Click;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = Color.DarkBlue;
            btnEditar.FlatAppearance.BorderSize = 0;
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.Font = new Font("Arial", 12F);
            btnEditar.ForeColor = Color.White;
            btnEditar.Location = new Point(630, 455);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(120, 40);
            btnEditar.TabIndex = 9;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnExcluir
            // 
            btnExcluir.BackColor = Color.Firebrick;
            btnExcluir.FlatAppearance.BorderSize = 0;
            btnExcluir.FlatStyle = FlatStyle.Flat;
            btnExcluir.Font = new Font("Arial", 12F);
            btnExcluir.ForeColor = Color.White;
            btnExcluir.Location = new Point(760, 455);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(120, 40);
            btnExcluir.TabIndex = 10;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = false;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // ListarClientes
            // 
            AcceptButton = btnBuscar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            ClientSize = new Size(900, 515);
            Controls.Add(btnExcluir);
            Controls.Add(btnEditar);
            Controls.Add(btnDividas);
            Controls.Add(btnProxima);
            Controls.Add(lblPagina);
            Controls.Add(btnAnterior);
            Controls.Add(dgvClientes);
            Controls.Add(btnBuscar);
            Controls.Add(txtBusca);
            Controls.Add(lblBusca);
            Controls.Add(lblTitulo);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ListarClientes";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Clientes";
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblBusca;
        private TextBox txtBusca;
        private Componentes.PrimaryButton btnBuscar;
        private DataGridView dgvClientes;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colNome;
        private DataGridViewTextBoxColumn colCpf;
        private DataGridViewTextBoxColumn colDataNascimento;
        private DataGridViewTextBoxColumn colIdade;
        private DataGridViewTextBoxColumn colEmail;
        private DataGridViewTextBoxColumn colTotalDevido;
        private Componentes.PrimaryButton btnAnterior;
        private Label lblPagina;
        private Componentes.PrimaryButton btnProxima;
        private Componentes.PrimaryButton btnDividas;
        private Componentes.PrimaryButton btnEditar;
        private Componentes.PrimaryButton btnExcluir;
    }
}
