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
        "Agenda",
        "Atendimento"
    });
            cbListagem.SelectedIndex = -1;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Op = cbListagem.SelectedItem.ToString();

            switch (Op)
            {
                case "Medico":
                    { 
                    conexao.StrSql = conexao.StrSql = @"SELECT m.nome_Med AS 'Nome', m.crm_Med AS 'CRM', m.fone_Med AS 'Cel' FROM Medico m";

                    DataSet DS = conexao.RetornarDataSet();
                    dtTable.DataSource = DS.Tables[0];

                    break;
                    }
            }
        }
    }
}
