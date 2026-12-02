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
            this.gpbGeneroPaciente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFrmPaciente)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFotoPaciente)).BeginInit();
            this.SuspendLayout();
            // 
            // btnPesqGeralPaciente
            // 
            this.btnPesqGeralPaciente.Location = new System.Drawing.Point(191, 378);
            this.btnPesqGeralPaciente.Name = "btnPesqGeralPaciente";
            this.btnPesqGeralPaciente.Size = new System.Drawing.Size(85, 27);
            this.btnPesqGeralPaciente.TabIndex = 19;
            this.btnPesqGeralPaciente.Text = "Pesq. Geral";
            this.btnPesqGeralPaciente.UseVisualStyleBackColor = true;
            this.btnPesqGeralPaciente.Click += new System.EventHandler(this.btnPesqGeralPaciente_Click);
            // 
            // btnAlterarPaciente
            // 
            this.btnAlterarPaciente.Location = new System.Drawing.Point(110, 378);
            this.btnAlterarPaciente.Name = "btnAlterarPaciente";
            this.btnAlterarPaciente.Size = new System.Drawing.Size(85, 27);
            this.btnAlterarPaciente.TabIndex = 18;
            this.btnAlterarPaciente.Text = "Alterar";
            this.btnAlterarPaciente.UseVisualStyleBackColor = true;
            this.btnAlterarPaciente.Click += new System.EventHandler(this.btnAlterarPaciente_Click);
            // 
            // btnExcluirPaciente
            // 
            this.btnExcluirPaciente.Location = new System.Drawing.Point(191, 349);
            this.btnExcluirPaciente.Name = "btnExcluirPaciente";
            this.btnExcluirPaciente.Size = new System.Drawing.Size(85, 27);
            this.btnExcluirPaciente.TabIndex = 17;
            this.btnExcluirPaciente.Text = "Excluir";
            this.btnExcluirPaciente.UseVisualStyleBackColor = true;
            this.btnExcluirPaciente.Click += new System.EventHandler(this.btnExcluirPaciente_Click);
            // 
            // btnIncluirPaciente
            // 
            this.btnIncluirPaciente.Location = new System.Drawing.Point(110, 349);
            this.btnIncluirPaciente.Name = "btnIncluirPaciente";
            this.btnIncluirPaciente.Size = new System.Drawing.Size(85, 27);
            this.btnIncluirPaciente.TabIndex = 16;
            this.btnIncluirPaciente.Text = "Incluir";
            this.btnIncluirPaciente.UseVisualStyleBackColor = true;
            this.btnIncluirPaciente.Click += new System.EventHandler(this.btnIncluirPaciente_Click);
            // 
            // lblCPFPaciente
            // 
            this.lblCPFPaciente.AutoSize = true;
            this.lblCPFPaciente.Location = new System.Drawing.Point(93, 140);
            this.lblCPFPaciente.Name = "lblCPFPaciente";
            this.lblCPFPaciente.Size = new System.Drawing.Size(30, 13);
            this.lblCPFPaciente.TabIndex = 20;
            this.lblCPFPaciente.Text = "CPF:";
            // 
            // lblNomePaciente
            // 
            this.lblNomePaciente.AutoSize = true;
            this.lblNomePaciente.Location = new System.Drawing.Point(85, 111);
            this.lblNomePaciente.Name = "lblNomePaciente";
            this.lblNomePaciente.Size = new System.Drawing.Size(38, 13);
            this.lblNomePaciente.TabIndex = 21;
            this.lblNomePaciente.Text = "Nome:";
            // 
            // txtNomePaciente
            // 
            this.txtNomePaciente.Location = new System.Drawing.Point(129, 111);
            this.txtNomePaciente.Name = "txtNomePaciente";
            this.txtNomePaciente.Size = new System.Drawing.Size(200, 20);
            this.txtNomePaciente.TabIndex = 22;
            // 
            // lblNascMed
            // 
            this.lblNascMed.AutoSize = true;
            this.lblNascMed.Location = new System.Drawing.Point(23, 178);
            this.lblNascMed.Name = "lblNascMed";
            this.lblNascMed.Size = new System.Drawing.Size(107, 13);
            this.lblNascMed.TabIndex = 24;
            this.lblNascMed.Text = "Data de Nascimento:";
            // 
            // dtpNascPaciente
            // 
            this.dtpNascPaciente.Location = new System.Drawing.Point(129, 172);
            this.dtpNascPaciente.Name = "dtpNascPaciente";
            this.dtpNascPaciente.Size = new System.Drawing.Size(200, 20);
            this.dtpNascPaciente.TabIndex = 25;
            // 
            // gpbGeneroPaciente
            // 
            this.gpbGeneroPaciente.Controls.Add(this.rdbMascPaciente);
            this.gpbGeneroPaciente.Controls.Add(this.rdbFemPaciente);
            this.gpbGeneroPaciente.Location = new System.Drawing.Point(88, 243);
            this.gpbGeneroPaciente.Name = "gpbGeneroPaciente";
            this.gpbGeneroPaciente.Size = new System.Drawing.Size(241, 57);
            this.gpbGeneroPaciente.TabIndex = 26;
            this.gpbGeneroPaciente.TabStop = false;
            this.gpbGeneroPaciente.Text = "Gênero:";
            // 
            // rdbMascPaciente
            // 
            this.rdbMascPaciente.AutoSize = true;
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
            this.lblMedicoForm.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMedicoForm.Location = new System.Drawing.Point(281, 32);
            this.lblMedicoForm.Name = "lblMedicoForm";
            this.lblMedicoForm.Size = new System.Drawing.Size(107, 29);
            this.lblMedicoForm.TabIndex = 27;
            this.lblMedicoForm.Text = "Paciente";
            // 
            // dgvFrmPaciente
            // 
            this.dgvFrmPaciente.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFrmPaciente.Location = new System.Drawing.Point(388, 161);
            this.dgvFrmPaciente.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvFrmPaciente.Name = "dgvFrmPaciente";
            this.dgvFrmPaciente.RowHeadersWidth = 51;
            this.dgvFrmPaciente.RowTemplate.Height = 24;
            this.dgvFrmPaciente.Size = new System.Drawing.Size(404, 160);
            this.dgvFrmPaciente.TabIndex = 28;
            // 
            // picFotoPaciente
            // 
            this.picFotoPaciente.Location = new System.Drawing.Point(388, 67);
            this.picFotoPaciente.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.picFotoPaciente.Name = "picFotoPaciente";
            this.picFotoPaciente.Size = new System.Drawing.Size(100, 81);
            this.picFotoPaciente.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picFotoPaciente.TabIndex = 29;
            this.picFotoPaciente.TabStop = false;
            this.picFotoPaciente.Click += new System.EventHandler(this.picFotoPaciente_Click);
            // 
            // btnSelecionarFoto
            // 
            this.btnSelecionarFoto.Location = new System.Drawing.Point(492, 130);
            this.btnSelecionarFoto.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnSelecionarFoto.Name = "btnSelecionarFoto";
            this.btnSelecionarFoto.Size = new System.Drawing.Size(104, 19);
            this.btnSelecionarFoto.TabIndex = 30;
            this.btnSelecionarFoto.Text = "Selecionar Foto";
            this.btnSelecionarFoto.UseVisualStyleBackColor = true;
            this.btnSelecionarFoto.Click += new System.EventHandler(this.btnSelecionarFoto_Click_1);
            // 
            // txtCPFpaciente
            // 
            this.txtCPFpaciente.Location = new System.Drawing.Point(129, 137);
            this.txtCPFpaciente.Mask = "000.000.000-00";
            this.txtCPFpaciente.Name = "txtCPFpaciente";
            this.txtCPFpaciente.Size = new System.Drawing.Size(159, 20);
            this.txtCPFpaciente.TabIndex = 31;
            // 
            // frmPaciente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtCPFpaciente);
            this.Controls.Add(this.btnSelecionarFoto);
            this.Controls.Add(this.picFotoPaciente);
            this.Controls.Add(this.dgvFrmPaciente);
            this.Controls.Add(this.lblMedicoForm);
            this.Controls.Add(this.gpbGeneroPaciente);
            this.Controls.Add(this.dtpNascPaciente);
            this.Controls.Add(this.lblNascMed);
            this.Controls.Add(this.txtNomePaciente);
            this.Controls.Add(this.lblNomePaciente);
            this.Controls.Add(this.lblCPFPaciente);
            this.Controls.Add(this.btnPesqGeralPaciente);
            this.Controls.Add(this.btnAlterarPaciente);
            this.Controls.Add(this.btnExcluirPaciente);
            this.Controls.Add(this.btnIncluirPaciente);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmPaciente";
            this.Text = "frmPaciente";
            this.gpbGeneroPaciente.ResumeLayout(false);
            this.gpbGeneroPaciente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFrmPaciente)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFotoPaciente)).EndInit();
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
    }
}