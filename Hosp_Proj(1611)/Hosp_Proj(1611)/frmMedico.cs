using DSS_TORRE_161126;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hosp_Proj_1611_
{
    
    public partial class frmMedico : Form

    {
        // Instanciando as classes

        ClsConexao Conexao = new ClsConexao(); 
        StringBuilder CmdSql = new StringBuilder();

        


        public frmMedico()
        {
            InitializeComponent();
            // Adicionando as especialidades médicas ao ComboBox cbbEspecialidade
            cbbEspecialidade.Items.AddRange(new object[] {
        "Pediatria",
        "Cardiologia",
        "Dermatologia",
        "Endocrinologia",
        "Gastroenterologia",
        "Neurologia",
        "Pneumologia",
        "Reumatologia",
        "Psiquiatria",
        "Alergia e Imunologia",
        "Anestesiologia",
        "Angiologia",
        "Genética Médica",
        "Hematologia",
        "Infectologia",
        "Nefrologia",
        "Nutrologia",
        "Oftalmologia",
        "Otorrinolaringologia",
        "Urologia"
    });
        }

        private void txtCRM_TextChanged(object sender, EventArgs e)
        {

        }

        private void LimparCampos() // metodo para limpar os campos
        {
            txtCRM.Clear();
            txtNomeMed.Clear(); 
            txtCelularMed.Clear();
            txtEmailMed.Clear();
            dtpNascMed.Value = DateTime.Now;
            cbbEspecialidade.SelectedIndex = -1;
        }

        // Botão para incluir um novo médico no banco de dados
        private void btnIncluirMed_Click(object sender, EventArgs e)
        {
            string cpf = txtCelularMed.Text.Replace(".", "").Replace("-", "");
            try
            {
                CmdSql.Clear(); // Limpa o conteúdo do StringBuilder antes de construir a nova consulta SQL
                CmdSql.Append("INSERT INTO Medico (crm_Med, nome_Med, espec_Med, fone_Med , email_Med, data_Med ) ");
                CmdSql.Append("VALUES (@crm_Med, @nome_Med, @espec_Med, @fone_Med, @email_Med, @data_Med)");

                Conexao.Cmd.Parameters.Clear(); // Limpa os parâmetros existentes antes de adicionar novos parâmetros
                Conexao.Cmd.Parameters.AddWithValue("@crm_Med", txtCRM.Text);
                Conexao.Cmd.Parameters.AddWithValue("@nome_Med", txtNomeMed.Text);
                Conexao.Cmd.Parameters.AddWithValue("@espec_Med", cbbEspecialidade.Text);
                Conexao.Cmd.Parameters.AddWithValue("@fone_Med", txtCelularMed.Text);
                Conexao.Cmd.Parameters.AddWithValue("@email_Med", txtEmailMed.Text);
                Conexao.Cmd.Parameters.AddWithValue("@data_Med", dtpNascMed.Value.Date);

                Conexao.StrSql = CmdSql.ToString(); // Atribui a consulta SQL construída ao objeto Conexao

                int resultado = Conexao.ExecutarCmd(); // Executa o comando SQL e obtém o número de linhas afetadas

                // Verifica se a inserção foi bem-sucedida para exibir uma mensagem de sucesso e limpar os campos do formulário
                if (resultado > 0)
                {
                    MessageBox.Show("Médico cadastrado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);  
                    LimparCampos();
                }
            }
            catch (Exception ex) // Caso ocorra algum erro durante a execução do comando SQL, exibe uma mensagem de erro
            {
                MessageBox.Show("Erro ao salvar: " + ex.Message);
            }
        }

        private void txtNomeMed_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbbEspecialidade_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        // Botão para excluir um médico do banco de dados
        private void btnExcluirMed_Click(object sender, EventArgs e)
        {

            try
            { // Exibe uma caixa de diálogo de confirmação antes de excluir o médico
                DialogResult confirmacao = MessageBox.Show(
                    "Deseja realmente excluir este Médico?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirmacao == DialogResult.Yes)
                {
                    // Constrói a consulta SQL para excluir o médico com base no CRM fornecido
                    CmdSql.Clear();
                    CmdSql.Append("DELETE FROM Medico WHERE crm_Med = @CRM");

                    Conexao.Cmd.Parameters.Clear();
                    Conexao.Cmd.Parameters.AddWithValue("@CRM", txtCRM.Text); // Adiciona o parâmetro para o CRM do médico a ser excluído

                    Conexao.StrSql = CmdSql.ToString(); // Atribui a consulta SQL construída ao objeto Conexao

                    int resultado = Conexao.ExecutarCmd(); // Executa o comando SQL e obtém o número de linhas afetadas

                    if (resultado > 0)// Verifica se a exclusão foi bem-sucedida para exibir uma mensagem de sucesso e limpar os campos do formulário
                    { 
                        MessageBox.Show("Médico excluído com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LimparCampos();
                    }
                    else
                    { // Caso não haja nenhum médico correspondente ao CRM fornecido, exibe uma mensagem de aviso
                        MessageBox.Show("Médico não encontrado para exclusão.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)// Caso ocorra algum erro durante a execução do comando SQL, exibe uma mensagem de erro
            {
                MessageBox.Show("Erro ao excluir: " + ex.Message);
            }
        }
        // Botão para pesquisar um médico no banco de dados com base no CRM fornecido
        private void btnPesqGeralMed_Click(object sender, EventArgs e)
        {
            MySqlDataReader dr = null;
            try
            {
                //tira os pontos, virgulas e espaços do codigo, deixa o banco padronizado
                string CRM = txtCRM.Text;

                if (string.IsNullOrEmpty(CRM)) return;

                CmdSql.Clear();
                CmdSql.Append("SELECT * FROM Medico WHERE crm_Med = @CRM");

                Conexao.Cmd.Parameters.Clear();
                Conexao.Cmd.Parameters.AddWithValue("@CRM", CRM);

                Conexao.StrSql = CmdSql.ToString();

                dr = Conexao.RetornarDataReader();

                if (dr.Read())
                {
                    // Pegando os valores do DataReader e colocando nos campos
                    txtNomeMed.Text = dr["nome_Med"].ToString();
                    txtCelularMed.Text = dr["fone_Med"].ToString();
                    txtEmailMed.Text = dr["email_Med"].ToString();
                    cbbEspecialidade.Text = dr["espec_Med"].ToString();

                    dtpNascMed.Value = DateTime.Parse(dr["data_Med"].ToString());


                }
                else
                {
                    MessageBox.Show("Médico não localizado!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LimparCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro na pesquisa: " + ex.Message);
            }
            finally // O DataReader SEMPRE será fechado aqui
            {
                if (dr != null && !dr.IsClosed) dr.Close();
            }
        }

        // Botão para alterar os dados de um médico no banco de dados
        private void btnAlterarMed_Click(object sender, EventArgs e)
        {
            string cpf = txtCelularMed.Text.Replace(".", "").Replace("-", "");
            try
            {
               
                Conexao.StrSql = "UPDATE Medico SET nome_Med = @nome_Med, espec_Med = @espec_Med, fone_Med = @fone_Med, email_Med = @email_Med, data_Med = @data_Med WHERE crm_Med = @crm_Med";

                Conexao.Cmd.Parameters.Clear();
                Conexao.Cmd.Parameters.AddWithValue("@crm_Med", txtCRM.Text);
                Conexao.Cmd.Parameters.AddWithValue("@nome_Med", txtNomeMed.Text);
                Conexao.Cmd.Parameters.AddWithValue("@espec_Med", cbbEspecialidade.Text);
                Conexao.Cmd.Parameters.AddWithValue("@fone_Med", txtCelularMed.Text);
                Conexao.Cmd.Parameters.AddWithValue("@email_Med", txtEmailMed.Text);
                Conexao.Cmd.Parameters.AddWithValue("@data_Med", dtpNascMed.Value.Date);

                int Resultado = Conexao.ExecutarCmd();

                MessageBox.Show("Registro alterado com sucesso!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao alterar: " + ex.Message);
            }
        }

        private void frmMedico_Load(object sender, EventArgs e)
        {

        }

        private void frmMedico_Load_1(object sender, EventArgs e)
        {

        }

        private void lblCRM_Click(object sender, EventArgs e)
        {

        }

        private void lblNomeMed_Click(object sender, EventArgs e)
        {

        }

        private void lblEmailMed_Click(object sender, EventArgs e)
        {

        }

        private void dtpNascMed_ValueChanged(object sender, EventArgs e)
        {

        }
    }
    }
    
