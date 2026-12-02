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
    public partial class frmAtendimento : Form
    {
        ClsConexao connection = new ClsConexao();
        StringBuilder CmdSql = new StringBuilder();
        DataSet DS = new DataSet();
        DataTable DT = new DataTable();
        MySqlDataAdapter DA = new MySqlDataAdapter();
        MySqlDataReader SDR;
        public frmAtendimento()
        {
            InitializeComponent();
        }

        private void btnIncluirAtned_Click(object sender, EventArgs e)
        {

            

        }

        private void frmAtendimento_Load(object sender, EventArgs e)
        {

        }

        private void btnIncluirAtned_Click_1(object sender, EventArgs e)
        {
            if (txtCRM.Text.Trim() == "" || txtCPFPaciente.Text.Trim() == "")
            {
                MessageBox.Show("Preencha todos os campos antes de agendar uma consulta!");
                return;
            }

            try
            {
                connection.Cmd.Parameters.Clear();

                connection.StrSql = "INSERT INTO Consulta" +
                                    "(crm_Med, cpf_Pct, data_Agend, hora_Agend, status_Agend)" +
                                    " VALUES (@crm, @cpf, @data, @hora, @status)";

                connection.Cmd.Parameters.AddWithValue("@crm", txtCRM.Text.Trim());
                connection.Cmd.Parameters.AddWithValue("@cpf", txtCPFPaciente.Text.Trim());
                connection.Cmd.Parameters.AddWithValue("@data", dtpAgend.Value.Date);
                connection.Cmd.Parameters.AddWithValue("@hora", dtpHoraAtend.Value.TimeOfDay);
                connection.Cmd.Parameters.AddWithValue("@status", "Pendente");

                int resultado = connection.ExecutarCmd();

                if (resultado > 0)
                {
                    MessageBox.Show("Consulta agendada com sucesso!");

                    txtCRM.Clear();
                    txtCPFPaciente.Clear();
                    dtpAgend.Value = DateTime.Today;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao agendar uma consulta" + ex.Message);
            }
        }
    }
}
