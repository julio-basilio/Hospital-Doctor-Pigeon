namespace Hosp_Proj_1611_
{
    partial class frmAtendimento
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAtendimento));
            this.txtCRM = new System.Windows.Forms.TextBox();
            this.lblCRM = new System.Windows.Forms.Label();
            this.txtCPFPaciente = new System.Windows.Forms.TextBox();
            this.lblCPFmed = new System.Windows.Forms.Label();
            this.lblEspecialidadeMed = new System.Windows.Forms.Label();
            this.lblNomeMed = new System.Windows.Forms.Label();
            this.lblCodAgend = new System.Windows.Forms.Label();
            this.txtCodAgend = new System.Windows.Forms.TextBox();
            this.dtpAgend = new System.Windows.Forms.DateTimePicker();
            this.lblDataAgend = new System.Windows.Forms.Label();
            this.dtpHoraAgend = new System.Windows.Forms.DateTimePicker();
            this.lblHoraAtend = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnPesqGeralAgend = new System.Windows.Forms.Button();
            this.btnPesqIndivAgend = new System.Windows.Forms.Button();
            this.btnExcluirAgend = new System.Windows.Forms.Button();
            this.btnIncluirAgend = new System.Windows.Forms.Button();
            this.lblFormAgend = new System.Windows.Forms.Label();
            this.txtStatusAgend = new System.Windows.Forms.TextBox();
            this.dgvAgendamento = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAgendamento)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtCRM
            // 
            this.txtCRM.Location = new System.Drawing.Point(65, 63);
            this.txtCRM.Name = "txtCRM";
            this.txtCRM.Size = new System.Drawing.Size(159, 20);
            this.txtCRM.TabIndex = 8;
            this.txtCRM.TextChanged += new System.EventHandler(this.txtCRM_Leave);
            // 
            // lblCRM
            // 
            this.lblCRM.AutoSize = true;
            this.lblCRM.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCRM.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.lblCRM.Location = new System.Drawing.Point(25, 66);
            this.lblCRM.Name = "lblCRM";
            this.lblCRM.Size = new System.Drawing.Size(34, 13);
            this.lblCRM.TabIndex = 7;
            this.lblCRM.Text = "CRM:";
            // 
            // txtCPFPaciente
            // 
            this.txtCPFPaciente.Location = new System.Drawing.Point(65, 107);
            this.txtCPFPaciente.Name = "txtCPFPaciente";
            this.txtCPFPaciente.Size = new System.Drawing.Size(159, 20);
            this.txtCPFPaciente.TabIndex = 25;
            this.txtCPFPaciente.TextChanged += new System.EventHandler(this.txtCPFPaciente_TextChanged);
            // 
            // lblCPFmed
            // 
            this.lblCPFmed.AutoSize = true;
            this.lblCPFmed.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCPFmed.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.lblCPFmed.Location = new System.Drawing.Point(29, 110);
            this.lblCPFmed.Name = "lblCPFmed";
            this.lblCPFmed.Size = new System.Drawing.Size(29, 13);
            this.lblCPFmed.TabIndex = 24;
            this.lblCPFmed.Text = "CPF:";
            // 
            // lblEspecialidadeMed
            // 
            this.lblEspecialidadeMed.AutoSize = true;
            this.lblEspecialidadeMed.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEspecialidadeMed.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.lblEspecialidadeMed.Location = new System.Drawing.Point(245, 66);
            this.lblEspecialidadeMed.Name = "lblEspecialidadeMed";
            this.lblEspecialidadeMed.Size = new System.Drawing.Size(80, 13);
            this.lblEspecialidadeMed.TabIndex = 27;
            this.lblEspecialidadeMed.Text = "Especialidade:";
            // 
            // lblNomeMed
            // 
            this.lblNomeMed.AutoSize = true;
            this.lblNomeMed.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNomeMed.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.lblNomeMed.Location = new System.Drawing.Point(245, 110);
            this.lblNomeMed.Name = "lblNomeMed";
            this.lblNomeMed.Size = new System.Drawing.Size(40, 13);
            this.lblNomeMed.TabIndex = 26;
            this.lblNomeMed.Text = "Nome:";
            // 
            // lblCodAgend
            // 
            this.lblCodAgend.AutoSize = true;
            this.lblCodAgend.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCodAgend.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.lblCodAgend.Location = new System.Drawing.Point(25, 10);
            this.lblCodAgend.Name = "lblCodAgend";
            this.lblCodAgend.Size = new System.Drawing.Size(140, 13);
            this.lblCodAgend.TabIndex = 28;
            this.lblCodAgend.Text = "Codigo de Agendamento:";
            // 
            // txtCodAgend
            // 
            this.txtCodAgend.Location = new System.Drawing.Point(158, 7);
            this.txtCodAgend.Name = "txtCodAgend";
            this.txtCodAgend.Size = new System.Drawing.Size(159, 20);
            this.txtCodAgend.TabIndex = 29;
            // 
            // dtpAgend
            // 
            this.dtpAgend.CalendarMonthBackground = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.dtpAgend.Location = new System.Drawing.Point(158, 10);
            this.dtpAgend.Name = "dtpAgend";
            this.dtpAgend.Size = new System.Drawing.Size(216, 20);
            this.dtpAgend.TabIndex = 31;
            // 
            // lblDataAgend
            // 
            this.lblDataAgend.AutoSize = true;
            this.lblDataAgend.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDataAgend.Location = new System.Drawing.Point(25, 10);
            this.lblDataAgend.Name = "lblDataAgend";
            this.lblDataAgend.Size = new System.Drawing.Size(126, 13);
            this.lblDataAgend.TabIndex = 30;
            this.lblDataAgend.Text = "Data de Agendamento:";
            // 
            // dtpHoraAgend
            // 
            this.dtpHoraAgend.CalendarMonthBackground = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.dtpHoraAgend.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpHoraAgend.Location = new System.Drawing.Point(430, 10);
            this.dtpHoraAgend.Name = "dtpHoraAgend";
            this.dtpHoraAgend.Size = new System.Drawing.Size(86, 20);
            this.dtpHoraAgend.TabIndex = 33;
            // 
            // lblHoraAtend
            // 
            this.lblHoraAtend.AutoSize = true;
            this.lblHoraAtend.Location = new System.Drawing.Point(380, 10);
            this.lblHoraAtend.Name = "lblHoraAtend";
            this.lblHoraAtend.Size = new System.Drawing.Size(44, 13);
            this.lblHoraAtend.TabIndex = 32;
            this.lblHoraAtend.Text = "Horário:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(25, 45);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(42, 13);
            this.label1.TabIndex = 34;
            this.label1.Text = "Status:";
            // 
            // btnPesqGeralAgend
            // 
            this.btnPesqGeralAgend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(106)))), ((int)(((byte)(133)))));
            this.btnPesqGeralAgend.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.btnPesqGeralAgend.Location = new System.Drawing.Point(297, 389);
            this.btnPesqGeralAgend.Name = "btnPesqGeralAgend";
            this.btnPesqGeralAgend.Size = new System.Drawing.Size(92, 36);
            this.btnPesqGeralAgend.TabIndex = 39;
            this.btnPesqGeralAgend.Text = "Pesq. Geral";
            this.btnPesqGeralAgend.UseVisualStyleBackColor = false;
            this.btnPesqGeralAgend.Click += new System.EventHandler(this.btnPesqGeralAgend_Click);
            // 
            // btnPesqIndivAgend
            // 
            this.btnPesqIndivAgend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(106)))), ((int)(((byte)(133)))));
            this.btnPesqIndivAgend.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.btnPesqIndivAgend.Location = new System.Drawing.Point(199, 389);
            this.btnPesqIndivAgend.Name = "btnPesqIndivAgend";
            this.btnPesqIndivAgend.Size = new System.Drawing.Size(92, 36);
            this.btnPesqIndivAgend.TabIndex = 38;
            this.btnPesqIndivAgend.Text = "Pesquisa indiv.";
            this.btnPesqIndivAgend.UseVisualStyleBackColor = false;
            this.btnPesqIndivAgend.Click += new System.EventHandler(this.btnPesqIndivAgend_Click);
            // 
            // btnExcluirAgend
            // 
            this.btnExcluirAgend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(57)))), ((int)(((byte)(57)))));
            this.btnExcluirAgend.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.btnExcluirAgend.Location = new System.Drawing.Point(28, 101);
            this.btnExcluirAgend.Name = "btnExcluirAgend";
            this.btnExcluirAgend.Size = new System.Drawing.Size(92, 36);
            this.btnExcluirAgend.TabIndex = 37;
            this.btnExcluirAgend.Text = "Excluir";
            this.btnExcluirAgend.UseVisualStyleBackColor = false;
            this.btnExcluirAgend.Click += new System.EventHandler(this.btnExcluirAgend_Click);
            // 
            // btnIncluirAgend
            // 
            this.btnIncluirAgend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(51)))));
            this.btnIncluirAgend.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.btnIncluirAgend.Location = new System.Drawing.Point(101, 389);
            this.btnIncluirAgend.Name = "btnIncluirAgend";
            this.btnIncluirAgend.Size = new System.Drawing.Size(92, 36);
            this.btnIncluirAgend.TabIndex = 36;
            this.btnIncluirAgend.Text = "Incluir";
            this.btnIncluirAgend.UseVisualStyleBackColor = false;
            this.btnIncluirAgend.Click += new System.EventHandler(this.btnIncluirAgend_Click);
            // 
            // lblFormAgend
            // 
            this.lblFormAgend.AutoSize = true;
            this.lblFormAgend.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFormAgend.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(51)))));
            this.lblFormAgend.Location = new System.Drawing.Point(241, 22);
            this.lblFormAgend.Name = "lblFormAgend";
            this.lblFormAgend.Size = new System.Drawing.Size(329, 37);
            this.lblFormAgend.TabIndex = 40;
            this.lblFormAgend.Text = "Dados do Agendamento";
            this.lblFormAgend.Click += new System.EventHandler(this.lblFormAgend_Click);
            // 
            // txtStatusAgend
            // 
            this.txtStatusAgend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.txtStatusAgend.Location = new System.Drawing.Point(71, 42);
            this.txtStatusAgend.Name = "txtStatusAgend";
            this.txtStatusAgend.Size = new System.Drawing.Size(111, 20);
            this.txtStatusAgend.TabIndex = 35;
            // 
            // dgvAgendamento
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(51)))), ((int)(((byte)(54)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvAgendamento.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvAgendamento.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAgendamento.Location = new System.Drawing.Point(242, 35);
            this.dgvAgendamento.Margin = new System.Windows.Forms.Padding(2);
            this.dgvAgendamento.Name = "dgvAgendamento";
            this.dgvAgendamento.RowHeadersWidth = 82;
            this.dgvAgendamento.RowTemplate.Height = 33;
            this.dgvAgendamento.Size = new System.Drawing.Size(365, 102);
            this.dgvAgendamento.TabIndex = 41;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(51)))));
            this.panel1.Controls.Add(this.txtCodAgend);
            this.panel1.Controls.Add(this.lblCRM);
            this.panel1.Controls.Add(this.txtCRM);
            this.panel1.Controls.Add(this.lblCPFmed);
            this.panel1.Controls.Add(this.txtCPFPaciente);
            this.panel1.Controls.Add(this.lblNomeMed);
            this.panel1.Controls.Add(this.lblEspecialidadeMed);
            this.panel1.Controls.Add(this.lblCodAgend);
            this.panel1.Location = new System.Drawing.Point(98, 85);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(547, 141);
            this.panel1.TabIndex = 42;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.dgvAgendamento);
            this.panel2.Controls.Add(this.lblDataAgend);
            this.panel2.Controls.Add(this.dtpAgend);
            this.panel2.Controls.Add(this.lblHoraAtend);
            this.panel2.Controls.Add(this.dtpHoraAgend);
            this.panel2.Controls.Add(this.btnExcluirAgend);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.txtStatusAgend);
            this.panel2.Location = new System.Drawing.Point(98, 233);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(619, 150);
            this.panel2.TabIndex = 43;
            // 
            // frmAtendimento
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.ClientSize = new System.Drawing.Size(732, 476);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblFormAgend);
            this.Controls.Add(this.btnPesqGeralAgend);
            this.Controls.Add(this.btnPesqIndivAgend);
            this.Controls.Add(this.btnIncluirAgend);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmAtendimento";
            this.Text = "frmAtendimento";
            ((System.ComponentModel.ISupportInitialize)(this.dgvAgendamento)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtCRM;
        private System.Windows.Forms.Label lblCRM;
        private System.Windows.Forms.TextBox txtCPFPaciente;
        private System.Windows.Forms.Label lblCPFmed;
        private System.Windows.Forms.Label lblEspecialidadeMed;
        private System.Windows.Forms.Label lblNomeMed;
        private System.Windows.Forms.Label lblCodAgend;
        private System.Windows.Forms.TextBox txtCodAgend;
        private System.Windows.Forms.DateTimePicker dtpAgend;
        private System.Windows.Forms.Label lblDataAgend;
        private System.Windows.Forms.DateTimePicker dtpHoraAgend;
        private System.Windows.Forms.Label lblHoraAtend;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnPesqGeralAgend;
        private System.Windows.Forms.Button btnPesqIndivAgend;
        private System.Windows.Forms.Button btnExcluirAgend;
        private System.Windows.Forms.Button btnIncluirAgend;
        private System.Windows.Forms.Label lblFormAgend;
        private System.Windows.Forms.TextBox txtStatusAgend;
        private System.Windows.Forms.DataGridView dgvAgendamento;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
    }
}
