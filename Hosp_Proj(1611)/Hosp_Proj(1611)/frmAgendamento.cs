using DSS_TORRE_161126;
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
    public partial class frmAgendamento : Form
    {
        int Codigo;

        ClsConexao conexao = new ClsConexao();
        StringBuilder CmdSql = new StringBuilder();
        public frmAgendamento()
        {
            InitializeComponent();
        }


        private void LimparCampos()
        {
            lblResultNomePac.Text= "...";
            lblResultCPFpaciente.Text ="...";
            lblResultNascPaciente.Text = "...";
            txtDescAgend.Clear();



        }

        private void CarregarConsultas()
        {
            conexao.StrSql = @"SELECT 
            c.cod_Agend AS 'Código',
            p.nome_Pct AS 'Paciente',
            m.nome_Med AS 'Médico',
            c.data_Agend AS 'Data',
            c.hora_Agend AS 'Hora',
            p.cpf_Pct AS 'CPF',
            p.date_Pct AS 'Nascimento' 
        FROM Consulta c
        INNER JOIN Paciente p ON c.cpf_Pct = p.cpf_Pct
        INNER JOIN Medico m ON c.crm_Med = m.crm_Med
        WHERE c.status_Agend = 'Pendente';";

            DataSet DS = conexao.RetornarDataSet();

            dgvAtendimento.DataSource = DS.Tables[0];
            dgvAtendimento.Columns["CPF"].Visible = false;
            dgvAtendimento.Columns["Nascimento"].Visible = false;

        }

        private void dgvAtendimento_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow linha = dgvAtendimento.Rows[e.RowIndex];


                
                string CPF = linha.Cells["CPF"].Value.ToString();
                string Paciente = linha.Cells["Paciente"].Value.ToString();
                string nascimento = Convert.ToDateTime(linha.Cells["Nascimento"].Value).ToString("dd/MM/yyyy");
                Codigo = Convert.ToInt32(linha.Cells["Código"].Value);


                lblResultNomePac.Text = Paciente;
                lblResultCPFpaciente.Text = CPF;
                lblResultNascPaciente.Text = nascimento;
            }
        }

        private void frmAgendamento_Load(object sender, EventArgs e)
        {
            CarregarConsultas();
            
        }

        private void btnAtendido_Click(object sender, EventArgs e)
        {


            if (Codigo == 0)
            {
                MessageBox.Show("Selecione uma consulta na tabela primeiro!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                
                conexao.StrSql = "UPDATE Consulta SET desc_Atend = @desc_Atend, status_Agend = 'Concluída' WHERE cod_Agend = @codigo";

                conexao.Cmd.Parameters.Clear();
                conexao.Cmd.Parameters.AddWithValue("@desc_Atend", txtDescAgend.Text);
                conexao.Cmd.Parameters.AddWithValue("@codigo", Codigo);

                int resultado = conexao.ExecutarCmd();

                if (resultado > 0)
                {
                    MessageBox.Show("Consulta feita com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimparCampos();
                    CarregarConsultas();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar: " + ex.Message);
            }
        }



    }
    }

