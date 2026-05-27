namespace TESTA_STEFANO_esDbFinale.View
{
    partial class FrmPrestiti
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
            this.label1 = new System.Windows.Forms.Label();
            this.cmbLettori = new System.Windows.Forms.ComboBox();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.labelAutore = new System.Windows.Forms.Label();
            this.cmbAutori = new System.Windows.Forms.ComboBox();
            this.labelGenere = new System.Windows.Forms.Label();
            this.cmbGenereFiltro = new System.Windows.Forms.ComboBox();
            this.btnAssegnaPrestito = new System.Windows.Forms.Button();
            this.btnFiltra = new System.Windows.Forms.Button();
            this.btnAnnullaFiltro = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(11, 351);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 20);
            this.label1.TabIndex = 7;
            this.label1.Text = "Lettore";
            // 
            // cmbLettori
            // 
            this.cmbLettori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLettori.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbLettori.FormattingEnabled = true;
            this.cmbLettori.Location = new System.Drawing.Point(15, 379);
            this.cmbLettori.Margin = new System.Windows.Forms.Padding(2);
            this.cmbLettori.Name = "cmbLettori";
            this.cmbLettori.Size = new System.Drawing.Size(200, 28);
            this.cmbLettori.TabIndex = 6;
            this.cmbLettori.SelectedIndexChanged += new System.EventHandler(this.Filtri_SelectedIndexChanged);
            // 
            // dgv
            // 
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.AllowUserToResizeColumns = false;
            this.dgv.AllowUserToResizeRows = false;
            this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Location = new System.Drawing.Point(11, 80);
            this.dgv.Margin = new System.Windows.Forms.Padding(2);
            this.dgv.MultiSelect = false;
            this.dgv.Name = "dgv";
            this.dgv.ReadOnly = true;
            this.dgv.RowHeadersWidth = 51;
            this.dgv.RowTemplate.Height = 24;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.Size = new System.Drawing.Size(778, 250);
            this.dgv.TabIndex = 5;
            this.dgv.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellClick);
            // 
            // labelAutore
            // 
            this.labelAutore.AutoSize = true;
            this.labelAutore.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelAutore.Location = new System.Drawing.Point(12, 15);
            this.labelAutore.Name = "labelAutore";
            this.labelAutore.Size = new System.Drawing.Size(112, 18);
            this.labelAutore.TabIndex = 10;
            this.labelAutore.Text = "Filtra per Autore";
            // 
            // cmbAutori
            // 
            this.cmbAutori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAutori.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbAutori.FormattingEnabled = true;
            this.cmbAutori.Location = new System.Drawing.Point(15, 38);
            this.cmbAutori.Name = "cmbAutori";
            this.cmbAutori.Size = new System.Drawing.Size(220, 26);
            this.cmbAutori.TabIndex = 11;
            // 
            // labelGenere
            // 
            this.labelGenere.AutoSize = true;
            this.labelGenere.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelGenere.Location = new System.Drawing.Point(260, 15);
            this.labelGenere.Name = "labelGenere";
            this.labelGenere.Size = new System.Drawing.Size(118, 18);
            this.labelGenere.TabIndex = 12;
            this.labelGenere.Text = "Filtra per Genere";
            // 
            // cmbGenereFiltro
            // 
            this.cmbGenereFiltro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGenereFiltro.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbGenereFiltro.FormattingEnabled = true;
            this.cmbGenereFiltro.Location = new System.Drawing.Point(263, 38);
            this.cmbGenereFiltro.Name = "cmbGenereFiltro";
            this.cmbGenereFiltro.Size = new System.Drawing.Size(220, 26);
            this.cmbGenereFiltro.TabIndex = 13;
            // 
            // btnAssegnaPrestito
            // 
            this.btnAssegnaPrestito.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAssegnaPrestito.Location = new System.Drawing.Point(520, 368);
            this.btnAssegnaPrestito.Name = "btnAssegnaPrestito";
            this.btnAssegnaPrestito.Size = new System.Drawing.Size(200, 45);
            this.btnAssegnaPrestito.TabIndex = 14;
            this.btnAssegnaPrestito.Text = "Registra Prestito";
            this.btnAssegnaPrestito.UseVisualStyleBackColor = true;
            this.btnAssegnaPrestito.Click += new System.EventHandler(this.btnAssegnaPrestito_Click);
            // 
            // btnFiltra
            // 
            this.btnFiltra.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFiltra.Location = new System.Drawing.Point(535, 19);
            this.btnFiltra.Name = "btnFiltra";
            this.btnFiltra.Size = new System.Drawing.Size(97, 45);
            this.btnFiltra.TabIndex = 15;
            this.btnFiltra.Text = "Aggiorna Filtro";
            this.btnFiltra.UseVisualStyleBackColor = true;
            this.btnFiltra.Click += new System.EventHandler(this.btnFiltra_Click);
            // 
            // btnAnnullaFiltro
            // 
            this.btnAnnullaFiltro.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAnnullaFiltro.Location = new System.Drawing.Point(638, 19);
            this.btnAnnullaFiltro.Name = "btnAnnullaFiltro";
            this.btnAnnullaFiltro.Size = new System.Drawing.Size(97, 45);
            this.btnAnnullaFiltro.TabIndex = 16;
            this.btnAnnullaFiltro.Text = "Annulla filtro";
            this.btnAnnullaFiltro.UseVisualStyleBackColor = true;
            this.btnAnnullaFiltro.Click += new System.EventHandler(this.btnAnnullaFiltro_Click);
            // 
            // FrmPrestiti
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(804, 441);
            this.Controls.Add(this.btnAnnullaFiltro);
            this.Controls.Add(this.btnFiltra);
            this.Controls.Add(this.btnAssegnaPrestito);
            this.Controls.Add(this.cmbGenereFiltro);
            this.Controls.Add(this.labelGenere);
            this.Controls.Add(this.cmbAutori);
            this.Controls.Add(this.labelAutore);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbLettori);
            this.Controls.Add(this.dgv);
            this.Name = "FrmPrestiti";
            this.Text = "Gestione Prestiti Biblioteca";
            this.Load += new System.EventHandler(this.FrmPrestiti_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbLettori;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Label labelAutore;
        private System.Windows.Forms.ComboBox cmbAutori;
        private System.Windows.Forms.Label labelGenere;
        private System.Windows.Forms.ComboBox cmbGenereFiltro;
        private System.Windows.Forms.Button btnAssegnaPrestito;
        private System.Windows.Forms.Button btnFiltra;
        private System.Windows.Forms.Button btnAnnullaFiltro;
    }
}