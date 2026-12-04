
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

// Esse é o form de listagem. Ele mostra os dados de médicos, pacientes, consultas e atendimentos por dia. Ele também permite que o usuário selecione uma opção de listagem e exiba os resultados em um DataGridView ;) - Talvez tenha metodos repetidos, mas é pq eu tive que fazer alguns do zero e acabei duplicando alguns metodos. Mas o form funciona perfeitamente (suponho). 
namespace Hosp_Proj_1611_
{
    public partial class frmListagens : Form
    {
        // Instanciando as classes e variaveis
        string Op = "";
        ClsConexao conexao = new ClsConexao();
        StringBuilder CmdSql = new StringBuilder();

        public frmListagens()
        {
            InitializeComponent(); 
            dtpDiaAtend.Visible = false; // Oculta o DateTimePicker inicialmente
            lblAtend.Text = ""; // Limpa o texto do label de quantidade de atendimentos
            lblSelect.Text = "";
            pnDate.Visible=false;
        }

        private void frmListagens_Load(object sender, EventArgs e)
        {
            // Adiciona as opções ao ComboBox
            cbListagem.Items.AddRange(new object[] {
                "Medico",
                "Paciente",
                "Agenda",
                "Atendimento por Dia",
                "Lista de Médicos por ordem Especialidade"
            });
            cbListagem.SelectedIndex = -1; // Nenhuma opção selecionada inicialmente
        }

