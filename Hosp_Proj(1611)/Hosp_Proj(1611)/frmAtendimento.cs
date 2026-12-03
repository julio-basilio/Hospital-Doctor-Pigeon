using DSS_TORRE_161126;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.Cms;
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
    public partial class frmAtendimento : Form
    {
        ClsConexao Conexao = new ClsConexao();
        StringBuilder CmdSql = new StringBuilder();
        DataSet DS = new DataSet();
        DataTable DT = new DataTable();
        MySqlDataAdapter DA = new MySqlDataAdapter();
        MySqlDataReader SDR;
        public frmAtendimento()
        {
            InitializeComponent();
        }

        private void btnIncluirAgend_Click(object sender, EventArgs e)
        {

            if (txtCRM.Text.Trim() == "" || txtCPFPaciente.Text.Trim() == "")
            {
                MessageBox.Show("Preencha todos os campos antes de agendar uma consulta!");
                return;
            }

            try
            {
                Conexao.Cmd.Parameters.Clear();

                Conexao.StrSql = "INSERT INTO Consulta" +
                                    "(crm_Med, cpf_Pct, data_Agend, hora_Agend, status_Agend)" +
                                    " VALUES (@crm, @cpf, @data, @hora, @status)";

                Conexao.Cmd.Parameters.AddWithValue("@crm", txtCRM.Text.Trim());
                Conexao.Cmd.Parameters.AddWithValue("@cpf", txtCPFPaciente.Text.Trim());
                Conexao.Cmd.Parameters.AddWithValue("@data", dtpAgend.Value.Date);
                Conexao.Cmd.Parameters.AddWithValue("@hora", dtpHoraAgend.Value.TimeOfDay);
                if(txtStatusAgend.Text.Trim() == "")
                {
                    Conexao.Cmd.Parameters.AddWithValue("@status","Pendente");
                }
                else
                {
                    Conexao.Cmd.Parameters.AddWithValue("@status", txtStatusAgend.Text.Trim());
                }
                

                int resultado = Conexao.ExecutarCmd();

                if (resultado > 0)
                {
                    MessageBox.Show("Consulta agendada com sucesso!");

                    txtCRM.Clear();
                    txtCPFPaciente.Clear();
                    dtpAgend.Value = DateTime.Today;
                    dtpHoraAgend.Value = DateTime.Now;
                    txtStatusAgend.Clear();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao agendar uma consulta" + ex.Message);
            }

        }

        private void btnExcluirAgend_Click(object sender, EventArgs e)
        {
            if(txtCodAgend.Text.Trim() == "")
            {
                MessageBox.Show("Digite o código de agendamento da consulta antes de excluí-la!");
                return;
            }

            try
            {
                Conexao.Cmd.Parameters.Clear();

                Conexao.StrSql = "DELETE FROM Consulta WHERE Cod_Consulta = @cod";

                Conexao.Cmd.Parameters.AddWithValue("@cod", txtCodAgend.Text.Trim());

                int resultado = Conexao.ExecutarCmd();

                if (resultado > 0) 
                {
                    MessageBox.Show("Consulta excluída com sucesso!");
                    txtCRM.Clear();
                    txtCPFPaciente.Clear();
                    dtpAgend.Value = DateTime.Today;
                    dtpHoraAgend.Value = DateTime.Now;
                    txtStatusAgend.Clear();
                    txtCodAgend.Clear();
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("Erro ao excluir consulta!" + ex.Message);
            }
        }

        private void btnPesqIndivAgend_Click(object sender, EventArgs e)
        {
            if (txtCodAgend.Text.Trim() == "")
            {
                MessageBox.Show("Digite um CRM antes de fazer uma pesquisa individual!");
                return;
            }

            try
            {
                Conexao.Cmd.Parameters.Clear();
                CmdSql.Remove(0, CmdSql.Length);

                CmdSql.Append("SELECT cod_Consulta, crm_Med, cpf_Pct, data_Agend, hora_Agend, status_Agend FROM Consulta WHERE cod_Consulta = @cod");

                Conexao.StrSql = CmdSql.ToString();

                Conexao.Cmd.Parameters.AddWithValue("@cod", txtCodAgend.Text.Trim());

                DS = Conexao.RetornarDataSet();

                DT = DS.Tables[0];

                dgvAgendamento.DataSource = DT;

                if (DT.Rows.Count == 0)
                {
                    MessageBox.Show("Nenhuma consulta marcada com este código!");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao efetuar a pesquisa individual!" + ex.Message);
            }
        }

        private void btnPesqGeralAgend_Click(object sender, EventArgs e)
        {
            try
            {
                CmdSql.Remove(0, CmdSql.Length);

                CmdSql.Append("SELECT cod_Consulta, crm_Med, cpf_Pct, data_Agend, hora_Agend, status_Agend FROM Consulta");

                Conexao.StrSql = CmdSql.ToString();

                DS = Conexao.RetornarDataSet();

                DT = DS.Tables[0];

                dgvAgendamento.DataSource = DT;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao efetuar a pesquisa geral!" + ex.Message);
            }
        }

        private void txtCRM_Leave(object sender, EventArgs e)
        {
            if (txtCRM.Text == "")
            {
                lblEspecialidadeMed.Text = "Especialidade: ";
                lblNomeMed.Text = "Nome: ";
                return;
            }

            try
            {
                Conexao.Cmd.Parameters.Clear();

                Conexao.StrSql = "SELECT nome_Med, espec_Med FROM Medico WHERE crm_Med = @crm";

                Conexao.Cmd.Parameters.AddWithValue("@crm", txtCRM.Text.Trim());

                SDR = Conexao.RetornarDataReader();

                if (SDR.Read())
                {
                    lblEspecialidadeMed.Text = "Especialidade: " + SDR["espec_Med"].ToString();
                }


            }
            catch(Exception ex)
            {
                MessageBox.Show("Erro ao buscar médico!" + ex.Message);
            }

            finally
            {
                if(SDR != null && !SDR.IsClosed)
                {
                    SDR.Close();
                }
            }
        }

        private void txtCPFPaciente_TextChanged(object sender, EventArgs e)
        {
            if (txtCPFPaciente.Text == "")
            {
                lblEspecialidadeMed.Text = "Especialidade: ";
                lblNomeMed.Text = "Nome: ";
                return;
            }

            try
            {
                Conexao.Cmd.Parameters.Clear();

                Conexao.StrSql = "SELECT nome_Pct FROM Paciente WHERE cpf_Pct = @CPF";

                Conexao.Cmd.Parameters.AddWithValue("@CPF", txtCPFPaciente.Text.Trim());

                SDR = Conexao.RetornarDataReader();

                if (SDR.Read())
                {
                    lblNomeMed.Text = "Nome: " + SDR["nome_Pct"].ToString();
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao buscar Paciente!" + ex.Message);
            }
        }

        private void lblFormAgend_Click(object sender, EventArgs e)
        {

        }
    }
}
