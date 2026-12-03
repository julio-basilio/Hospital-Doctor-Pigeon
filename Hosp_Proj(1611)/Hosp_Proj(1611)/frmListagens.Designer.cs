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
            this.cbListagem = new System.Windows.Forms.ComboBox();
            this.dtTable = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dtTable)).BeginInit();
            this.SuspendLayout();
            // 
            // cbListagem
            // 
            this.cbListagem.FormattingEnabled = true;
            this.cbListagem.Location = new System.Drawing.Point(43, 70);
            this.cbListagem.Name = "cbListagem";
            this.cbListagem.Size = new System.Drawing.Size(121, 21);
            this.cbListagem.TabIndex = 0;
            this.cbListagem.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // dtTable
            // 
            this.dtTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtTable.Location = new System.Drawing.Point(43, 117);
            this.dtTable.Name = "dtTable";
            this.dtTable.Size = new System.Drawing.Size(420, 127);
            this.dtTable.TabIndex = 1;
            this.dtTable.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtTable_CellContentClick);
            // 
            // frmListagens
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dtTable);
            this.Controls.Add(this.cbListagem);
            this.Name = "frmListagens";
            this.Text = "frmListagens";
            this.Load += new System.EventHandler(this.frmListagens_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtTable)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox cbListagem;
        private System.Windows.Forms.DataGridView dtTable;
    }
}