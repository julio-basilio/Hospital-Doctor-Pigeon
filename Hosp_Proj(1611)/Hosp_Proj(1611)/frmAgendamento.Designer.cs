namespace Hosp_Proj_1611_
{
    partial class frmAgendamento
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAgendamento));
            this.lblCodAgendamento = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblFormAgend = new System.Windows.Forms.Label();
            this.lblCPFPaciente = new System.Windows.Forms.Label();
            this.lblResultNomePac = new System.Windows.Forms.Label();
            this.lblResultNascPaciente = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblNascPaciente = new System.Windows.Forms.Label();
            this.lblResultCPFpaciente = new System.Windows.Forms.Label();
            this.picFotoPaciente = new Guna.UI2.WinForms.Guna2PictureBox();
            this.txtDescAgend = new System.Windows.Forms.RichTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dgvAtendimento = new System.Windows.Forms.DataGridView();
            this.btnAtend = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picFotoPaciente)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAtendimento)).BeginInit();
            this.SuspendLayout();
            // 
            // lblCodAgendamento
            // 
            this.lblCodAgendamento.AutoSize = true;
            this.lblCodAgendamento.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCodAgendamento.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(60)))), ((int)(((byte)(59)))));
            this.lblCodAgendamento.Location = new System.Drawing.Point(238, 476);
            this.lblCodAgendamento.Name = "lblCodAgendamento";
            this.lblCodAgendamento.Size = new System.Drawing.Size(144, 17);
            this.lblCodAgendamento.TabIndex = 1;
            this.lblCodAgendamento.Text = "CodAgendamento     /";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(60)))), ((int)(((byte)(59)))));
            this.label1.Location = new System.Drawing.Point(357, 476);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(123, 17);
            this.label1.TabIndex = 2;
            this.label1.Text = "NomePac/Med     /";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(60)))), ((int)(((byte)(59)))));
            this.label2.Location = new System.Drawing.Point(463, 476);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 17);
            this.label2.TabIndex = 3;
            this.label2.Text = "Data/Hora";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(60)))), ((int)(((byte)(59)))));
            this.label3.Location = new System.Drawing.Point(15, 233);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(246, 25);
            this.label3.TabIndex = 28;
            this.label3.Text = "Descrição do Atendimento:";
            // 
            // lblFormAgend
            // 
            this.lblFormAgend.AutoSize = true;
            this.lblFormAgend.Font = new System.Drawing.Font("Segoe UI", 27.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFormAgend.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(60)))), ((int)(((byte)(59)))));
            this.lblFormAgend.Location = new System.Drawing.Point(193, 9);
            this.lblFormAgend.Name = "lblFormAgend";
            this.lblFormAgend.Size = new System.Drawing.Size(476, 50);
            this.lblFormAgend.TabIndex = 41;
            this.lblFormAgend.Text = "Atendimento de Consultas";
            this.lblFormAgend.Click += new System.EventHandler(this.lblFormAgend_Click);
            // 
            // lblCPFPaciente
            // 
            this.lblCPFPaciente.AutoSize = true;
            this.lblCPFPaciente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.lblCPFPaciente.Location = new System.Drawing.Point(113, 75);
            this.lblCPFPaciente.Name = "lblCPFPaciente";
            this.lblCPFPaciente.Size = new System.Drawing.Size(30, 13);
            this.lblCPFPaciente.TabIndex = 25;
            this.lblCPFPaciente.Text = "CPF:";
            // 
            // lblResultNomePac
            // 
            this.lblResultNomePac.AutoSize = true;
            this.lblResultNomePac.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultNomePac.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.lblResultNomePac.Location = new System.Drawing.Point(115, 24);
            this.lblResultNomePac.Name = "lblResultNomePac";
            this.lblResultNomePac.Size = new System.Drawing.Size(28, 30);
            this.lblResultNomePac.TabIndex = 29;
            this.lblResultNomePac.Text = "...";
            // 
            // lblResultNascPaciente
            // 
            this.lblResultNascPaciente.AutoSize = true;
            this.lblResultNascPaciente.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultNascPaciente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.lblResultNascPaciente.Location = new System.Drawing.Point(228, 105);
            this.lblResultNascPaciente.Name = "lblResultNascPaciente";
            this.lblResultNascPaciente.Size = new System.Drawing.Size(17, 17);
            this.lblResultNascPaciente.TabIndex = 31;
            this.lblResultNascPaciente.Text = "...";
            this.lblResultNascPaciente.Click += new System.EventHandler(this.lblResultNascPaciente_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.label5.Location = new System.Drawing.Point(0, 5);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(62, 17);
            this.label5.TabIndex = 44;
            this.label5.Text = "Paciente:";
            // 
            // lblNascPaciente
            // 
            this.lblNascPaciente.AutoSize = true;
            this.lblNascPaciente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.lblNascPaciente.Location = new System.Drawing.Point(115, 109);
            this.lblNascPaciente.Name = "lblNascPaciente";
            this.lblNascPaciente.Size = new System.Drawing.Size(107, 13);
            this.lblNascPaciente.TabIndex = 27;
            this.lblNascPaciente.Text = "Data de Nascimento:";
            // 
            // lblResultCPFpaciente
            // 
            this.lblResultCPFpaciente.AutoSize = true;
            this.lblResultCPFpaciente.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultCPFpaciente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.lblResultCPFpaciente.Location = new System.Drawing.Point(149, 63);
            this.lblResultCPFpaciente.Name = "lblResultCPFpaciente";
            this.lblResultCPFpaciente.Size = new System.Drawing.Size(24, 25);
            this.lblResultCPFpaciente.TabIndex = 45;
            this.lblResultCPFpaciente.Text = "...";
            this.lblResultCPFpaciente.Click += new System.EventHandler(this.lblResultCPFpaciente_Click);
            // 
            // picFotoPaciente
            // 
            this.picFotoPaciente.BorderRadius = 23;
            this.picFotoPaciente.FillColor = System.Drawing.Color.Transparent;
            this.picFotoPaciente.ImageRotate = 0F;
            this.picFotoPaciente.Location = new System.Drawing.Point(3, 25);
            this.picFotoPaciente.Name = "picFotoPaciente";
            this.picFotoPaciente.Size = new System.Drawing.Size(104, 97);
            this.picFotoPaciente.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picFotoPaciente.TabIndex = 47;
            this.picFotoPaciente.TabStop = false;
            // 
            // txtDescAgend
            // 
            this.txtDescAgend.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDescAgend.Location = new System.Drawing.Point(91, 261);
            this.txtDescAgend.Name = "txtDescAgend";
            this.txtDescAgend.Size = new System.Drawing.Size(546, 76);
            this.txtDescAgend.TabIndex = 32;
            this.txtDescAgend.Text = "";
            this.txtDescAgend.TextChanged += new System.EventHandler(this.txtDescAgend_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(60)))), ((int)(((byte)(59)))));
            this.label4.Location = new System.Drawing.Point(234, 428);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(352, 47);
            this.label4.TabIndex = 43;
            this.label4.Text = "Consultas Pendentes ";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(51)))));
            this.panel2.Controls.Add(this.picFotoPaciente);
            this.panel2.Controls.Add(this.lblResultCPFpaciente);
            this.panel2.Controls.Add(this.lblNascPaciente);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.lblResultNascPaciente);
            this.panel2.Controls.Add(this.lblResultNomePac);
            this.panel2.Controls.Add(this.lblCPFPaciente);
            this.panel2.Location = new System.Drawing.Point(20, 77);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(657, 129);
            this.panel2.TabIndex = 50;
            // 
            // dgvAtendimento
            // 
            this.dgvAtendimento.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(51)))), ((int)(((byte)(54)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvAtendimento.DefaultCellStyle = dataGridViewCellStyle1;
            this.dgvAtendimento.Location = new System.Drawing.Point(20, 496);
            this.dgvAtendimento.Name = "dgvAtendimento";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Yellow;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(51)))), ((int)(((byte)(54)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvAtendimento.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvAtendimento.Size = new System.Drawing.Size(748, 87);
            this.dgvAtendimento.TabIndex = 51;
            this.dgvAtendimento.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // btnAtend
            // 
            this.btnAtend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(51)))));
            this.btnAtend.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.btnAtend.Location = new System.Drawing.Point(30, 353);
            this.btnAtend.Name = "btnAtend";
            this.btnAtend.Size = new System.Drawing.Size(97, 51);
            this.btnAtend.TabIndex = 52;
            this.btnAtend.Text = "Marcar como Atendido";
            this.btnAtend.UseVisualStyleBackColor = false;
            this.btnAtend.Click += new System.EventHandler(this.btnAtend_Click);
            // 
            // frmAgendamento
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.ClientSize = new System.Drawing.Size(800, 615);
            this.Controls.Add(this.btnAtend);
            this.Controls.Add(this.dgvAtendimento);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lblFormAgend);
            this.Controls.Add(this.txtDescAgend);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblCodAgendamento);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmAgendamento";
            this.Text = "frmAgendamento";
            this.Load += new System.EventHandler(this.frmAgendamento_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.picFotoPaciente)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAtendimento)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblCodAgendamento;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblFormAgend;
        private Guna.UI2.WinForms.Guna2PictureBox picFotoPaciente;
        private System.Windows.Forms.Label lblResultCPFpaciente;
        private System.Windows.Forms.Label lblNascPaciente;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblResultNascPaciente;
        private System.Windows.Forms.Label lblResultNomePac;
        private System.Windows.Forms.Label lblCPFPaciente;
        private System.Windows.Forms.RichTextBox txtDescAgend;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dgvAtendimento;
        private System.Windows.Forms.Button btnAtend;
    }
}