using Vendinha.Desktop.Componentes;

namespace Vendinha.Desktop
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer? components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            btnListar = new PrimaryButton(components);
            btnCadastrar = new PrimaryButton(components);
            lblTitulo = new Label();
            SuspendLayout();
            // 
            // btnListar
            // 
            btnListar.BackColor = Color.DarkBlue;
            btnListar.FlatAppearance.BorderSize = 0;
            btnListar.FlatStyle = FlatStyle.Flat;
            btnListar.Font = new Font("Arial", 12F);
            btnListar.ForeColor = Color.White;
            btnListar.Location = new Point(12, 90);
            btnListar.Name = "btnListar";
            btnListar.Size = new Size(200, 50);
            btnListar.TabIndex = 0;
            btnListar.Text = "Listar Clientes";
            btnListar.UseVisualStyleBackColor = false;
            btnListar.Click += btnListar_Click;
            // 
            // btnCadastrar
            // 
            btnCadastrar.BackColor = Color.DarkBlue;
            btnCadastrar.FlatAppearance.BorderSize = 0;
            btnCadastrar.FlatStyle = FlatStyle.Flat;
            btnCadastrar.Font = new Font("Arial", 12F);
            btnCadastrar.ForeColor = Color.White;
            btnCadastrar.Location = new Point(12, 146);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(200, 50);
            btnCadastrar.TabIndex = 1;
            btnCadastrar.Text = "Cadastrar Cliente";
            btnCadastrar.UseVisualStyleBackColor = false;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
            lblTitulo.Location = new Point(12, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(390, 59);
            lblTitulo.TabIndex = 2;
            lblTitulo.Text = "Vendinha Desktop";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(440, 230);
            Controls.Add(lblTitulo);
            Controls.Add(btnCadastrar);
            Controls.Add(btnListar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Vendinha";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PrimaryButton btnListar;
        private PrimaryButton btnCadastrar;
        private Label lblTitulo;
    }
}
