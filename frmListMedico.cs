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
    public partial class frmListMedico : Form
    {
        ClsConexao conexao = new ClsConexao();

        public frmListMedico()
        {
            InitializeComponent();
        }

           private void CarregarMedicos()
        {

            conexao.StrSql = @"SELECT
                             crm_Med,
                             nome_Med,
                             fone_Med,
                             espec_Med
                            FROM Medico";

            DataSet DS = conexao.RetornarDataSet();

            dgvMedicos.DataSource = DS.Tables[0];
        }
        private void frmListagens_Load(object sender, EventArgs e)

        {
            CarregarMedicos();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
