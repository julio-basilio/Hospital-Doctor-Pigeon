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
    public partial class frmListagens : Form
    {
        string Op = "";
        ClsConexao conexao = new ClsConexao();
        StringBuilder CmdSql = new StringBuilder();

        public frmListagens()
        {
            InitializeComponent();
            
        }   

        private void frmListagens_Load(object sender, EventArgs e)
        {
            cbListagem.Items.AddRange(new object[] {
        "Medico",
        "Paciente",
        "Agenda"
    });
            cbListagem.SelectedIndex = -1;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbListagem.SelectedItem == null)
                return;

            Op = cbListagem.SelectedItem.ToString();

            // Limpa a consulta anterior
            conexao.StrSql = "";

            switch (Op)
            {
                case "Medico":
                    conexao.StrSql = @"
                SELECT
                    m.nome_Med AS 'Nome',
                    m.crm_Med AS 'CRM',
                    m.fone_Med AS 'Celular',
                    m.espec_Med AS 'Especialidade'
                FROM Medico m";
                    break;

                case "Paciente":
                    conexao.StrSql = @"
                SELECT
                    p.cpf_Pct AS 'CPF',
                    p.nome_Pct AS 'Nome',
                    p.date_Pct AS 'Nascimento',
                    p.genero_Pct AS 'Gênero'
                FROM Paciente p";
                    break;

                case "Agenda":
                    conexao.StrSql = @"
                SELECT
                    c.cod_Consulta AS 'Código',
                    m.nome_Med AS 'Médico',
                    TIMESTAMP(c.data_Agend, c.hora_Agend) AS 'Horário'
                FROM Consulta c
                INNER JOIN Paciente p
                    ON c.cpf_Pct = p.cpf_Pct
                INNER JOIN Medico m
                    ON c.crm_Med = m.crm_Med";
                    break;



                    if (!string.IsNullOrEmpty(conexao.StrSql))
                    {
                        DataSet DS = conexao.RetornarDataSet();

                        dtTable.DataSource = DS.Tables[0];
                    }
            }
        }

        private void dtTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
