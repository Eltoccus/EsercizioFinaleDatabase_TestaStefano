using System.Windows.Forms.DataVisualization.Charting;

namespace TESTA_STEFANO_esDbFinale.View
{
    partial class FrmSondaggi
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend4 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title4 = new System.Windows.Forms.DataVisualization.Charting.Title();
            this.tabSondaggi = new System.Windows.Forms.TabControl();
            this.tabLettoriTop = new System.Windows.Forms.TabPage();
            this.chartTopLettori = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnCaricaGrafico = new System.Windows.Forms.Button();
            this.tabSociInRitardo = new System.Windows.Forms.TabPage();
            this.btnGeneraAvvisiWord = new System.Windows.Forms.Button();
            this.dgvSociInRitardo = new System.Windows.Forms.DataGridView();
            this.btnCaricaRitardi = new System.Windows.Forms.Button();
            this.lblTitolo = new System.Windows.Forms.Label();
            this.tabSondaggi.SuspendLayout();
            this.tabLettoriTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartTopLettori)).BeginInit();
            this.tabSociInRitardo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSociInRitardo)).BeginInit();
            this.SuspendLayout();
            // 
            // tabSondaggi
            // 
            this.tabSondaggi.Controls.Add(this.tabLettoriTop);
            this.tabSondaggi.Controls.Add(this.tabSociInRitardo);
            this.tabSondaggi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabSondaggi.Location = new System.Drawing.Point(12, 52);
            this.tabSondaggi.Name = "tabSondaggi";
            this.tabSondaggi.SelectedIndex = 0;
            this.tabSondaggi.Size = new System.Drawing.Size(960, 547);
            this.tabSondaggi.TabIndex = 0;
            // 
            // tabLettoriTop
            // 
            this.tabLettoriTop.Controls.Add(this.chartTopLettori);
            this.tabLettoriTop.Controls.Add(this.btnCaricaGrafico);
            this.tabLettoriTop.Location = new System.Drawing.Point(4, 24);
            this.tabLettoriTop.Name = "tabLettoriTop";
            this.tabLettoriTop.Padding = new System.Windows.Forms.Padding(3);
            this.tabLettoriTop.Size = new System.Drawing.Size(952, 519);
            this.tabLettoriTop.TabIndex = 0;
            this.tabLettoriTop.Text = "Top 7 Lettori (Istogramma)";
            this.tabLettoriTop.UseVisualStyleBackColor = true;
            // 
            // chartTopLettori
            // 
            chartArea4.Name = "ChartArea1";
            this.chartTopLettori.ChartAreas.Add(chartArea4);
            legend4.Name = "Legend1";
            this.chartTopLettori.Legends.Add(legend4);
            this.chartTopLettori.Location = new System.Drawing.Point(15, 57);
            this.chartTopLettori.Name = "chartTopLettori";
            series4.ChartArea = "ChartArea1";
            series4.Legend = "Legend1";
            series4.Name = "Prestiti";
            this.chartTopLettori.Series.Add(series4);
            this.chartTopLettori.Size = new System.Drawing.Size(920, 445);
            this.chartTopLettori.TabIndex = 1;
            this.chartTopLettori.Text = "Grafico Top Lettori";
            title4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            title4.Name = "Title1";
            title4.Text = "I 7 Lettori con il maggior numero di libri letti";
            this.chartTopLettori.Titles.Add(title4);
            // 
            // btnCaricaGrafico
            // 
            this.btnCaricaGrafico.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCaricaGrafico.Location = new System.Drawing.Point(15, 15);
            this.btnCaricaGrafico.Name = "btnCaricaGrafico";
            this.btnCaricaGrafico.Size = new System.Drawing.Size(180, 32);
            this.btnCaricaGrafico.TabIndex = 0;
            this.btnCaricaGrafico.Text = "Elabora Istogramma";
            this.btnCaricaGrafico.UseVisualStyleBackColor = true;
            this.btnCaricaGrafico.Click += new System.EventHandler(this.btnCaricaGrafico_Click);
            // 
            // tabSociInRitardo
            // 
            this.tabSociInRitardo.Controls.Add(this.btnGeneraAvvisiWord);
            this.tabSociInRitardo.Controls.Add(this.dgvSociInRitardo);
            this.tabSociInRitardo.Controls.Add(this.btnCaricaRitardi);
            this.tabSociInRitardo.Location = new System.Drawing.Point(4, 24);
            this.tabSociInRitardo.Name = "tabSociInRitardo";
            this.tabSociInRitardo.Padding = new System.Windows.Forms.Padding(3);
            this.tabSociInRitardo.Size = new System.Drawing.Size(952, 519);
            this.tabSociInRitardo.TabIndex = 1;
            this.tabSociInRitardo.Text = "Soci in Ritardo (> 30 Giorni)";
            this.tabSociInRitardo.UseVisualStyleBackColor = true;
            // 
            // btnGeneraAvvisiWord
            // 
            this.btnGeneraAvvisiWord.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnGeneraAvvisiWord.Location = new System.Drawing.Point(210, 15);
            this.btnGeneraAvvisiWord.Name = "btnGeneraAvvisiWord";
            this.btnGeneraAvvisiWord.Size = new System.Drawing.Size(240, 32);
            this.btnGeneraAvvisiWord.TabIndex = 2;
            this.btnGeneraAvvisiWord.Text = "Crea Lettere di Sollecito Word";
            this.btnGeneraAvvisiWord.UseVisualStyleBackColor = true;
            this.btnGeneraAvvisiWord.Click += new System.EventHandler(this.btnGeneraAvvisiWord_Click);
            // 
            // dgvSociInRitardo
            // 
            this.dgvSociInRitardo.AllowUserToAddRows = false;
            this.dgvSociInRitardo.AllowUserToDeleteRows = false;
            this.dgvSociInRitardo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSociInRitardo.Location = new System.Drawing.Point(15, 63);
            this.dgvSociInRitardo.Name = "dgvSociInRitardo";
            this.dgvSociInRitardo.ReadOnly = true;
            this.dgvSociInRitardo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSociInRitardo.Size = new System.Drawing.Size(920, 439);
            this.dgvSociInRitardo.TabIndex = 1;
            // 
            // btnCaricaRitardi
            // 
            this.btnCaricaRitardi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCaricaRitardi.Location = new System.Drawing.Point(15, 15);
            this.btnCaricaRitardi.Name = "btnCaricaRitardi";
            this.btnCaricaRitardi.Size = new System.Drawing.Size(180, 32);
            this.btnCaricaRitardi.TabIndex = 0;
            this.btnCaricaRitardi.Text = "Trova Soci In Ritardo";
            this.btnCaricaRitardi.UseVisualStyleBackColor = true;
            this.btnCaricaRitardi.Click += new System.EventHandler(this.btnCaricaRitardi_Click);
            // 
            // lblTitolo
            // 
            this.lblTitolo.AutoSize = true;
            this.lblTitolo.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitolo.Location = new System.Drawing.Point(13, 13);
            this.lblTitolo.Name = "lblTitolo";
            this.lblTitolo.Size = new System.Drawing.Size(276, 30);
            this.lblTitolo.TabIndex = 1;
            this.lblTitolo.Text = "Analisi Dati e Sondaggi DB";
            // 
            // FrmSondaggi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 611);
            this.Controls.Add(this.lblTitolo);
            this.Controls.Add(this.tabSondaggi);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmSondaggi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Statistiche e Sondaggi - Sistema Biblioteca";
            this.Load += new System.EventHandler(this.FrmSondaggi_Load);
            this.tabSondaggi.ResumeLayout(false);
            this.tabLettoriTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartTopLettori)).EndInit();
            this.tabSociInRitardo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSociInRitardo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabSondaggi;
        private System.Windows.Forms.TabPage tabLettoriTop;
        private System.Windows.Forms.TabPage tabSociInRitardo;
        private System.Windows.Forms.Button btnCaricaGrafico;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTopLettori;
        private System.Windows.Forms.Button btnCaricaRitardi;
        private System.Windows.Forms.DataGridView dgvSociInRitardo;
        private System.Windows.Forms.Button btnGeneraAvvisiWord;
        private System.Windows.Forms.Label lblTitolo;
    }
}