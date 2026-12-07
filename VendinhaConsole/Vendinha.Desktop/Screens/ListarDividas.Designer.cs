namespace Vendinha.Desktop.Screens
{
    partial class ListarDividas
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
            lblCliente = new Label();
            lblTotal = new Label();
            dgvDividas = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colValor = new DataGridViewTextBoxColumn();
            colSituacao = new DataGridViewTextBoxColumn();
            colDataCriacao = new DataGridViewTextBoxColumn();
            colDataPagamento = new DataGridViewTextBoxColumn();
            lblValor = new Label();
            nudValor = new NumericUpDown();
            btnCadastrar = new Componentes.PrimaryButton(components);
            btnPagar = new Componentes.PrimaryButton(components);
            ((System.ComponentModel.ISupportInitialize)dgvDividas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudValor).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Arial", 32F);
            lblTitulo.Location = new Point(20, 10);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(165, 49);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Dívidas";
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Arial", 12F);
            lblCliente.Location = new Point(20, 72);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(60, 18);
            lblCliente.TabIndex = 1;
            lblCliente.Text = "Cliente";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Arial", 12F, FontStyle.Bold);
            lblTotal.Location = new Point(20, 100);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(160, 18);
            lblTotal.TabIndex = 2;
            lblTotal.Text = "Total devido: R$ 0,00";
            // 
            // dgvDividas
            // 
            dgvDividas.AllowUserToAddRows = false;
            dgvDividas.AllowUserToDeleteRows = false;
            dgvDividas.BackgroundColor = SystemColors.ButtonHighlight;
            dgvDividas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDividas.Columns.AddRange(new DataGridViewColumn[] { colId, colValor, colSituacao, colDataCriacao, colDataPagamento });
            dgvDividas.Location = new Point(20, 135);
            dgvDividas.MultiSelect = false;
            dgvDividas.Name = "dgvDividas";
            dgvDividas.ReadOnly = true;
            dgvDividas.RowHeadersVisible = false;
            dgvDividas.RowTemplate.Height = 32;
            dgvDividas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDividas.ShowCellErrors = false;
            dgvDividas.Size = new Size(720, 200);
            dgvDividas.TabIndex = 3;
            // 
            // colId
            // 
            colId.HeaderText = "Id";
            colId.Name = "colId";
            colId.ReadOnly = true;
            colId.Width = 50;
            // 
            // colValor
            // 
            colValor.HeaderText = "Valor";
            colValor.Name = "colValor";
            colValor.ReadOnly = true;
            colValor.Width = 120;
            // 
            // colSituacao
            // 
            colSituacao.HeaderText = "Situação";
            colSituacao.Name = "colSituacao";
            colSituacao.ReadOnly = true;
            colSituacao.Width = 100;
            // 
            // colDataCriacao
            // 
            colDataCriacao.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colDataCriacao.HeaderText = "Data de criação";
            colDataCriacao.Name = "colDataCriacao";
            colDataCriacao.ReadOnly = true;
            // 
            // colDataPagamento
            // 
            colDataPagamento.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colDataPagamento.HeaderText = "Data de pagamento";
            colDataPagamento.Name = "colDataPagamento";
            colDataPagamento.ReadOnly = true;
            // 
            // lblValor
            // 
            lblValor.AutoSize = true;
            lblValor.Location = new Point(20, 358);
            lblValor.Name = "lblValor";
            lblValor.Size = new Size(120, 15);
            lblValor.TabIndex = 4;
            lblValor.Text = "Valor da nova dívida";
            // 
            // nudValor
            // 
            nudValor.DecimalPlaces = 2;
            nudValor.Location = new Point(20, 380);
            nudValor.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
            nudValor.Name = "nudValor";
            nudValor.Size = new Size(150, 23);
            nudValor.TabIndex = 5;
            nudValor.ThousandsSeparator = true;
            // 
            // btnCadastrar
            // 
            btnCadastrar.BackColor = Color.DarkBlue;
            btnCadastrar.FlatAppearance.BorderSize = 0;
            btnCadastrar.FlatStyle = FlatStyle.Flat;
            btnCadastrar.Font = new Font("Arial", 12F);
            btnCadastrar.ForeColor = Color.White;
            btnCadastrar.Location = new Point(185, 370);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(180, 40);
            btnCadastrar.TabIndex = 6;
            btnCadastrar.Text = "Cadastrar dívida";
            btnCadastrar.UseVisualStyleBackColor = false;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // btnPagar
            // 
            btnPagar.BackColor = Color.DarkBlue;
            btnPagar.FlatAppearance.BorderSize = 0;
            btnPagar.FlatStyle = FlatStyle.Flat;
            btnPagar.Font = new Font("Arial", 12F);
            btnPagar.ForeColor = Color.White;
            btnPagar.Location = new Point(480, 370);
            btnPagar.Name = "btnPagar";
            btnPagar.Size = new Size(260, 40);
            btnPagar.TabIndex = 7;
            btnPagar.Text = "Pagar dívida selecionada";
            btnPagar.UseVisualStyleBackColor = false;
            btnPagar.Click += btnPagar_Click;
            // 
            // ListarDividas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            ClientSize = new Size(760, 430);
            Controls.Add(btnPagar);
            Controls.Add(btnCadastrar);
            Controls.Add(nudValor);
            Controls.Add(lblValor);
            Controls.Add(dgvDividas);
            Controls.Add(lblTotal);
            Controls.Add(lblCliente);
            Controls.Add(lblTitulo);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ListarDividas";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Dívidas";
            ((System.ComponentModel.ISupportInitialize)dgvDividas).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudValor).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblCliente;
        private Label lblTotal;
        private DataGridView dgvDividas;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colValor;
        private DataGridViewTextBoxColumn colSituacao;
        private DataGridViewTextBoxColumn colDataCriacao;
        private DataGridViewTextBoxColumn colDataPagamento;
        private Label lblValor;
        private NumericUpDown nudValor;
        private Componentes.PrimaryButton btnCadastrar;
        private Componentes.PrimaryButton btnPagar;
    }
}
