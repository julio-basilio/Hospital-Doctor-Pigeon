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
using System.IO;

namespace Hosp_Proj_1611_
{
    
    public partial class frmPaciente : Form
    {
        ClsConexao objConexao = new ClsConexao();
        StringBuilder CmdSql = new StringBuilder();
        DataSet DS = new DataSet();
        DataTable DT = new DataTable();
        MySqlDataAdapter DA = new MySqlDataAdapter();
        MySqlDataReader SDR;

        public frmPaciente()
        {
            InitializeComponent();

        }
        byte[] fotoPacienteBytes;

        private void ChamarGrid()
        {
            CmdSql.Remove(0, CmdSql.Length);
            CmdSql.Append("SELECT cpf_Pct, nome_Pct, DATE_FORMAT(date_Pct, '%d/%m/%Y') AS date_Pct, genero_Pct ");
            CmdSql.Append("FROM Paciente");

            objConexao.StrSql = CmdSql.ToString();
            DS = objConexao.RetornarDataSet();
            DT = DS.Tables[0];
            dgvFrmPaciente.DataSource = DT;
        }

        private void LimparCampos()
        {
            txtCPFpaciente.Clear();
            txtNomePaciente.Clear();
            dtpNascPaciente.Value = DateTime.Today;
            rdbFemPaciente.Checked = false;
            rdbMascPaciente.Checked = false;
            fotoPacienteBytes = null;
            picFotoPaciente.Image = null;
        }



        private void btnPesqGeralPaciente_Click(object sender, EventArgs e)
        {
            try
            {
                //limpa o comando anterior
                CmdSql.Remove(0, CmdSql.Length);

                // monta o SELECT
                CmdSql.Append("SELECT cpf_Pct, nome_Pct, DATE_FORMAT(date_Pct, '%d/%m/%Y') AS date_Pct, genero_Pct FROM Paciente");

                // Enviar o comando SQL
                objConexao.StrSql = CmdSql.ToString();

                // Retorna os dados do banco
                DS = objConexao.RetornarDataSet();

                // pega a tabela de dados
                DT = DS.Tables[0];

                // exibe os dados no DataGridView
                dgvFrmPaciente.DataSource = DT;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao pesquisar pacientes: " + ex.Message);
            }
        }

