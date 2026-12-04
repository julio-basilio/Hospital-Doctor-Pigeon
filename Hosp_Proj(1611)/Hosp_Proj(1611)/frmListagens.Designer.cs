namespace Hosp_Proj_1611_
{
    partial class frmListagens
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmListagens));
            this.cbListagem = new System.Windows.Forms.ComboBox();
            this.dtTable = new System.Windows.Forms.DataGridView();
            this.dtpDiaAtend = new System.Windows.Forms.MonthCalendar();
            this.lblAtend = new System.Windows.Forms.Label();
            this.guna2AnimateWindow1 = new Guna.UI2.WinForms.Guna2AnimateWindow(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.pnDate = new System.Windows.Forms.Panel();
            this.lblSelect = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dtTable)).BeginInit();
            this.pnDate.SuspendLayout();
            this.SuspendLayout();
            // 
            // cbListagem
            // 
            this.cbListagem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbListagem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(51)))));
            this.cbListagem.FormattingEnabled = true;
            this.cbListagem.Location = new System.Drawing.Point(43, 70);
            this.cbListagem.Name = "cbListagem";
            this.cbListagem.Size = new System.Drawing.Size(121, 23);
            this.cbListagem.TabIndex = 0;
            this.cbListagem.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // dtTable
            // 
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(51)))));
            this.dtTable.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dtTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtTable.Location = new System.Drawing.Point(43, 117);
            this.dtTable.Name = "dtTable";
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(51)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(51)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.dtTable.RowsDefaultCellStyle = dataGridViewCellStyle2;
            this.dtTable.Size = new System.Drawing.Size(420, 127);
            this.dtTable.TabIndex = 1;
            this.dtTable.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtTable_CellContentClick);
            // 
            // dtpDiaAtend
            // 
            this.dtpDiaAtend.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDiaAtend.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(51)))));
            this.dtpDiaAtend.Location = new System.Drawing.Point(23, 31);
            this.dtpDiaAtend.Name = "dtpDiaAtend";
            this.dtpDiaAtend.TabIndex = 2;
            this.dtpDiaAtend.TitleForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(51)))));
            this.dtpDiaAtend.DateChanged += new System.Windows.Forms.DateRangeEventHandler(this.dtpDiaAtend_DateChanged);
            // 
            // lblAtend
            // 
            this.lblAtend.AutoSize = true;
            this.lblAtend.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAtend.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(51)))));
            this.lblAtend.Location = new System.Drawing.Point(201, 70);
            this.lblAtend.Name = "lblAtend";
            this.lblAtend.Size = new System.Drawing.Size(45, 17);
            this.lblAtend.TabIndex = 3;
            this.lblAtend.Text = "label1";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(51)))));
            this.label1.Location = new System.Drawing.Point(284, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(179, 50);
            this.label1.TabIndex = 4;
            this.label1.Text = "Listagem";
            // 
            // pnDate
            // 
            this.pnDate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(51)))));
            this.pnDate.Controls.Add(this.lblSelect);
            this.pnDate.Controls.Add(this.dtpDiaAtend);
            this.pnDate.Location = new System.Drawing.Point(490, 70);
            this.pnDate.Name = "pnDate";
            this.pnDate.Size = new System.Drawing.Size(272, 202);
            this.pnDate.TabIndex = 5;
            // 
            // lblSelect
            // 
            this.lblSelect.AutoSize = true;
            this.lblSelect.Font = new System.Drawing.Font("Segoe UI Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelect.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.lblSelect.Location = new System.Drawing.Point(80, 9);
            this.lblSelect.Name = "lblSelect";
            this.lblSelect.Size = new System.Drawing.Size(124, 15);
            this.lblSelect.TabIndex = 3;
            this.lblSelect.Text = "Selecione uma data";
            this.lblSelect.Click += new System.EventHandler(this.lblSelect_Click);
            // 
            // frmListagens
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(251)))), ((int)(((byte)(239)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnDate);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblAtend);
            this.Controls.Add(this.dtTable);
            this.Controls.Add(this.cbListagem);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmListagens";
            this.Text = "frmListagens";
            this.Load += new System.EventHandler(this.frmListagens_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtTable)).EndInit();
            this.pnDate.ResumeLayout(false);
            this.pnDate.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbListagem;
        private System.Windows.Forms.DataGridView dtTable;
        private System.Windows.Forms.MonthCalendar dtpDiaAtend;
        private System.Windows.Forms.Label lblAtend;
        private Guna.UI2.WinForms.Guna2AnimateWindow guna2AnimateWindow1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pnDate;
        private System.Windows.Forms.Label lblSelect;
    }
}