namespace TESTA_STEFANO_esDbFinale
{
    partial class FrmMain
    {
        /// <summary>
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Pulire le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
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
            this.btnLettori = new System.Windows.Forms.Button();
            this.btnLibri = new System.Windows.Forms.Button();
            this.btnPrestiti = new System.Windows.Forms.Button();
            this.btnRestituzioni = new System.Windows.Forms.Button();
            this.btnSondaggi = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnLettori
            // 
            this.btnLettori.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLettori.Location = new System.Drawing.Point(11, 11);
            this.btnLettori.Margin = new System.Windows.Forms.Padding(2);
            this.btnLettori.Name = "btnLettori";
            this.btnLettori.Size = new System.Drawing.Size(116, 55);
            this.btnLettori.TabIndex = 6;
            this.btnLettori.Text = "Lettori";
            this.btnLettori.UseVisualStyleBackColor = true;
            this.btnLettori.Click += new System.EventHandler(this.btnLettori_Click);
            // 
            // btnLibri
            // 
            this.btnLibri.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLibri.Location = new System.Drawing.Point(11, 70);
            this.btnLibri.Margin = new System.Windows.Forms.Padding(2);
            this.btnLibri.Name = "btnLibri";
            this.btnLibri.Size = new System.Drawing.Size(116, 55);
            this.btnLibri.TabIndex = 5;
            this.btnLibri.Text = "Libri";
            this.btnLibri.UseVisualStyleBackColor = true;
            this.btnLibri.Click += new System.EventHandler(this.btnLibri_Click);
            // 
            // btnPrestiti
            // 
            this.btnPrestiti.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrestiti.Location = new System.Drawing.Point(11, 129);
            this.btnPrestiti.Margin = new System.Windows.Forms.Padding(2);
            this.btnPrestiti.Name = "btnPrestiti";
            this.btnPrestiti.Size = new System.Drawing.Size(116, 55);
            this.btnPrestiti.TabIndex = 4;
            this.btnPrestiti.Text = "Prestiti";
            this.btnPrestiti.UseVisualStyleBackColor = true;
            this.btnPrestiti.Click += new System.EventHandler(this.btnPrestiti_Click);
            // 
            // btnRestituzioni
            // 
            this.btnRestituzioni.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRestituzioni.Location = new System.Drawing.Point(11, 188);
            this.btnRestituzioni.Margin = new System.Windows.Forms.Padding(2);
            this.btnRestituzioni.Name = "btnRestituzioni";
            this.btnRestituzioni.Size = new System.Drawing.Size(116, 55);
            this.btnRestituzioni.TabIndex = 7;
            this.btnRestituzioni.Text = "Restituzioni";
            this.btnRestituzioni.UseVisualStyleBackColor = true;
            this.btnRestituzioni.Click += new System.EventHandler(this.btnRestituzioni_Click);
            // 
            // btnSondaggi
            // 
            this.btnSondaggi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSondaggi.Location = new System.Drawing.Point(11, 247);
            this.btnSondaggi.Margin = new System.Windows.Forms.Padding(2);
            this.btnSondaggi.Name = "btnSondaggi";
            this.btnSondaggi.Size = new System.Drawing.Size(116, 55);
            this.btnSondaggi.TabIndex = 8;
            this.btnSondaggi.Text = "Sondaggi";
            this.btnSondaggi.UseVisualStyleBackColor = true;
            this.btnSondaggi.Click += new System.EventHandler(this.btnSondaggi_Click);
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(146, 311);
            this.Controls.Add(this.btnSondaggi);
            this.Controls.Add(this.btnRestituzioni);
            this.Controls.Add(this.btnLettori);
            this.Controls.Add(this.btnLibri);
            this.Controls.Add(this.btnPrestiti);
            this.Name = "FrmMain";
            this.Text = "TESTA STEFANO ESERCIZIO FINALE DATABASE";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnLettori;
        private System.Windows.Forms.Button btnLibri;
        private System.Windows.Forms.Button btnPrestiti;
        private System.Windows.Forms.Button btnRestituzioni;
        private System.Windows.Forms.Button btnSondaggi;
    }
}

