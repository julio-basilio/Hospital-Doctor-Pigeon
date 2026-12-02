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
            ((System.ComponentModel.ISupportInitialize)(this.dgvAgendamento)).BeginInit();
            this.SuspendLayout();
            // 
            // txtCRM
            // 
            this.txtCRM.Location = new System.Drawing.Point(160, 292);
            this.txtCRM.Margin = new System.Windows.Forms.Padding(6);
            this.txtCRM.Name = "txtCRM";
            this.txtCRM.Size = new System.Drawing.Size(314, 31);
            this.txtCRM.TabIndex = 8;
            this.txtCRM.TextChanged += new System.EventHandler(this.txtCRM_Leave);
            // 
            // lblCRM
            // 
            this.lblCRM.AutoSize = true;
            this.lblCRM.Location = new System.Drawing.Point(80, 298);
            this.lblCRM.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCRM.Name = "lblCRM";
            this.lblCRM.Size = new System.Drawing.Size(66, 25);
            this.lblCRM.TabIndex = 7;
            this.lblCRM.Text = "CRM:";
            // 
            // txtCPFPaciente
            // 
            this.txtCPFPaciente.Location = new System.Drawing.Point(160, 377);
            this.txtCPFPaciente.Margin = new System.Windows.Forms.Padding(6);
            this.txtCPFPaciente.Name = "txtCPFPaciente";
            this.txtCPFPaciente.Size = new System.Drawing.Size(314, 31);
            this.txtCPFPaciente.TabIndex = 25;
            // 
            // lblCPFmed
            // 
            this.lblCPFmed.AutoSize = true;
            this.lblCPFmed.Location = new System.Drawing.Point(88, 383);
            this.lblCPFmed.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCPFmed.Name = "lblCPFmed";
            this.lblCPFmed.Size = new System.Drawing.Size(60, 25);
            this.lblCPFmed.TabIndex = 24;
            this.lblCPFmed.Text = "CPF:";
            // 
            // lblEspecialidadeMed
            // 
            this.lblEspecialidadeMed.AutoSize = true;
            this.lblEspecialidadeMed.Location = new System.Drawing.Point(520, 298);
            this.lblEspecialidadeMed.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblEspecialidadeMed.Name = "lblEspecialidadeMed";
            this.lblEspecialidadeMed.Size = new System.Drawing.Size(153, 25);
            this.lblEspecialidadeMed.TabIndex = 27;
            this.lblEspecialidadeMed.Text = "Especialidade:";
            // 
            // lblNomeMed
            // 
            this.lblNomeMed.AutoSize = true;
            this.lblNomeMed.Location = new System.Drawing.Point(520, 383);
            this.lblNomeMed.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblNomeMed.Name = "lblNomeMed";
            this.lblNomeMed.Size = new System.Drawing.Size(74, 25);
            this.lblNomeMed.TabIndex = 26;
            this.lblNomeMed.Text = "Nome:";
            // 
            // lblCodAgend
            // 
            this.lblCodAgend.AutoSize = true;
            this.lblCodAgend.Location = new System.Drawing.Point(80, 183);
            this.lblCodAgend.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCodAgend.Name = "lblCodAgend";
            this.lblCodAgend.Size = new System.Drawing.Size(255, 25);
            this.lblCodAgend.TabIndex = 28;
            this.lblCodAgend.Text = "Codigo de Agendamento:";
            // 
            // txtCodAgend
            // 
            this.txtCodAgend.Location = new System.Drawing.Point(346, 177);
            this.txtCodAgend.Margin = new System.Windows.Forms.Padding(6);
            this.txtCodAgend.Name = "txtCodAgend";
            this.txtCodAgend.Size = new System.Drawing.Size(314, 31);
            this.txtCodAgend.TabIndex = 29;
            // 
            // dtpAgend
            // 
            this.dtpAgend.Location = new System.Drawing.Point(292, 563);
            this.dtpAgend.Margin = new System.Windows.Forms.Padding(6);
            this.dtpAgend.Name = "dtpAgend";
            this.dtpAgend.Size = new System.Drawing.Size(396, 31);
            this.dtpAgend.TabIndex = 31;
            // 
            // lblDataAgend
            // 
            this.lblDataAgend.AutoSize = true;
            this.lblDataAgend.Location = new System.Drawing.Point(46, 563);
            this.lblDataAgend.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDataAgend.Name = "lblDataAgend";
            this.lblDataAgend.Size = new System.Drawing.Size(232, 25);
            this.lblDataAgend.TabIndex = 30;
            this.lblDataAgend.Text = "Data de Agendamento:";
            // 
            // dtpHoraAgend
            // 
            this.dtpHoraAgend.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpHoraAgend.Location = new System.Drawing.Point(856, 563);
            this.dtpHoraAgend.Margin = new System.Windows.Forms.Padding(6);
            this.dtpHoraAgend.Name = "dtpHoraAgend";
            this.dtpHoraAgend.Size = new System.Drawing.Size(168, 31);
            this.dtpHoraAgend.TabIndex = 33;
            // 
            // lblHoraAtend
            // 
            this.lblHoraAtend.AutoSize = true;
            this.lblHoraAtend.Location = new System.Drawing.Point(756, 563);
            this.lblHoraAtend.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblHoraAtend.Name = "lblHoraAtend";
            this.lblHoraAtend.Size = new System.Drawing.Size(88, 25);
            this.lblHoraAtend.TabIndex = 32;
            this.lblHoraAtend.Text = "Horário:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(68, 635);
            this.label1.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 25);
            this.label1.TabIndex = 34;
            this.label1.Text = "Status:";
            // 
            // btnPesqGeralAgend
            // 
            this.btnPesqGeralAgend.Location = new System.Drawing.Point(342, 831);
            this.btnPesqGeralAgend.Margin = new System.Windows.Forms.Padding(6);
            this.btnPesqGeralAgend.Name = "btnPesqGeralAgend";
            this.btnPesqGeralAgend.Size = new System.Drawing.Size(184, 70);
            this.btnPesqGeralAgend.TabIndex = 39;
            this.btnPesqGeralAgend.Text = "Pesq. Geral";
            this.btnPesqGeralAgend.UseVisualStyleBackColor = true;
            this.btnPesqGeralAgend.Click += new System.EventHandler(this.btnPesqGeralAgend_Click);
            // 
            // btnPesqIndivAgend
            // 
            this.btnPesqIndivAgend.Location = new System.Drawing.Point(146, 831);
            this.btnPesqIndivAgend.Margin = new System.Windows.Forms.Padding(6);
            this.btnPesqIndivAgend.Name = "btnPesqIndivAgend";
            this.btnPesqIndivAgend.Size = new System.Drawing.Size(184, 70);
            this.btnPesqIndivAgend.TabIndex = 38;
            this.btnPesqIndivAgend.Text = "Pesquisa indiv.";
            this.btnPesqIndivAgend.UseVisualStyleBackColor = true;
            this.btnPesqIndivAgend.Click += new System.EventHandler(this.btnPesqIndivAgend_Click);
            // 
            // btnExcluirAgend
            // 
            this.btnExcluirAgend.Location = new System.Drawing.Point(342, 749);
            this.btnExcluirAgend.Margin = new System.Windows.Forms.Padding(6);
            this.btnExcluirAgend.Name = "btnExcluirAgend";
            this.btnExcluirAgend.Size = new System.Drawing.Size(184, 70);
            this.btnExcluirAgend.TabIndex = 37;
            this.btnExcluirAgend.Text = "Excluir";
            this.btnExcluirAgend.UseVisualStyleBackColor = true;
            this.btnExcluirAgend.Click += new System.EventHandler(this.btnExcluirAgend_Click);
            // 
            // btnIncluirAgend
            // 
            this.btnIncluirAgend.Location = new System.Drawing.Point(146, 749);
            this.btnIncluirAgend.Margin = new System.Windows.Forms.Padding(6);
            this.btnIncluirAgend.Name = "btnIncluirAgend";
            this.btnIncluirAgend.Size = new System.Drawing.Size(184, 70);
            this.btnIncluirAgend.TabIndex = 36;
            this.btnIncluirAgend.Text = "Incluir";
            this.btnIncluirAgend.UseVisualStyleBackColor = true;
            this.btnIncluirAgend.Click += new System.EventHandler(this.btnIncluirAgend_Click);
            // 
            // lblFormAgend
            // 
            this.lblFormAgend.AutoSize = true;
            this.lblFormAgend.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFormAgend.Location = new System.Drawing.Point(588, 48);
            this.lblFormAgend.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblFormAgend.Name = "lblFormAgend";
            this.lblFormAgend.Size = new System.Drawing.Size(325, 55);
            this.lblFormAgend.TabIndex = 40;
            this.lblFormAgend.Text = "Agendamento";
            // 
            // txtStatusAgend
            // 
            this.txtStatusAgend.Location = new System.Drawing.Point(160, 635);
            this.txtStatusAgend.Margin = new System.Windows.Forms.Padding(6);
            this.txtStatusAgend.Name = "txtStatusAgend";
            this.txtStatusAgend.Size = new System.Drawing.Size(218, 31);
            this.txtStatusAgend.TabIndex = 35;
            // 
            // dgvAgendamento
            // 
            this.dgvAgendamento.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAgendamento.Location = new System.Drawing.Point(569, 635);
            this.dgvAgendamento.Name = "dgvAgendamento";
            this.dgvAgendamento.RowHeadersWidth = 82;
            this.dgvAgendamento.RowTemplate.Height = 33;
            this.dgvAgendamento.Size = new System.Drawing.Size(960, 397);
            this.dgvAgendamento.TabIndex = 41;
            // 
            // frmAtendimento
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1600, 1079);
            this.Controls.Add(this.dgvAgendamento);
            this.Controls.Add(this.lblFormAgend);
            this.Controls.Add(this.btnPesqGeralAgend);
            this.Controls.Add(this.btnPesqIndivAgend);
            this.Controls.Add(this.btnExcluirAgend);
            this.Controls.Add(this.btnIncluirAgend);
            this.Controls.Add(this.txtStatusAgend);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dtpHoraAgend);
            this.Controls.Add(this.lblHoraAtend);
            this.Controls.Add(this.dtpAgend);
            this.Controls.Add(this.lblDataAgend);
            this.Controls.Add(this.txtCodAgend);
            this.Controls.Add(this.lblCodAgend);
            this.Controls.Add(this.lblEspecialidadeMed);
            this.Controls.Add(this.lblNomeMed);
            this.Controls.Add(this.txtCPFPaciente);
            this.Controls.Add(this.lblCPFmed);
            this.Controls.Add(this.txtCRM);
            this.Controls.Add(this.lblCRM);
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "frmAtendimento";
            this.Text = "frmAtendimento";
            ((System.ComponentModel.ISupportInitialize)(this.dgvAgendamento)).EndInit();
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
    }
}
