using DSS_TORRE_161126;
using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hosp_Proj_1611_
{
    public partial class frmAgendamento : Form
    {
        // Se casoo houver algum metodo com 0 de referência é pq houvev um erro que acabou duplicando alguns metodos e tive que fazer alguns do zero.
        // Se caso o design dele não carregar, tem que excluir a linha que aparece no erro, é bem provável que o erro seja por causa do Guna2 Panel, não sei o motivo, mas é só excluir a linha que o design volta a funcionar. :) 

        int Codigo; // Variavel para armazenar o código da consulta selecionada
        // Instancian do as classes
        ClsConexao conexao = new ClsConexao(); 
        StringBuilder CmdSql = new StringBuilder();
        public frmAgendamento()
        {
            InitializeComponent();
        }


        private void LimparCampos() // Metodo só para limpar os campos :|
        {
            lblResultNomePac.Text = "...";
            lblResultCPFpaciente.Text = "...";
            lblResultNascPaciente.Text = "...";
            txtDescAgend.Text = "";

            picFotoPaciente.Image = null;

        }

        private void CarregarConsultas() // Metodo para carregar as consultas pendentes no DataGridView
        {
            conexao.StrSql = @"SELECT 
                c.cod_Consulta AS 'Código',
                p.nome_Pct AS 'Paciente',
                m.nome_Med AS 'Médico',
                c.data_Agend AS 'Data',
                c.hora_Agend AS 'Hora',
                p.cpf_Pct AS 'CPF',
                p.date_Pct AS 'Nascimento',
                p.foto_Pct AS 'Foto'
            FROM Consulta c
            INNER JOIN Paciente p ON c.cpf_Pct = p.cpf_Pct
            INNER JOIN Medico m ON c.crm_Med = m.crm_Med
            WHERE c.status_Agend = 'Pendente';";

            DataSet DS = conexao.RetornarDataSet();

            dgvAtendimento.DataSource = DS.Tables[0];
            dgvAtendimento.Columns["CPF"].Visible = false;
            dgvAtendimento.Columns["Nascimento"].Visible = false;
            dgvAtendimento.Columns["Foto"].Visible = false;

        }

        private void dgvAtendimento_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void frmAgendamento_Load(object sender, EventArgs e)
        {
            CarregarConsultas();

        }

       

        private void frmAgendamento_Load_1(object sender, EventArgs e)
        {
            CarregarConsultas();
        }

        private void lblFormAgend_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void lblResultCPFpaciente_Click(object sender, EventArgs e)
        {

        }

        private void lblResultNascPaciente_Click(object sender, EventArgs e)
        {

        }



        private void txtDescAgend_TextChanged(object sender, EventArgs e)
        {

        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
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


                // Exibir a foto do paciente
                if (linha.Cells["Foto"].Value != DBNull.Value)
                {
                    byte[] fotoBytes = (byte[])linha.Cells["Foto"].Value;
                    // Exibir a foto no PictureBox
                    using (MemoryStream ms = new MemoryStream(fotoBytes))
                    {
                        picFotoPaciente.Image = Image.FromStream(ms);
                    }
                }
                else
                {
                    picFotoPaciente.Image = null;
                }
            }
        }

        private void btnAtend_Click(object sender, EventArgs e)
        {
            if (Codigo == 0)
            {
                MessageBox.Show("Selecione uma consulta na tabela primeiro!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDescAgend.Text))
            {
                MessageBox.Show("Digite a descrição do atendimento!");
                return;
            }
            else
            {

                try
                {

                    conexao.StrSql = @"UPDATE Consulta 
                    SET desc_Atend = @desc_Atend, 
                        status_Agend = 'Concluída' 
                    WHERE cod_Consulta = @codigo";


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
}
    

