namespace TESTA_STEFANO_esDbFinale.View
{
    partial class FrmRestituzioni
    {
        /// <summary>
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Pulire le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, falsi altrimenti.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione Windows Form

        /// <summary>
        /// Metodo necessario per il supporto della finestra di progettazione. Non modificare
        /// il contenuto del metodo con l'editor di codice.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblIdLettore = new System.Windows.Forms.Label();
            this.txtIdLettore = new System.Windows.Forms.TextBox();
            this.lblCognome = new System.Windows.Forms.Label();
            this.txtCognomeLettore = new System.Windows.Forms.TextBox();
            this.lblNome = new System.Windows.Forms.Label();
            this.txtNomeLettore = new System.Windows.Forms.TextBox();
            this.btnCercaPrestiti = new System.Windows.Forms.Button();
            this.btnAnnullaFiltro = new System.Windows.Forms.Button();
            this.grpRicercaLettore = new System.Windows.Forms.GroupBox();
            this.dgvPrestitiAttivi = new System.Windows.Forms.DataGridView();
            this.btnRestituisciLibro = new System.Windows.Forms.Button();
            this.lblTitoloFinestra = new System.Windows.Forms.Label();
            this.grpRicercaLettore.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrestitiAttivi)).BeginInit();
            this.SuspendLayout();
            // 
            // lblIdLettore
            // 
            this.lblIdLettore.AutoSize = true;
            this.lblIdLettore.Location = new System.Drawing.Point(15, 25);
            this.lblIdLettore.Name = "lblIdLettore";
            this.lblIdLettore.Size = new System.Drawing.Size(61, 15);
            this.lblIdLettore.TabIndex = 0;
            this.lblIdLettore.Text = "ID Lettore:";
            // 
            // txtIdLettore
            // 
            this.txtIdLettore.Location = new System.Drawing.Point(18, 45);
            this.txtIdLettore.Name = "txtIdLettore";
            this.txtIdLettore.Size = new System.Drawing.Size(80, 23);
            this.txtIdLettore.TabIndex = 1;
            // 
            // lblCognome
            // 
            this.lblCognome.AutoSize = true;
            this.lblCognome.Location = new System.Drawing.Point(120, 25);
            this.lblCognome.Name = "lblCognome";
            this.lblCognome.Size = new System.Drawing.Size(63, 15);
            this.lblCognome.TabIndex = 2;
            this.lblCognome.Text = "Cognome:";
            // 
            // txtCognomeLettore
            // 
            this.txtCognomeLettore.Location = new System.Drawing.Point(123, 45);
            this.txtCognomeLettore.Name = "txtCognomeLettore";
            this.txtCognomeLettore.Size = new System.Drawing.Size(160, 23);
            this.txtCognomeLettore.TabIndex = 3;
            // 
            // lblNome
            // 
            this.lblNome.AutoSize = true;
            this.lblNome.Location = new System.Drawing.Point(300, 25);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(43, 15);
            this.lblNome.TabIndex = 4;
            this.lblNome.Text = "Nome:";
            // 
            // txtNomeLettore
            // 
            this.txtNomeLettore.Location = new System.Drawing.Point(303, 45);
            this.txtNomeLettore.Name = "txtNomeLettore";
            this.txtNomeLettore.Size = new System.Drawing.Size(160, 23);
            this.txtNomeLettore.TabIndex = 5;
            // 
            // btnCercaPrestiti
            // 
            this.btnCercaPrestiti.Location = new System.Drawing.Point(490, 43);
            this.btnCercaPrestiti.Name = "btnCercaPrestiti";
            this.btnCercaPrestiti.Size = new System.Drawing.Size(110, 27);
            this.btnCercaPrestiti.TabIndex = 6;
            this.btnCercaPrestiti.Text = "Cerca Prestiti";
            this.btnCercaPrestiti.UseVisualStyleBackColor = true;
            this.btnCercaPrestiti.Click += new System.EventHandler(this.btnCercaPrestiti_Click);
            // 
            // btnAnnullaFiltro
            // 
            this.btnAnnullaFiltro.Location = new System.Drawing.Point(615, 43);
            this.btnAnnullaFiltro.Name = "btnAnnullaFiltro";
            this.btnAnnullaFiltro.Size = new System.Drawing.Size(110, 27);
            this.btnAnnullaFiltro.TabIndex = 7;
            this.btnAnnullaFiltro.Text = "Resetta";
            this.btnAnnullaFiltro.UseVisualStyleBackColor = true;
            this.btnAnnullaFiltro.Click += new System.EventHandler(this.btnAnnullaFiltro_Click);
            // 
            // grpRicercaLettore
            // 
            this.grpRicercaLettore.Controls.Add(this.btnAnnullaFiltro);
            this.grpRicercaLettore.Controls.Add(this.btnCercaPrestiti);
            this.grpRicercaLettore.Controls.Add(this.txtNomeLettore);
            this.grpRicercaLettore.Controls.Add(this.lblNome);
            this.grpRicercaLettore.Controls.Add(this.txtCognomeLettore);
            this.grpRicercaLettore.Controls.Add(this.lblCognome);
            this.grpRicercaLettore.Controls.Add(this.txtIdLettore);
            this.grpRicercaLettore.Controls.Add(this.lblIdLettore);
            this.grpRicercaLettore.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpRicercaLettore.Location = new System.Drawing.Point(17, 47);
            this.grpRicercaLettore.Name = "grpRicercaLettore";
            this.grpRicercaLettore.Size = new System.Drawing.Size(755, 85);
            this.grpRicercaLettore.TabIndex = 1;
            this.grpRicercaLettore.TabStop = false;
            this.grpRicercaLettore.Text = "Filtro Ricerca Lettore (Inserisci ID oppure Cognome e Nome)";
            // 
            // dgvPrestitiAttivi
            // 
            this.dgvPrestitiAttivi.AllowUserToAddRows = false;
            this.dgvPrestitiAttivi.AllowUserToDeleteRows = false;
            this.dgvPrestitiAttivi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPrestitiAttivi.Location = new System.Drawing.Point(17, 150);
            this.dgvPrestitiAttivi.MultiSelect = false;
            this.dgvPrestitiAttivi.Name = "dgvPrestitiAttivi";
            this.dgvPrestitiAttivi.ReadOnly = true;
            this.dgvPrestitiAttivi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPrestitiAttivi.Size = new System.Drawing.Size(755, 230);
            this.dgvPrestitiAttivi.TabIndex = 2;
            this.dgvPrestitiAttivi.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPrestitiAttivi_CellClick);
            // 
            // btnRestituisciLibro
            // 
            this.btnRestituisciLibro.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRestituisciLibro.Location = new System.Drawing.Point(17, 395);
            this.btnRestituisciLibro.Name = "btnRestituisciLibro";
            this.btnRestituisciLibro.Size = new System.Drawing.Size(200, 40);
            this.btnRestituisciLibro.TabIndex = 3;
            this.btnRestituisciLibro.Text = "Registra Restituzione";
            this.btnRestituisciLibro.UseVisualStyleBackColor = true;
            this.btnRestituisciLibro.Click += new System.EventHandler(this.btnRestituisciLibro_Click);
            // 
            // lblTitoloFinestra
            // 
            this.lblTitoloFinestra.AutoSize = true;
            this.lblTitoloFinestra.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitoloFinestra.Location = new System.Drawing.Point(12, 9);
            this.lblTitoloFinestra.Name = "lblTitoloFinestra";
            this.lblTitoloFinestra.Size = new System.Drawing.Size(249, 25);
            this.lblTitoloFinestra.TabIndex = 0;
            this.lblTitoloFinestra.Text = "Gestione Restituzione Libri";
            // 
            // FrmRestituzioni
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(790, 455);
            this.Controls.Add(this.btnRestituisciLibro);
            this.Controls.Add(this.dgvPrestitiAttivi);
            this.Controls.Add(this.grpRicercaLettore);
            this.Controls.Add(this.lblTitoloFinestra);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmRestituzioni";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Restituzione Libri - Biblioteca";
            this.Load += new System.EventHandler(this.FrmRestituzioni_Load);
            this.grpRicercaLettore.ResumeLayout(false);
            this.grpRicercaLettore.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrestitiAttivi)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblIdLettore;
        private System.Windows.Forms.TextBox txtIdLettore;
        private System.Windows.Forms.Label lblCognome;
        private System.Windows.Forms.TextBox txtCognomeLettore;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.TextBox txtNomeLettore;
        private System.Windows.Forms.Button btnCercaPrestiti;
        private System.Windows.Forms.Button btnAnnullaFiltro;
        private System.Windows.Forms.GroupBox grpRicercaLettore;
        private System.Windows.Forms.DataGridView dgvPrestitiAttivi;
        private System.Windows.Forms.Button btnRestituisciLibro;
        private System.Windows.Forms.Label lblTitoloFinestra;
    }
}