        private void btnAlterarPaciente_Click(object sender, EventArgs e)
        {
            // Verificar se os campos estão preenchidos
            if (txtCPFpaciente.Text.Trim() == "" || txtNomePaciente.Text.Trim() == "")
            {
                MessageBox.Show("Preencher todos os campos, por favor!!");
                return;
            }

            // Verifica o gênero selecionado
            string genero = "";

            if (rdbFemPaciente.Checked)
            {
                genero = "Feminino";
            }
            else if (rdbMascPaciente.Checked)
            {
                genero = "Masculino";
            }
            else
            {
                MessageBox.Show("Selecione o gênero do paciente, por favor!!");
                return;
            }

            try
            {
                // Limpar parâmetros antigos
                objConexao.Cmd.Parameters.Clear();

                // Montar comando SQL
                objConexao.StrSql = "UPDATE Paciente SET " +
                                    "nome_Pct = @nome, " +
                                    "date_Pct = @data, " +
                                    "foto_Pct = @foto, " +
                                    "genero_Pct = @genero " +
                                    "WHERE cpf_Pct = @cpf";

                // Passar os valores para os parâmetros
                objConexao.Cmd.Parameters.AddWithValue("@nome", txtNomePaciente.Text.Trim());
                objConexao.Cmd.Parameters.AddWithValue("@data", dtpNascPaciente.Value.Date);
                objConexao.Cmd.Parameters.AddWithValue("@genero", genero);
                objConexao.Cmd.Parameters.AddWithValue("@cpf", txtCPFpaciente.Text.Trim());
                objConexao.Cmd.Parameters.AddWithValue("@foto", fotoPacienteBytes == null ? (object)DBNull.Value : fotoPacienteBytes);

                // Executar comando
                int resultado = objConexao.ExecutarCmd();

                // Verificar se alterou algum registro
                if (resultado > 0)
                {
                    MessageBox.Show("Dados do paciente alterados com sucesso!!");
                    ChamarGrid();
                    LimparCampos();
                }
                else
                {
                    MessageBox.Show("Paciente não encontrado ou nenhum dado foi alterado.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao alterar paciente: " + ex.Message);
            }
        } // Fechamento do botão 'Alterar

        private void btnIncluirPaciente_Click(object sender, EventArgs e)
        {
            // verificando se tem campos vazios
            if (txtNomePaciente.Text.Trim() == "" || txtCPFpaciente.Text.Trim() == "")
            {
                MessageBox.Show("Preencher todos os campos, por favor!!");
                return;
            }

            // verifica o gênero selecionado
            string genero = "";

            if (rdbFemPaciente.Checked)
            {
                genero = "Feminino";
            }
            else if (rdbMascPaciente.Checked)
            {
                genero = "Masculino";

            }
            else
            {
                MessageBox.Show("Selecione o gênero do paciente, por favor!!");
                return;
            }

            try
            {
                objConexao.Cmd.Parameters.Clear(); // Limpa os parâmetros

                // monta o StringBuilder
                objConexao.StrSql = "INSERT INTO Paciente " +
                                    "(cpf_Pct, nome_Pct, date_Pct, foto_Pct, genero_Pct) " +
                                    "VALUES (@cpf, @nome, @data, @foto, @genero)";

                // atribuição de valores
                objConexao.Cmd.Parameters.AddWithValue("@nome", txtNomePaciente.Text.Trim());
                objConexao.Cmd.Parameters.AddWithValue("@cpf", txtCPFpaciente.Text.Trim());
                objConexao.Cmd.Parameters.AddWithValue("@data", dtpNascPaciente.Value.Date);
                objConexao.Cmd.Parameters.AddWithValue("@genero", genero);
                objConexao.Cmd.Parameters.AddWithValue("@foto", fotoPacienteBytes == null ? (object)DBNull.Value : fotoPacienteBytes);

                objConexao.ExecutarCmd();

                MessageBox.Show("O paciente foi cadastrado!!!");
                LimparCampos();
                

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao cadastrar: " + ex.Message);
            }
        } //Fechamento do botao 'Incluir'

        private void btnExcluirPaciente_Click(object sender, EventArgs e)
        {
            // Verificar se o 'cpf do paciente' foi digitado
            if(txtCPFpaciente.Text.Trim() == "")
            {
                MessageBox.Show("Digite o CPF do paciente que deseja excluir!!");
                return;
            }

            try
            {
                
                objConexao.Cmd.Parameters.Clear(); // Limpar parâmetros antigos

                // Montar comando SQL
                objConexao.StrSql = "DELETE FROM Paciente WHERE cpf_Pct = @cpf";
              
                objConexao.Cmd.Parameters.AddWithValue("@cpf", txtCPFpaciente.Text.Trim()); // Passando o valor do CPF
                int resultado = objConexao.ExecutarCmd(); //Executando o comando


                // Verificando se houve o registro da exclusão
                if (resultado > 0)
                {
                    MessageBox.Show("Paciente excluído com êxito!!");

                    LimparCampos();
                    
                }

                else
                {
                    MessageBox.Show("Paciente não encontrado...");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao tentar excluir o paciente" + ex.Message);
            }


        }  //Fechamento do botao 'Excluir'

        private void btnSelecionarFoto_Click(object sender, EventArgs e)
        {
            
        }

        private void picFotoPaciente_Click(object sender, EventArgs e)
        {
            picFotoPaciente.ErrorImage = null;
        }

        private void btnSelecionarFoto_Click_1(object sender, EventArgs e)
        {
            OpenFileDialog OFD = new OpenFileDialog();

            OFD.Filter = "Imagens|*.jpg;*.jpeg;*.png;*.bmp";

            if (OFD.ShowDialog() == DialogResult.OK)
            {
                fotoPacienteBytes = File.ReadAllBytes(OFD.FileName);

                MemoryStream MS = new MemoryStream(fotoPacienteBytes);

                picFotoPaciente.Image = Image.FromStream(MS);
            }
        }

        private void txtNomePaciente_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCPFpaciente_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void dtpNascPaciente_ValueChanged(object sender, EventArgs e)
        {

        }

        private void lblNascMed_Click(object sender, EventArgs e)
        {

        }

        private void lblCPFPaciente_Click(object sender, EventArgs e)
        {

        }

        private void lblNomePaciente_Click(object sender, EventArgs e)
        {

        }
    }
}

