namespace Hosp_Proj_1611_
{
    partial class frmMedico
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMedico));
            this.lblCRM = new System.Windows.Forms.Label();
            this.lblNomeMed = new System.Windows.Forms.Label();
            this.lblEspecialidadeMed = new System.Windows.Forms.Label();
            this.lblCelularMed = new System.Windows.Forms.Label();
            this.lblEmailMed = new System.Windows.Forms.Label();
            this.lblNascMed = new System.Windows.Forms.Label();
            this.txtCRM = new System.Windows.Forms.TextBox();
            this.txtEmailMed = new System.Windows.Forms.TextBox();
            this.txtNomeMed = new System.Windows.Forms.TextBox();
            this.dtpNascMed = new System.Windows.Forms.DateTimePicker();
            this.cbbEspecialidade = new System.Windows.Forms.ComboBox();
            this.btnIncluirMed = new System.Windows.Forms.Button();
            this.btnExcluirMed = new System.Windows.Forms.Button();
            this.btnPesqGeralMed = new System.Windows.Forms.Button();
            this.btnAlterarMed = new System.Windows.Forms.Button();
            this.lblMedicoForm = new System.Windows.Forms.Label();
            this.txtCelularMed = new System.Windows.Forms.MaskedTextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblCRM
            // 
            this.lblCRM.AutoSize = true;
            this.lblCRM.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCRM.Location = new System.Drawing.Point(16, 16);
            this.lblCRM.Name = "lblCRM";
            this.lblCRM.Size = new System.Drawing.Size(39, 17);
            this.lblCRM.TabIndex = 0;
            this.lblCRM.Text = "CRM:";
            this.lblCRM.Click += new System.EventHandler(this.lblCRM_Click);
            // 
            // lblNomeMed
            // 
            this.lblNomeMed.AutoSize = true;
            this.lblNomeMed.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNomeMed.Location = new System.Drawing.Point(177, 16);
            this.lblNomeMed.Name = "lblNomeMed";
            this.lblNomeMed.Size = new System.Drawing.Size(47, 17);
            this.lblNomeMed.TabIndex = 1;
            this.lblNomeMed.Text = "Nome:";
            this.lblNomeMed.Click += new System.EventHandler(this.lblNomeMed_Click);
            // 
            // lblEspecialidadeMed
            // 
            this.lblEspecialidadeMed.AutoSize = true;
            this.lblEspecialidadeMed.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEspecialidadeMed.Location = new System.Drawing.Point(16, 64);
            this.lblEspecialidadeMed.Name = "lblEspecialidadeMed";
            this.lblEspecialidadeMed.Size = new System.Drawing.Size(91, 17);
            this.lblEspecialidadeMed.TabIndex = 2;
            this.lblEspecialidadeMed.Text = "Especialidade:";
            // 
            // lblCelularMed
            // 
            this.lblCelularMed.AutoSize = true;
            this.lblCelularMed.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCelularMed.Location = new System.Drawing.Point(16, 160);
            this.lblCelularMed.Name = "lblCelularMed";
            this.lblCelularMed.Size = new System.Drawing.Size(51, 17);
            this.lblCelularMed.TabIndex = 3;
            this.lblCelularMed.Text = "Celular:";
            // 
            // lblEmailMed
            // 
            this.lblEmailMed.AutoSize = true;
            this.lblEmailMed.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmailMed.Location = new System.Drawing.Point(148, 112);
            this.lblEmailMed.Name = "lblEmailMed";
            this.lblEmailMed.Size = new System.Drawing.Size(47, 17);
            this.lblEmailMed.TabIndex = 4;
            this.lblEmailMed.Text = "E-mail:";
            this.lblEmailMed.Click += new System.EventHandler(this.lblEmailMed_Click);
            // 
            // lblNascMed
            // 
            this.lblNascMed.AutoSize = true;
            this.lblNascMed.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNascMed.Location = new System.Drawing.Point(138, 64);
            this.lblNascMed.Name = "lblNascMed";
            this.lblNascMed.Size = new System.Drawing.Size(130, 17);
            this.lblNascMed.TabIndex = 5;
            this.lblNascMed.Text = "Data de Nascimento:";
            // 
            // txtCRM
            // 
            this.txtCRM.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.txtCRM.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCRM.Location = new System.Drawing.Point(15, 36);
            this.txtCRM.Name = "txtCRM";
            this.txtCRM.Size = new System.Drawing.Size(120, 25);
            this.txtCRM.TabIndex = 6;
            this.txtCRM.TextChanged += new System.EventHandler(this.txtCRM_TextChanged);
            // 
            // txtEmailMed
            // 
            this.txtEmailMed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.txtEmailMed.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmailMed.Location = new System.Drawing.Point(69, 132);
            this.txtEmailMed.Name = "txtEmailMed";
            this.txtEmailMed.Size = new System.Drawing.Size(199, 25);
            this.txtEmailMed.TabIndex = 8;
            // 
            // txtNomeMed
            // 
            this.txtNomeMed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.txtNomeMed.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNomeMed.Location = new System.Drawing.Point(141, 36);
            this.txtNomeMed.Name = "txtNomeMed";
            this.txtNomeMed.Size = new System.Drawing.Size(200, 25);
            this.txtNomeMed.TabIndex = 9;
            this.txtNomeMed.TextChanged += new System.EventHandler(this.txtNomeMed_TextChanged);
            // 
            // dtpNascMed
            // 
            this.dtpNascMed.CalendarMonthBackground = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.dtpNascMed.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpNascMed.Location = new System.Drawing.Point(141, 84);
            this.dtpNascMed.Name = "dtpNascMed";
            this.dtpNascMed.Size = new System.Drawing.Size(200, 25);
            this.dtpNascMed.TabIndex = 10;
            this.dtpNascMed.ValueChanged += new System.EventHandler(this.dtpNascMed_ValueChanged);
            // 
            // cbbEspecialidade
            // 
            this.cbbEspecialidade.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.cbbEspecialidade.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbbEspecialidade.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(51)))));
            this.cbbEspecialidade.FormattingEnabled = true;
            this.cbbEspecialidade.Location = new System.Drawing.Point(14, 84);
            this.cbbEspecialidade.Name = "cbbEspecialidade";
            this.cbbEspecialidade.Size = new System.Drawing.Size(121, 25);
            this.cbbEspecialidade.TabIndex = 11;
            this.cbbEspecialidade.SelectedIndexChanged += new System.EventHandler(this.cbbEspecialidade_SelectedIndexChanged);
            // 
            // btnIncluirMed
            // 
            this.btnIncluirMed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(51)))));
            this.btnIncluirMed.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIncluirMed.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.btnIncluirMed.Location = new System.Drawing.Point(502, 312);
            this.btnIncluirMed.Name = "btnIncluirMed";
            this.btnIncluirMed.Size = new System.Drawing.Size(85, 36);
            this.btnIncluirMed.TabIndex = 12;
            this.btnIncluirMed.Text = "Incluir";
            this.btnIncluirMed.UseVisualStyleBackColor = false;
            this.btnIncluirMed.Click += new System.EventHandler(this.btnIncluirMed_Click);
            // 
            // btnExcluirMed
            // 
            this.btnExcluirMed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(57)))), ((int)(((byte)(57)))));
            this.btnExcluirMed.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExcluirMed.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.btnExcluirMed.Location = new System.Drawing.Point(256, 180);
            this.btnExcluirMed.Name = "btnExcluirMed";
            this.btnExcluirMed.Size = new System.Drawing.Size(85, 36);
            this.btnExcluirMed.TabIndex = 13;
            this.btnExcluirMed.Text = "Excluir";
            this.btnExcluirMed.UseVisualStyleBackColor = false;
            this.btnExcluirMed.Click += new System.EventHandler(this.btnExcluirMed_Click);
            // 
            // btnPesqGeralMed
            // 
            this.btnPesqGeralMed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(106)))), ((int)(((byte)(133)))));
            this.btnPesqGeralMed.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPesqGeralMed.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.btnPesqGeralMed.Location = new System.Drawing.Point(236, 312);
            this.btnPesqGeralMed.Name = "btnPesqGeralMed";
            this.btnPesqGeralMed.Size = new System.Drawing.Size(85, 36);
            this.btnPesqGeralMed.TabIndex = 15;
            this.btnPesqGeralMed.Text = "Pesq. Geral";
            this.btnPesqGeralMed.UseVisualStyleBackColor = false;
            this.btnPesqGeralMed.Click += new System.EventHandler(this.btnPesqGeralMed_Click);
            // 
            // btnAlterarMed
            // 
            this.btnAlterarMed.BackColor = System.Drawing.Color.White;
            this.btnAlterarMed.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAlterarMed.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(51)))));
            this.btnAlterarMed.Location = new System.Drawing.Point(327, 312);
            this.btnAlterarMed.Name = "btnAlterarMed";
            this.btnAlterarMed.Size = new System.Drawing.Size(85, 36);
            this.btnAlterarMed.TabIndex = 14;
            this.btnAlterarMed.Text = "Alterar";
            this.btnAlterarMed.UseVisualStyleBackColor = false;
            this.btnAlterarMed.Click += new System.EventHandler(this.btnAlterarMed_Click);
            // 
            // lblMedicoForm
            // 
            this.lblMedicoForm.AutoSize = true;
            this.lblMedicoForm.Font = new System.Drawing.Font("Segoe UI Semibold", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMedicoForm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(51)))));
            this.lblMedicoForm.Location = new System.Drawing.Point(230, 9);
            this.lblMedicoForm.Name = "lblMedicoForm";
            this.lblMedicoForm.Size = new System.Drawing.Size(357, 50);
            this.lblMedicoForm.TabIndex = 16;
            this.lblMedicoForm.Text = "Cadastro de Médico";
            // 
            // txtCelularMed
            // 
            this.txtCelularMed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.txtCelularMed.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCelularMed.Location = new System.Drawing.Point(14, 180);
            this.txtCelularMed.Mask = "(00) 00000-0000";
            this.txtCelularMed.Name = "txtCelularMed";
            this.txtCelularMed.Size = new System.Drawing.Size(93, 25);
            this.txtCelularMed.TabIndex = 17;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.lblCRM);
            this.panel1.Controls.Add(this.txtCelularMed);
            this.panel1.Controls.Add(this.txtCRM);
            this.panel1.Controls.Add(this.lblNomeMed);
            this.panel1.Controls.Add(this.btnExcluirMed);
            this.panel1.Controls.Add(this.txtNomeMed);
            this.panel1.Controls.Add(this.lblEspecialidadeMed);
            this.panel1.Controls.Add(this.txtEmailMed);
            this.panel1.Controls.Add(this.cbbEspecialidade);
            this.panel1.Controls.Add(this.lblEmailMed);
            this.panel1.Controls.Add(this.lblNascMed);
            this.panel1.Controls.Add(this.dtpNascMed);
            this.panel1.Controls.Add(this.lblCelularMed);
            this.panel1.Location = new System.Drawing.Point(239, 73);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(356, 233);
            this.panel1.TabIndex = 18;
            // 
            // frmMedico
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.ClientSize = new System.Drawing.Size(820, 450);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblMedicoForm);
            this.Controls.Add(this.btnPesqGeralMed);
            this.Controls.Add(this.btnAlterarMed);
            this.Controls.Add(this.btnIncluirMed);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmMedico";
            this.Text = " ";
            this.Load += new System.EventHandler(this.frmMedico_Load_1);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCRM;
        private System.Windows.Forms.Label lblNomeMed;
        private System.Windows.Forms.Label lblEspecialidadeMed;
        private System.Windows.Forms.Label lblCelularMed;
        private System.Windows.Forms.Label lblEmailMed;
        private System.Windows.Forms.Label lblNascMed;
        private System.Windows.Forms.TextBox txtCRM;
        private System.Windows.Forms.TextBox txtEmailMed;
        private System.Windows.Forms.TextBox txtNomeMed;
        private System.Windows.Forms.DateTimePicker dtpNascMed;
        private System.Windows.Forms.ComboBox cbbEspecialidade;
        private System.Windows.Forms.Button btnIncluirMed;
        private System.Windows.Forms.Button btnExcluirMed;
        private System.Windows.Forms.Button btnPesqGeralMed;
        private System.Windows.Forms.Button btnAlterarMed;
        private System.Windows.Forms.Label lblMedicoForm;
        private System.Windows.Forms.MaskedTextBox txtCelularMed;
        private System.Windows.Forms.Panel panel1;
    }
}