        // Metodo para calcular a quantidade de atendimentos no mês selecionado
        private void QtAtendMes(DateTime dataSelecionada)
        {
            try
            {
                // Consulta SQL para contar a quantidade de atendimentos no mês e ano selecionados
                conexao.StrSql = @"
                    SELECT COUNT(*) AS QtAtendMes
                    FROM Consulta
                    WHERE MONTH(data_Agend) = @mes
                    AND YEAR(data_Agend) = @ano
                    AND status_Agend = 'Concluída';"; 

                conexao.Cmd.Parameters.Clear();
                conexao.Cmd.Parameters.AddWithValue("@mes", dataSelecionada.Month);
                conexao.Cmd.Parameters.AddWithValue("@ano", dataSelecionada.Year);

                DataSet DS = conexao.RetornarDataSet();

                // Verifica se o DataSet contém resultados e atualiza o label com a quantidade de atendimentos
                if (DS.Tables.Count > 0 && DS.Tables[0].Rows.Count > 0)
                {
                    int quantidade = Convert.ToInt32(
                        DS.Tables[0].Rows[0]["QtAtendMes"]);

                    lblAtend.Text = $"Quantidade de atendimentos no mês: {quantidade}";

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao calcular atendimentos: " + ex.Message);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Verifica se uma opção foi selecionada no ComboBox
            if (cbListagem.SelectedItem == null)
                return;
            // Obtém a opção selecionada
            Op = cbListagem.SelectedItem.ToString();

            conexao.StrSql = ""; // Limpa a string de consulta SQL antes de definir uma nova consulta

            try
            {
                conexao.Cmd.Parameters.Clear();// Limpa os parâmetros do comando antes de adicionar novos parâmetros

                switch (Op)
                {
                    // Define a consulta SQL com base na opção selecionada
                    case "Medico":
                        conexao.StrSql = @"
                            SELECT
                                m.nome_Med AS 'Nome',
                                m.crm_Med AS 'CRM',
                                m.espec_Med AS 'Especialidade', 
                                m.fone_Med AS 'Celular'
                            FROM Medico m";
                        break;

                    case "Paciente":
                        conexao.StrSql = @"
                            SELECT
                                p.cpf_Pct AS 'CPF',
                                p.nome_Pct AS 'Nome',
                                p.date_Pct AS 'Nascimento',
                                p.foto_Pct AS 'Foto',
                                p.genero_Pct AS 'Gênero'
                            FROM Paciente p";
                        break;

                    case "Agenda":
                        conexao.StrSql = @"
                            SELECT
                                c.cod_Consulta AS 'Código',
                                m.nome_Med AS 'Médico',
                                m.espec_Med AS 'Especialidade',
                                TIMESTAMP(c.data_Agend, c.hora_Agend) AS 'Horário'
                            FROM Consulta c
                            INNER JOIN Paciente p
                                ON c.cpf_Pct = p.cpf_Pct
                            INNER JOIN Medico m
                                ON c.crm_Med = m.crm_Med";
                        break; // Seleciona todas as consultas agendadas, incluindo informações do médico e do paciente

                    case "Atendimento por Dia":
                        string dataFormatada = dtpDiaAtend.SelectionStart.ToString("yyyy-MM-dd");

                        lblSelect.Text = "Selecione uma Data";

                        conexao.StrSql = @"
                            SELECT 
                                c.cod_Consulta AS 'Código',
                                m.nome_Med AS 'Médico',
                                m.espec_Med AS 'Especialidade',
                                TIMESTAMP(c.data_Agend, c.hora_Agend) AS 'Horário'
                            FROM Consulta c
                            INNER JOIN Paciente p
                                ON c.cpf_Pct = p.cpf_Pct
                            INNER JOIN Medico m
                                ON c.crm_Med = m.crm_Med
                            WHERE c.data_Agend = @dataSelecionada;"; 

                        conexao.Cmd.Parameters.AddWithValue("@dataSelecionada", dataFormatada); // Seleciona todas as consultas agendadas para o dia selecionado, incluindo informações do médico e do paciente

                        break;

                    case "Lista de Médicos por ordem Especialidade":
                        conexao.StrSql = @"
                            SELECT
                                m.nome_Med AS 'Nome',
                                m.crm_Med AS 'CRM',
                                m.espec_Med AS 'Especialidade', 
                                m.fone_Med AS 'Celular'
                            FROM Medico m
                            ORDER BY m.espec_Med, m.nome_Med ASC";
                        break; // Seleciona todos os médicos ordenados por especialidade e nome

                }

                if (!string.IsNullOrEmpty(conexao.StrSql)) // se caso a consulta SQL não esteja vazia, executa a consulta e carrega os resultados no DataGridView
                {
                    DataSet DS = conexao.RetornarDataSet();

                    dtTable.DataSource = DS.Tables[0];

                    if (dtTable.Columns["Foto"] != null) // se a coluna "Foto" existir, ajusta a altura das linhas e define o layout da imagem para zoom
                    {
                        dtTable.RowTemplate.Height = 60;

                        // Ajusta a altura de cada linha para 60 pixels
                        foreach (DataGridViewRow row in dtTable.Rows) 
                        {
                            row.Height = 60;
                        }
                        // Define o layout da imagem para zoom, se a coluna "Foto" for do tipo DataGridViewImageColumn
                        if (dtTable.Columns["Foto"] is DataGridViewImageColumn imgCol)
                        {
                            imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                        }
                    }

                    // Se caso for selecionada a opção "Atendimento por Dia", chama o método QtAtendMes para calcular a quantidade de atendimentos no mês selecionado
                    if (Op == "Atendimento por Dia")
                    {
                        QtAtendMes(dtpDiaAtend.SelectionStart);
                    }
                }

                // Define a visibilidade do DateTimePicker com base na opção selecionada
                dtpDiaAtend.Visible = (Op == "Atendimento por Dia");
                
                pnDate.Visible = (Op == "Atendimento por Dia");

                if (Op != "Atendimento por Dia") // Se a opção selecionada não for "Atendimento por Dia", limpa o texto do label de quantidade de atendimentos
                {
                    lblAtend.Text = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar a listagem: " + ex.Message);
            }
        }

        private void dtTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dtpDiaAtend_DateChanged(object sender, DateRangeEventArgs e)
        {
            if (Op == "Atendimento por Dia") // Se a opção selecionada for "Atendimento por Dia", chama o método comboBox1_SelectedIndexChanged para atualizar a listagem com base na nova data selecionada
            {
                comboBox1_SelectedIndexChanged(sender, e);
            }
        }

        private void lblSelect_Click(object sender, EventArgs e)
        {

        }
    }
}
