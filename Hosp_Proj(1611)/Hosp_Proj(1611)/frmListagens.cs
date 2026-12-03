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
            cbListagem.SelectedIndex = 0;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
