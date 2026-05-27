namespace TESTA_STEFANO_esDbFinale.View
{
    partial class FrmLibri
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
            this.dgv = new System.Windows.Forms.DataGridView();
            this.txtCasaEditrice = new System.Windows.Forms.TextBox();
            this.lblCasaEditrice = new System.Windows.Forms.Label();
            this.txtNumeroPagine = new System.Windows.Forms.TextBox();
            this.lblNumeroPagine = new System.Windows.Forms.Label();
            this.txtTitolo = new System.Windows.Forms.TextBox();
            this.lblTitolo = new System.Windows.Forms.Label();
            this.lblDisponibilita = new System.Windows.Forms.Label();
            this.lblGenere = new System.Windows.Forms.Label();
            this.cmbGenere = new System.Windows.Forms.ComboBox();
            this.chkDisponbiile = new System.Windows.Forms.CheckBox();
            this.btnModifica = new System.Windows.Forms.Button();
            this.btnElimina = new System.Windows.Forms.Button();
            this.btnIserisci = new System.Windows.Forms.Button();
            this.lblAutore = new System.Windows.Forms.Label();
            this.txtAutore = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv
            // 
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.AllowUserToResizeColumns = false;
            this.dgv.AllowUserToResizeRows = false;
            this.dgv.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Location = new System.Drawing.Point(3, 11);
            this.dgv.Margin = new System.Windows.Forms.Padding(2);
            this.dgv.Name = "dgv";
            this.dgv.RowHeadersWidth = 51;
            this.dgv.RowTemplate.Height = 24;
            this.dgv.Size = new System.Drawing.Size(414, 291);
            this.dgv.TabIndex = 11;
            this.dgv.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellClick);
            // 
            // txtCasaEditrice
            // 
            this.txtCasaEditrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCasaEditrice.Location = new System.Drawing.Point(455, 176);
            this.txtCasaEditrice.Margin = new System.Windows.Forms.Padding(2);
            this.txtCasaEditrice.Name = "txtCasaEditrice";
            this.txtCasaEditrice.Size = new System.Drawing.Size(186, 26);
            this.txtCasaEditrice.TabIndex = 22;
            // 
            // lblCasaEditrice
            // 
            this.lblCasaEditrice.AutoSize = true;
            this.lblCasaEditrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCasaEditrice.Location = new System.Drawing.Point(455, 154);
            this.lblCasaEditrice.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCasaEditrice.Name = "lblCasaEditrice";
            this.lblCasaEditrice.Size = new System.Drawing.Size(114, 20);
            this.lblCasaEditrice.TabIndex = 21;
            this.lblCasaEditrice.Text = "Casa editrice";
            // 
            // txtNumeroPagine
            // 
            this.txtNumeroPagine.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNumeroPagine.Location = new System.Drawing.Point(455, 85);
            this.txtNumeroPagine.Margin = new System.Windows.Forms.Padding(2);
            this.txtNumeroPagine.Name = "txtNumeroPagine";
            this.txtNumeroPagine.Size = new System.Drawing.Size(186, 26);
            this.txtNumeroPagine.TabIndex = 20;
            // 
            // lblNumeroPagine
            // 
            this.lblNumeroPagine.AutoSize = true;
            this.lblNumeroPagine.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumeroPagine.Location = new System.Drawing.Point(455, 63);
            this.lblNumeroPagine.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNumeroPagine.Name = "lblNumeroPagine";
            this.lblNumeroPagine.Size = new System.Drawing.Size(131, 20);
            this.lblNumeroPagine.TabIndex = 19;
            this.lblNumeroPagine.Text = "Numero Pagine";
            // 
            // txtTitolo
            // 
            this.txtTitolo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTitolo.Location = new System.Drawing.Point(455, 35);
            this.txtTitolo.Margin = new System.Windows.Forms.Padding(2);
            this.txtTitolo.Name = "txtTitolo";
            this.txtTitolo.Size = new System.Drawing.Size(186, 26);
            this.txtTitolo.TabIndex = 18;
            // 
            // lblTitolo
            // 
            this.lblTitolo.AutoSize = true;
            this.lblTitolo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitolo.Location = new System.Drawing.Point(455, 13);
            this.lblTitolo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitolo.Name = "lblTitolo";
            this.lblTitolo.Size = new System.Drawing.Size(53, 20);
            this.lblTitolo.TabIndex = 17;
            this.lblTitolo.Text = "Titolo";
            // 
            // lblDisponibilita
            // 
            this.lblDisponibilita.AutoSize = true;
            this.lblDisponibilita.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDisponibilita.Location = new System.Drawing.Point(455, 123);
            this.lblDisponibilita.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDisponibilita.Name = "lblDisponibilita";
            this.lblDisponibilita.Size = new System.Drawing.Size(107, 20);
            this.lblDisponibilita.TabIndex = 23;
            this.lblDisponibilita.Text = "Disponibilità";
            // 
            // lblGenere
            // 
            this.lblGenere.AutoSize = true;
            this.lblGenere.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGenere.Location = new System.Drawing.Point(455, 214);
            this.lblGenere.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblGenere.Name = "lblGenere";
            this.lblGenere.Size = new System.Drawing.Size(69, 20);
            this.lblGenere.TabIndex = 24;
            this.lblGenere.Text = "Genere";
            // 
            // cmbGenere
            // 
            this.cmbGenere.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.cmbGenere.FormattingEnabled = true;
            this.cmbGenere.Location = new System.Drawing.Point(455, 237);
            this.cmbGenere.Name = "cmbGenere";
            this.cmbGenere.Size = new System.Drawing.Size(186, 28);
            this.cmbGenere.TabIndex = 25;
            // 
            // chkDisponbiile
            // 
            this.chkDisponbiile.AutoSize = true;
            this.chkDisponbiile.Location = new System.Drawing.Point(626, 129);
            this.chkDisponbiile.Name = "chkDisponbiile";
            this.chkDisponbiile.Size = new System.Drawing.Size(15, 14);
            this.chkDisponbiile.TabIndex = 26;
            this.chkDisponbiile.UseVisualStyleBackColor = true;
            // 
            // btnModifica
            // 
            this.btnModifica.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnModifica.Location = new System.Drawing.Point(531, 402);
            this.btnModifica.Margin = new System.Windows.Forms.Padding(2);
            this.btnModifica.Name = "btnModifica";
            this.btnModifica.Size = new System.Drawing.Size(133, 47);
            this.btnModifica.TabIndex = 29;
            this.btnModifica.Text = "Modifica";
            this.btnModifica.UseVisualStyleBackColor = true;
            this.btnModifica.Click += new System.EventHandler(this.btnModifica_Click);
            // 
            // btnElimina
            // 
            this.btnElimina.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnElimina.Location = new System.Drawing.Point(597, 351);
            this.btnElimina.Margin = new System.Windows.Forms.Padding(2);
            this.btnElimina.Name = "btnElimina";
            this.btnElimina.Size = new System.Drawing.Size(133, 47);
            this.btnElimina.TabIndex = 28;
            this.btnElimina.Text = "Elimina";
            this.btnElimina.UseVisualStyleBackColor = true;
            this.btnElimina.Click += new System.EventHandler(this.btnElimina_Click);
            // 
            // btnIserisci
            // 
            this.btnIserisci.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIserisci.Location = new System.Drawing.Point(459, 351);
            this.btnIserisci.Margin = new System.Windows.Forms.Padding(2);
            this.btnIserisci.Name = "btnIserisci";
            this.btnIserisci.Size = new System.Drawing.Size(133, 47);
            this.btnIserisci.TabIndex = 27;
            this.btnIserisci.Text = "Inserisci";
            this.btnIserisci.UseVisualStyleBackColor = true;
            this.btnIserisci.Click += new System.EventHandler(this.btnIserisci_Click);
            // 
            // lblAutore
            // 
            this.lblAutore.AutoSize = true;
            this.lblAutore.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAutore.Location = new System.Drawing.Point(455, 268);
            this.lblAutore.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAutore.Name = "lblAutore";
            this.lblAutore.Size = new System.Drawing.Size(63, 20);
            this.lblAutore.TabIndex = 30;
            this.lblAutore.Text = "Autore";
            // 
            // txtAutore
            // 
            this.txtAutore.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAutore.Location = new System.Drawing.Point(455, 290);
            this.txtAutore.Margin = new System.Windows.Forms.Padding(2);
            this.txtAutore.Name = "txtAutore";
            this.txtAutore.Size = new System.Drawing.Size(186, 26);
            this.txtAutore.TabIndex = 31;
            // 
            // FrmLibri
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(785, 464);
            this.Controls.Add(this.txtAutore);
            this.Controls.Add(this.lblAutore);
            this.Controls.Add(this.btnModifica);
            this.Controls.Add(this.btnElimina);
            this.Controls.Add(this.btnIserisci);
            this.Controls.Add(this.chkDisponbiile);
            this.Controls.Add(this.cmbGenere);
            this.Controls.Add(this.lblGenere);
            this.Controls.Add(this.lblDisponibilita);
            this.Controls.Add(this.txtCasaEditrice);
            this.Controls.Add(this.lblCasaEditrice);
            this.Controls.Add(this.txtNumeroPagine);
            this.Controls.Add(this.lblNumeroPagine);
            this.Controls.Add(this.txtTitolo);
            this.Controls.Add(this.lblTitolo);
            this.Controls.Add(this.dgv);
            this.Name = "FrmLibri";
            this.Text = "FrmLibri";
            this.Load += new System.EventHandler(this.FrmLibri_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.TextBox txtCasaEditrice;
        private System.Windows.Forms.Label lblCasaEditrice;
        private System.Windows.Forms.TextBox txtNumeroPagine;
        private System.Windows.Forms.Label lblNumeroPagine;
        private System.Windows.Forms.TextBox txtTitolo;
        private System.Windows.Forms.Label lblTitolo;
        private System.Windows.Forms.Label lblDisponibilita;
        private System.Windows.Forms.Label lblGenere;
        private System.Windows.Forms.ComboBox cmbGenere;
        private System.Windows.Forms.CheckBox chkDisponbiile;
        private System.Windows.Forms.Button btnModifica;
        private System.Windows.Forms.Button btnElimina;
        private System.Windows.Forms.Button btnIserisci;
        private System.Windows.Forms.Label lblAutore;
        private System.Windows.Forms.TextBox txtAutore;
    }
}