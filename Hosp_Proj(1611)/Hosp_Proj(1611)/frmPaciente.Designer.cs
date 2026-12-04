namespace Hosp_Proj_1611_
{
    partial class frmPaciente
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPaciente));
            this.btnPesqGeralPaciente = new System.Windows.Forms.Button();
            this.btnAlterarPaciente = new System.Windows.Forms.Button();
            this.btnExcluirPaciente = new System.Windows.Forms.Button();
            this.btnIncluirPaciente = new System.Windows.Forms.Button();
            this.lblCPFPaciente = new System.Windows.Forms.Label();
            this.lblNomePaciente = new System.Windows.Forms.Label();
            this.txtNomePaciente = new System.Windows.Forms.TextBox();
            this.lblNascMed = new System.Windows.Forms.Label();
            this.dtpNascPaciente = new System.Windows.Forms.DateTimePicker();
            this.gpbGeneroPaciente = new System.Windows.Forms.GroupBox();
            this.rdbMascPaciente = new System.Windows.Forms.RadioButton();
            this.rdbFemPaciente = new System.Windows.Forms.RadioButton();
            this.lblMedicoForm = new System.Windows.Forms.Label();
            this.dgvFrmPaciente = new System.Windows.Forms.DataGridView();
            this.picFotoPaciente = new System.Windows.Forms.PictureBox();
            this.btnSelecionarFoto = new System.Windows.Forms.Button();
            this.txtCPFpaciente = new System.Windows.Forms.MaskedTextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.gpbGeneroPaciente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFrmPaciente)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFotoPaciente)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnPesqGeralPaciente
            // 
            this.btnPesqGeralPaciente.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(106)))), ((int)(((byte)(133)))));
            this.btnPesqGeralPaciente.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPesqGeralPaciente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.btnPesqGeralPaciente.Location = new System.Drawing.Point(12, 283);
            this.btnPesqGeralPaciente.Name = "btnPesqGeralPaciente";
            this.btnPesqGeralPaciente.Size = new System.Drawing.Size(85, 27);
            this.btnPesqGeralPaciente.TabIndex = 19;
            this.btnPesqGeralPaciente.Text = "Pesq. Geral";
            this.btnPesqGeralPaciente.UseVisualStyleBackColor = false;
            this.btnPesqGeralPaciente.Click += new System.EventHandler(this.btnPesqGeralPaciente_Click);
            // 
            // btnAlterarPaciente
            // 
            this.btnAlterarPaciente.BackColor = System.Drawing.Color.White;
            this.btnAlterarPaciente.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAlterarPaciente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(51)))));
            this.btnAlterarPaciente.Location = new System.Drawing.Point(103, 283);
            this.btnAlterarPaciente.Name = "btnAlterarPaciente";
            this.btnAlterarPaciente.Size = new System.Drawing.Size(85, 27);
            this.btnAlterarPaciente.TabIndex = 18;
            this.btnAlterarPaciente.Text = "Alterar";
            this.btnAlterarPaciente.UseVisualStyleBackColor = false;
            this.btnAlterarPaciente.Click += new System.EventHandler(this.btnAlterarPaciente_Click);
            // 
            // btnExcluirPaciente
            // 
            this.btnExcluirPaciente.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(57)))), ((int)(((byte)(57)))));
            this.btnExcluirPaciente.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExcluirPaciente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.btnExcluirPaciente.Location = new System.Drawing.Point(244, 181);
            this.btnExcluirPaciente.Name = "btnExcluirPaciente";
            this.btnExcluirPaciente.Size = new System.Drawing.Size(85, 27);
            this.btnExcluirPaciente.TabIndex = 17;
            this.btnExcluirPaciente.Text = "Excluir";
            this.btnExcluirPaciente.UseVisualStyleBackColor = false;
            this.btnExcluirPaciente.Click += new System.EventHandler(this.btnExcluirPaciente_Click);
            // 
            // btnIncluirPaciente
            // 
            this.btnIncluirPaciente.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(51)))));
            this.btnIncluirPaciente.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIncluirPaciente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.btnIncluirPaciente.Location = new System.Drawing.Point(256, 283);
            this.btnIncluirPaciente.Name = "btnIncluirPaciente";
            this.btnIncluirPaciente.Size = new System.Drawing.Size(85, 38);
            this.btnIncluirPaciente.TabIndex = 16;
            this.btnIncluirPaciente.Text = "Incluir";
            this.btnIncluirPaciente.UseVisualStyleBackColor = false;
            this.btnIncluirPaciente.Click += new System.EventHandler(this.btnIncluirPaciente_Click);
            // 
            // lblCPFPaciente
            // 
            this.lblCPFPaciente.AutoSize = true;
            this.lblCPFPaciente.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCPFPaciente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(51)))));
            this.lblCPFPaciente.Location = new System.Drawing.Point(77, 47);
            this.lblCPFPaciente.Name = "lblCPFPaciente";
            this.lblCPFPaciente.Size = new System.Drawing.Size(30, 15);
            this.lblCPFPaciente.TabIndex = 20;
            this.lblCPFPaciente.Text = "CPF:";
            this.lblCPFPaciente.Click += new System.EventHandler(this.lblCPFPaciente_Click);
            // 
            // lblNomePaciente
            // 
            this.lblNomePaciente.AutoSize = true;
            this.lblNomePaciente.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNomePaciente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(51)))));
            this.lblNomePaciente.Location = new System.Drawing.Point(69, 18);
            this.lblNomePaciente.Name = "lblNomePaciente";
            this.lblNomePaciente.Size = new System.Drawing.Size(43, 15);
            this.lblNomePaciente.TabIndex = 21;
            this.lblNomePaciente.Text = "Nome:";
            this.lblNomePaciente.Click += new System.EventHandler(this.lblNomePaciente_Click);
            // 
            // txtNomePaciente
            // 
            this.txtNomePaciente.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.txtNomePaciente.Location = new System.Drawing.Point(129, 18);
            this.txtNomePaciente.Name = "txtNomePaciente";
            this.txtNomePaciente.Size = new System.Drawing.Size(200, 20);
            this.txtNomePaciente.TabIndex = 22;
            this.txtNomePaciente.TextChanged += new System.EventHandler(this.txtNomePaciente_TextChanged);
            // 
            // lblNascMed
            // 
            this.lblNascMed.AutoSize = true;
            this.lblNascMed.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNascMed.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(51)))));
            this.lblNascMed.Location = new System.Drawing.Point(7, 85);
            this.lblNascMed.Name = "lblNascMed";
            this.lblNascMed.Size = new System.Drawing.Size(118, 15);
            this.lblNascMed.TabIndex = 24;
            this.lblNascMed.Text = "Data de Nascimento:";
            this.lblNascMed.Click += new System.EventHandler(this.lblNascMed_Click);
            // 
            // dtpNascPaciente
            // 
            this.dtpNascPaciente.CalendarMonthBackground = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.dtpNascPaciente.Location = new System.Drawing.Point(129, 79);
            this.dtpNascPaciente.Name = "dtpNascPaciente";
            this.dtpNascPaciente.Size = new System.Drawing.Size(200, 20);
            this.dtpNascPaciente.TabIndex = 25;
            this.dtpNascPaciente.ValueChanged += new System.EventHandler(this.dtpNascPaciente_ValueChanged);
            // 
            // gpbGeneroPaciente
            // 
            this.gpbGeneroPaciente.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.gpbGeneroPaciente.Controls.Add(this.rdbMascPaciente);
            this.gpbGeneroPaciente.Controls.Add(this.rdbFemPaciente);
            this.gpbGeneroPaciente.Location = new System.Drawing.Point(60, 118);
            this.gpbGeneroPaciente.Name = "gpbGeneroPaciente";
            this.gpbGeneroPaciente.Size = new System.Drawing.Size(241, 57);
            this.gpbGeneroPaciente.TabIndex = 26;
            this.gpbGeneroPaciente.TabStop = false;
            this.gpbGeneroPaciente.Text = "Gênero:";
            // 
            // rdbMascPaciente
            // 
            this.rdbMascPaciente.AutoSize = true;
            this.rdbMascPaciente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(51)))));
            this.rdbMascPaciente.Location = new System.Drawing.Point(134, 30);
            this.rdbMascPaciente.Name = "rdbMascPaciente";
            this.rdbMascPaciente.Size = new System.Drawing.Size(73, 17);
            this.rdbMascPaciente.TabIndex = 1;
            this.rdbMascPaciente.TabStop = true;
            this.rdbMascPaciente.Text = "Masculino";
            this.rdbMascPaciente.UseVisualStyleBackColor = true;
            // 
            // rdbFemPaciente
            // 
            this.rdbFemPaciente.AutoSize = true;
            this.rdbFemPaciente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(51)))));
            this.rdbFemPaciente.Location = new System.Drawing.Point(18, 30);
            this.rdbFemPaciente.Name = "rdbFemPaciente";
            this.rdbFemPaciente.Size = new System.Drawing.Size(67, 17);
            this.rdbFemPaciente.TabIndex = 0;
            this.rdbFemPaciente.TabStop = true;
            this.rdbFemPaciente.Text = "Feminino";
            this.rdbFemPaciente.UseVisualStyleBackColor = true;
            // 
            // lblMedicoForm
            // 
            this.lblMedicoForm.AutoSize = true;
            this.lblMedicoForm.Font = new System.Drawing.Font("Segoe UI", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMedicoForm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(51)))));
            this.lblMedicoForm.Location = new System.Drawing.Point(291, 9);
            this.lblMedicoForm.Name = "lblMedicoForm";
            this.lblMedicoForm.Size = new System.Drawing.Size(160, 47);
            this.lblMedicoForm.TabIndex = 27;
            this.lblMedicoForm.Text = "Paciente";
            // 
            // dgvFrmPaciente
            // 
            this.dgvFrmPaciente.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(51)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(51)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvFrmPaciente.DefaultCellStyle = dataGridViewCellStyle1;
            this.dgvFrmPaciente.Location = new System.Drawing.Point(388, 161);
            this.dgvFrmPaciente.Margin = new System.Windows.Forms.Padding(2);
            this.dgvFrmPaciente.Name = "dgvFrmPaciente";
            this.dgvFrmPaciente.RowHeadersWidth = 51;
            this.dgvFrmPaciente.RowTemplate.Height = 24;
            this.dgvFrmPaciente.Size = new System.Drawing.Size(404, 160);
            this.dgvFrmPaciente.TabIndex = 28;
            // 
            // picFotoPaciente
            // 
            this.picFotoPaciente.Location = new System.Drawing.Point(388, 67);
            this.picFotoPaciente.Margin = new System.Windows.Forms.Padding(2);
            this.picFotoPaciente.Name = "picFotoPaciente";
            this.picFotoPaciente.Size = new System.Drawing.Size(100, 81);
            this.picFotoPaciente.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picFotoPaciente.TabIndex = 29;
            this.picFotoPaciente.TabStop = false;
            this.picFotoPaciente.Click += new System.EventHandler(this.picFotoPaciente_Click);
            // 
            // btnSelecionarFoto
            // 
            this.btnSelecionarFoto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(51)))));
            this.btnSelecionarFoto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.btnSelecionarFoto.Location = new System.Drawing.Point(492, 123);
            this.btnSelecionarFoto.Margin = new System.Windows.Forms.Padding(2);
            this.btnSelecionarFoto.Name = "btnSelecionarFoto";
            this.btnSelecionarFoto.Size = new System.Drawing.Size(104, 26);
            this.btnSelecionarFoto.TabIndex = 30;
            this.btnSelecionarFoto.Text = "Selecionar Foto";
            this.btnSelecionarFoto.UseVisualStyleBackColor = false;
            this.btnSelecionarFoto.Click += new System.EventHandler(this.btnSelecionarFoto_Click_1);
            // 
            // txtCPFpaciente
            // 
            this.txtCPFpaciente.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.txtCPFpaciente.Location = new System.Drawing.Point(129, 44);
            this.txtCPFpaciente.Mask = "000.000.000-00";
            this.txtCPFpaciente.Name = "txtCPFpaciente";
            this.txtCPFpaciente.Size = new System.Drawing.Size(159, 20);
            this.txtCPFpaciente.TabIndex = 31;
            this.txtCPFpaciente.MaskInputRejected += new System.Windows.Forms.MaskInputRejectedEventHandler(this.txtCPFpaciente_MaskInputRejected);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.txtNomePaciente);
            this.panel1.Controls.Add(this.txtCPFpaciente);
            this.panel1.Controls.Add(this.lblCPFPaciente);
            this.panel1.Controls.Add(this.lblNomePaciente);
            this.panel1.Controls.Add(this.lblNascMed);
            this.panel1.Controls.Add(this.gpbGeneroPaciente);
            this.panel1.Controls.Add(this.dtpNascPaciente);
            this.panel1.Controls.Add(this.btnExcluirPaciente);
            this.panel1.Location = new System.Drawing.Point(12, 59);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(349, 218);
            this.panel1.TabIndex = 32;
            // 
            // frmPaciente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnSelecionarFoto);
            this.Controls.Add(this.picFotoPaciente);
            this.Controls.Add(this.dgvFrmPaciente);
            this.Controls.Add(this.lblMedicoForm);
            this.Controls.Add(this.btnPesqGeralPaciente);
            this.Controls.Add(this.btnAlterarPaciente);
            this.Controls.Add(this.btnIncluirPaciente);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmPaciente";
            this.Text = "frmPaciente";
            this.gpbGeneroPaciente.ResumeLayout(false);
            this.gpbGeneroPaciente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFrmPaciente)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFotoPaciente)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnPesqGeralPaciente;
        private System.Windows.Forms.Button btnAlterarPaciente;
        private System.Windows.Forms.Button btnExcluirPaciente;
        private System.Windows.Forms.Button btnIncluirPaciente;
        private System.Windows.Forms.Label lblCPFPaciente;
        private System.Windows.Forms.Label lblNomePaciente;
        private System.Windows.Forms.TextBox txtNomePaciente;
        private System.Windows.Forms.Label lblNascMed;
        private System.Windows.Forms.DateTimePicker dtpNascPaciente;
        private System.Windows.Forms.GroupBox gpbGeneroPaciente;
        private System.Windows.Forms.RadioButton rdbMascPaciente;
        private System.Windows.Forms.RadioButton rdbFemPaciente;
        private System.Windows.Forms.Label lblMedicoForm;
        private System.Windows.Forms.DataGridView dgvFrmPaciente;
        private System.Windows.Forms.PictureBox picFotoPaciente;
        private System.Windows.Forms.Button btnSelecionarFoto;
        private System.Windows.Forms.MaskedTextBox txtCPFpaciente;
        private System.Windows.Forms.Panel panel1;
    }
}