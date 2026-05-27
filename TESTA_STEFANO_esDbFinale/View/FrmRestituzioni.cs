using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TESTA_STEFANO_esDbFinale.Controller;

namespace TESTA_STEFANO_esDbFinale.View
{
    public partial class FrmRestituzioni : Form
    {

        private clsPrestitiController prestitiC;
        private int rigaSelezionata = -1;

        public FrmRestituzioni()
        {
            InitializeComponent();
        }

        private void FrmRestituzioni_Load(object sender, EventArgs e)
        {
            prestitiC = new clsPrestitiController();

            EseguiRicerca();
        }

        private void EseguiRicerca()
        {
            try
            {
                int idLettore = -1;
                if (int.TryParse(txtIdLettore.Text, out int idVerificato))
                {
                    idLettore = idVerificato;
                }

                string cognome = txtCognomeLettore.Text;
                string nome = txtNomeLettore.Text;

                dgvPrestitiAttivi.DataSource = prestitiC.GetPrestitiAttivi(idLettore, cognome, nome);

                rigaSelezionata = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Errore durante la ricerca: " + ex.Message);
            }
        }

        private void btnCercaPrestiti_Click(object sender, EventArgs e)
        {
            EseguiRicerca();
        }

        private void btnAnnullaFiltro_Click(object sender, EventArgs e)
        {
            txtIdLettore.Clear();
            txtCognomeLettore.Clear();
            txtNomeLettore.Clear();

            EseguiRicerca();
        }

        private void dgvPrestitiAttivi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            rigaSelezionata = e.RowIndex;
        }

        private void btnRestituisciLibro_Click(object sender, EventArgs e)
        {
            if (rigaSelezionata >= 0)
            {
                try
                {
                    int idPrestito = Convert.ToInt32(dgvPrestitiAttivi.Rows[rigaSelezionata].Cells["idPrestito"].Value);
                    int idLibro = Convert.ToInt32(dgvPrestitiAttivi.Rows[rigaSelezionata].Cells["idLibro"].Value);
                    string titoloLibro = dgvPrestitiAttivi.Rows[rigaSelezionata].Cells["Titolo Libro"].Value.ToString();

                    // Chiamata al controller per aggiornare il Database
                    prestitiC.RegistraRestituzione(idPrestito, idLibro);

                    MessageBox.Show($"Il libro '{titoloLibro}' è stato restituito correttamente!", "Restituzione Completata", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Rinfresca istantaneamente la griglia per far sparire il libro restituito
                    EseguiRicerca();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Errore durante la registrazione della restituzione: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Seleziona prima il prestito da chiudere cliccando su una riga della griglia!");
            }
        }
    }
}
