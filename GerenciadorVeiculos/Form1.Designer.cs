namespace GerenciadorVeiculos
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtModelo = new TextBox();
            txtDiaria = new TextBox();
            txtEspecifico = new TextBox();
            cmbTipo = new ComboBox();
            lblEspecifico = new Label();
            label3 = new Label();
            label1 = new Label();
            lblDiaria = new Label();
            btnLimpar = new Button();
            btnSalvar = new Button();
            btnEditar = new Button();
            btnExcluir = new Button();
            dgvVeiculos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvVeiculos).BeginInit();
            SuspendLayout();
            // 
            // txtModelo
            // 
            txtModelo.Location = new Point(143, 52);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(220, 23);
            txtModelo.TabIndex = 0;
            // 
            // txtDiaria
            // 
            txtDiaria.Location = new Point(143, 101);
            txtDiaria.Name = "txtDiaria";
            txtDiaria.Size = new Size(220, 23);
            txtDiaria.TabIndex = 1;
            // 
            // txtEspecifico
            // 
            txtEspecifico.Location = new Point(143, 150);
            txtEspecifico.Name = "txtEspecifico";
            txtEspecifico.Size = new Size(220, 23);
            txtEspecifico.TabIndex = 2;
            // 
            // cmbTipo
            // 
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Items.AddRange(new object[] { "Carro", "Moto" });
            cmbTipo.Location = new Point(143, 199);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(220, 23);
            cmbTipo.TabIndex = 3;
            cmbTipo.SelectedIndexChanged += cmbTipo_SelectedIndexChanged;
            // 
            // lblEspecifico
            // 
            lblEspecifico.AutoSize = true;
            lblEspecifico.Location = new Point(43, 153);
            lblEspecifico.Name = "lblEspecifico";
            lblEspecifico.Size = new Size(43, 15);
            lblEspecifico.TabIndex = 12;
            lblEspecifico.Text = "Portas:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(43, 202);
            label3.Name = "label3";
            label3.Size = new Size(34, 15);
            label3.TabIndex = 11;
            label3.Text = "Tipo:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(43, 55);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 10;
            label1.Text = "Modelo:";
            // 
            // lblDiaria
            // 
            lblDiaria.AutoSize = true;
            lblDiaria.Location = new Point(43, 104);
            lblDiaria.Name = "lblDiaria";
            lblDiaria.Size = new Size(40, 15);
            lblDiaria.TabIndex = 13;
            lblDiaria.Text = "Diária:";
            // 
            // btnLimpar
            // 
            btnLimpar.Location = new Point(43, 241);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(150, 38);
            btnLimpar.TabIndex = 4;
            btnLimpar.Text = "Limpar Campos";
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // btnSalvar
            // 
            btnSalvar.Location = new Point(213, 241);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(150, 38);
            btnSalvar.TabIndex = 5;
            btnSalvar.Text = "Cadastrar Veículo";
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Enabled = false;
            btnEditar.Location = new Point(43, 291);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(150, 38);
            btnEditar.TabIndex = 6;
            btnEditar.Text = "Editar Selecionado";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnExcluir
            // 
            btnExcluir.Enabled = false;
            btnExcluir.Location = new Point(213, 291);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(150, 38);
            btnExcluir.TabIndex = 7;
            btnExcluir.Text = "Excluir Selecionado";
            btnExcluir.UseVisualStyleBackColor = true;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // dgvVeiculos
            // 
            dgvVeiculos.AllowUserToAddRows = false;
            dgvVeiculos.AllowUserToDeleteRows = false;
            dgvVeiculos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVeiculos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVeiculos.Location = new Point(43, 335);
            dgvVeiculos.MultiSelect = false;
            dgvVeiculos.Name = "dgvVeiculos";
            dgvVeiculos.ReadOnly = true;
            dgvVeiculos.RowHeadersWidth = 25;
            dgvVeiculos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVeiculos.Size = new Size(320, 220);
            dgvVeiculos.TabIndex = 8;
            dgvVeiculos.CellClick += dgvVeiculos_CellClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(417, 593);
            Controls.Add(dgvVeiculos);
            Controls.Add(btnExcluir);
            Controls.Add(btnEditar);
            Controls.Add(btnSalvar);
            Controls.Add(btnLimpar);
            Controls.Add(label1);
            Controls.Add(label3);
            Controls.Add(lblEspecifico);
            Controls.Add(lblDiaria);
            Controls.Add(cmbTipo);
            Controls.Add(txtEspecifico);
            Controls.Add(txtDiaria);
            Controls.Add(txtModelo);
            Name = "Form1";
            Text = "Gerenciador de Veículos";
            ((System.ComponentModel.ISupportInitialize)dgvVeiculos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private TextBox txtModelo;
        private TextBox txtDiaria;
        private TextBox txtEspecifico;
        private ComboBox cmbTipo;
        private Label lblEspecifico;
        private Label label3;
        private Label label1;
        private Label lblDiaria;
        private Button btnLimpar;
        private Button btnSalvar;
        private Button btnEditar;
        private Button btnExcluir;
        private DataGridView dgvVeiculos;
    }
}
