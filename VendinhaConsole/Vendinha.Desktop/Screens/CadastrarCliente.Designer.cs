namespace Vendinha.Desktop.Screens
{
    partial class CadastrarCliente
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
            lblNome = new Label();
            txtNome = new TextBox();
            lblCpf = new Label();
            txtCpf = new TextBox();
            lblNascimento = new Label();
            dtpNascimento = new DateTimePicker();
            lblEmail = new Label();
            txtEmail = new TextBox();
            btnSalvar = new Componentes.PrimaryButton(components);
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Arial", 32F);
            lblTitulo.Location = new Point(60, 19);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(263, 49);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Novo Cliente";
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Location = new Point(60, 99);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(96, 15);
            lblNome.TabIndex = 1;
            lblNome.Text = "Nome completo *";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(60, 120);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(400, 23);
            txtNome.TabIndex = 2;
            // 
            // lblCpf
            // 
            lblCpf.AutoSize = true;
            lblCpf.Location = new Point(60, 155);
            lblCpf.Name = "lblCpf";
            lblCpf.Size = new Size(35, 15);
            lblCpf.TabIndex = 3;
            lblCpf.Text = "CPF *";
            // 
            // txtCpf
            // 
            txtCpf.Location = new Point(60, 176);
            txtCpf.Name = "txtCpf";
            txtCpf.Size = new Size(200, 23);
            txtCpf.TabIndex = 4;
            // 
            // lblNascimento
            // 
            lblNascimento.AutoSize = true;
            lblNascimento.Location = new Point(60, 211);
            lblNascimento.Name = "lblNascimento";
            lblNascimento.Size = new Size(125, 15);
            lblNascimento.TabIndex = 5;
            lblNascimento.Text = "Data de nascimento *";
            // 
            // dtpNascimento
            // 
            dtpNascimento.Checked = false;
            dtpNascimento.CustomFormat = "dd/MM/yyyy";
            dtpNascimento.Format = DateTimePickerFormat.Custom;
            dtpNascimento.Location = new Point(60, 232);
            dtpNascimento.Name = "dtpNascimento";
            dtpNascimento.ShowCheckBox = true;
            dtpNascimento.Size = new Size(200, 23);
            dtpNascimento.TabIndex = 6;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(60, 267);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(104, 15);
            lblEmail.TabIndex = 7;
            lblEmail.Text = "E-mail (opcional)";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(60, 288);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(400, 23);
            txtEmail.TabIndex = 8;
            // 
            // btnSalvar
            // 
            btnSalvar.BackColor = Color.DarkBlue;
            btnSalvar.FlatAppearance.BorderSize = 0;
            btnSalvar.FlatStyle = FlatStyle.Flat;
            btnSalvar.Font = new Font("Arial", 12F);
            btnSalvar.ForeColor = Color.White;
            btnSalvar.Location = new Point(60, 335);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(200, 50);
            btnSalvar.TabIndex = 9;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = false;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // CadastrarCliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(520, 410);
            Controls.Add(btnSalvar);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(dtpNascimento);
            Controls.Add(lblNascimento);
            Controls.Add(txtCpf);
            Controls.Add(lblCpf);
            Controls.Add(txtNome);
            Controls.Add(lblNome);
            Controls.Add(lblTitulo);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CadastrarCliente";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Novo Cliente";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblNome;
        private TextBox txtNome;
        private Label lblCpf;
        private TextBox txtCpf;
        private Label lblNascimento;
        private DateTimePicker dtpNascimento;
        private Label lblEmail;
        private TextBox txtEmail;
        private Componentes.PrimaryButton btnSalvar;
    }
}
