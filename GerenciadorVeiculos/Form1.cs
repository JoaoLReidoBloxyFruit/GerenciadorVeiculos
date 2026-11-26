using System;
using System.Windows.Forms;
using GerenciadorVeiculos.Dados;
using GerenciadorVeiculos.Modelos;

namespace GerenciadorVeiculos
{
    public partial class Form1 : Form
    {
        // Guarda o ID do veículo selecionado na tabela
        private int idSelecionado = 0;

        public Form1()
        {
            InitializeComponent();

            // Já deixa o carro selecionado assim que a janela abre
            cmbTipo.SelectedIndex = 0;

            // Carrega os veículos do banco ao abrir a tela
            CarregarGrade();
            LimparCampos();
        }

        // Quando o usuário muda entre Carro e Moto na lista suspensa
        private void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTipo.SelectedItem != null && cmbTipo.SelectedItem.ToString() == "Carro")
            {
                lblEspecifico.Text = "Portas:";
            }
            else
            {
                lblEspecifico.Text = "Cilindradas:";
            }
        }

        // Carrega os dados do banco no DataGridView
        private void CarregarGrade()
        {
            try
            {
                VeiculoDAO dao = new VeiculoDAO();
                dgvVeiculos.DataSource = dao.ListarTodos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar veículos: " + ex.Message,
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Clique do botão Cadastrar Veículo
        private void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Validação básica: verificar se algum campo ficou em branco
                if (txtModelo.Text == "" || txtDiaria.Text == "" || txtEspecifico.Text == "")
                {
                    MessageBox.Show("Por favor, preencha todos os campos.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 2. Coletando os valores digitados na tela
                string modelo = txtModelo.Text;
                decimal diaria = Convert.ToDecimal(txtDiaria.Text);
                int especifico = Convert.ToInt32(txtEspecifico.Text);
                string tipo = cmbTipo.SelectedItem.ToString();

                Veiculo veiculo = null;

                // 3. Polimorfismo: instanciando Carro ou Moto
                if (tipo == "Carro")
                {
                    veiculo = new Carro(modelo, diaria, especifico);
                }
                else
                {
                    veiculo = new Moto(modelo, diaria, especifico);
                }

                // 4. Enviando para o banco de dados através do DAO
                VeiculoDAO dao = new VeiculoDAO();
                dao.Cadastrar(veiculo);

                // 5. Exibindo mensagem de confirmação
                decimal seguro = veiculo.CalcularSeguro();
                string mensagem = $"Veículo cadastrado com sucesso no banco de dados!\n\n" +
                                  $"Modelo: {veiculo.Modelo}\n" +
                                  $"Diária: R$ {veiculo.ValorDiaria:F2}\n" +
                                  $"Seguro calculado: R$ {seguro:F2}";

                MessageBox.Show(mensagem, "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Atualiza a tabela e limpa a tela
                CarregarGrade();
                LimparCampos();
            }
            catch (FormatException)
            {
                MessageBox.Show("Os campos de Diária e Portas/Cilindradas aceitam somente números.", "Formato Inválido", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocorreu um erro ao salvar: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Clique em uma linha da tabela: preenche os campos
        private void dgvVeiculos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow linha = dgvVeiculos.Rows[e.RowIndex];

                idSelecionado = Convert.ToInt32(linha.Cells["ID"].Value);
                txtModelo.Text = linha.Cells["Modelo"].Value.ToString();
                cmbTipo.SelectedItem = linha.Cells["Tipo"].Value.ToString();
                txtDiaria.Text = Convert.ToDecimal(linha.Cells["Diária (R$)"].Value).ToString();
                txtEspecifico.Text = linha.Cells["Portas / Cilindradas"].Value.ToString();

                btnSalvar.Enabled = false;
                btnEditar.Enabled = true;
                btnExcluir.Enabled = true;
            }
        }

        // Clique do botão Editar
        private void btnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                if (idSelecionado == 0)
                {
                    MessageBox.Show("Selecione um veículo na tabela.");
                    return;
                }

                if (txtModelo.Text == "" || txtDiaria.Text == "" || txtEspecifico.Text == "")
                {
                    MessageBox.Show("Por favor, preencha todos os campos.");
                    return;
                }

                string modelo = txtModelo.Text;
                decimal diaria = Convert.ToDecimal(txtDiaria.Text);
                int especifico = Convert.ToInt32(txtEspecifico.Text);
                string tipo = cmbTipo.SelectedItem.ToString();

                Veiculo veiculo = null;

                if (tipo == "Carro")
                {
                    veiculo = new Carro(modelo, diaria, especifico);
                }
                else
                {
                    veiculo = new Moto(modelo, diaria, especifico);
                }

                // Informa qual registro será atualizado
                veiculo.Id = idSelecionado;

                VeiculoDAO dao = new VeiculoDAO();
                dao.Atualizar(veiculo);

                MessageBox.Show("Veículo atualizado com sucesso!");

                CarregarGrade();
                LimparCampos();
            }
            catch (FormatException)
            {
                MessageBox.Show("Digite valores numéricos válidos.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao editar: " + ex.Message);
            }
        }

        // Clique do botão Excluir
        private void btnExcluir_Click(object sender, EventArgs e)
        {
            try
            {
                if (idSelecionado == 0)
                {
                    MessageBox.Show("Selecione um veículo na tabela.");
                    return;
                }

                DialogResult resposta = MessageBox.Show(
                    "Deseja realmente excluir este veículo?",
                    "Confirmar exclusão",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resposta == DialogResult.Yes)
                {
                    VeiculoDAO dao = new VeiculoDAO();
                    dao.Excluir(idSelecionado);

                    MessageBox.Show("Veículo excluído com sucesso!");

                    CarregarGrade();
                    LimparCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao excluir: " + ex.Message);
            }
        }

        // Clique do botão Limpar
        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        // Função auxiliar para limpar os campos e voltar ao modo de cadastro
        private void LimparCampos()
        {
            idSelecionado = 0;

            txtModelo.Clear();
            txtDiaria.Clear();
            txtEspecifico.Clear();
            cmbTipo.SelectedIndex = 0;

            btnSalvar.Enabled = true;
            btnEditar.Enabled = false;
            btnExcluir.Enabled = false;

            txtModelo.Focus();
        }
    }
}
