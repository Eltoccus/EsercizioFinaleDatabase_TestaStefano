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
using TESTA_STEFANO_esDbFinale.Model;

namespace TESTA_STEFANO_esDbFinale.View
{
    public partial class FrmLibri : Form
    {
        clsAutoriController autoriC;
        clsLibriController libriC;
        clsGeneriController generiC;
        int rigaSelezionata = -1;

        public FrmLibri()
        {
            InitializeComponent();
        }

        private void FrmLibri_Load(object sender, EventArgs e)
        {
            libriC = new clsLibriController();
            try
            {
                dgv.DataSource = libriC.GetLibri();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            generiC = new clsGeneriController();
            try
            {
                DataTable dtGeneri = generiC.GetGeneri();
                cmbGenere.DataSource = dtGeneri;
                cmbGenere.DisplayMember = "genere";   
                cmbGenere.ValueMember = "idGenere";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            cmbGenere.DropDownStyle = ComboBoxStyle.DropDownList;

            autoriC = new clsAutoriController();
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            rigaSelezionata = e.RowIndex;

            if (rigaSelezionata >= 0)
            {
                DataGridViewRow riga = dgv.Rows[rigaSelezionata];

                txtTitolo.Text = riga.Cells["titolo"].Value.ToString();
                txtNumeroPagine.Text = riga.Cells["numeroPagine"].Value.ToString();
                chkDisponbiile.Checked = Convert.ToBoolean(riga.Cells["disponibile"].Value);
                txtCasaEditrice.Text = riga.Cells["casaEditrice"].Value.ToString();

                int idGenereLibro = Convert.ToInt32(riga.Cells["idGenere"].Value);
                cmbGenere.SelectedValue = idGenereLibro;

                string cognomeAutore = riga.Cells["cognome"].Value.ToString().Trim();
                string nomeAutore = riga.Cells["nome"].Value.ToString().Trim();

                if (!string.IsNullOrEmpty(nomeAutore))
                {
                    txtAutore.Text = cognomeAutore + " " + nomeAutore;
                }
                else
                {
                    txtAutore.Text = cognomeAutore;
                }
            }
        }

        private void btnIserisci_Click(object sender, EventArgs e)
        {
            try
            {
                int idGenereSelezionato = Convert.ToInt32(cmbGenere.SelectedValue);

                int idAutoreScelto = autoriC.TrovaOInserisciAutore(txtAutore.Text);

                clsLibri nuovoLibro = new clsLibri(
                    txtTitolo.Text,
                    Convert.ToInt32(txtNumeroPagine.Text),
                    chkDisponbiile.Checked,
                    txtCasaEditrice.Text,
                    idGenereSelezionato
                );

                libriC.InserisciLibro(nuovoLibro, idAutoreScelto);

                MessageBox.Show("Libro e autore associati inseriti con successo!");

                txtTitolo.Clear();
                txtNumeroPagine.Clear();
                txtCasaEditrice.Clear();
                txtAutore.Clear();
                chkDisponbiile.Checked = true;

                dgv.DataSource = libriC.GetLibri();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Errore durante l'inserimento: " + ex.Message);
            }
        }

        private void btnElimina_Click(object sender, EventArgs e)
        {
            if (rigaSelezionata >= 0)
            {
                DialogResult risposta = MessageBox.Show("Sei sicuro di voler eliminare questo libro?", "Conferma Eliminazione", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (risposta == DialogResult.Yes)
                {
                    try
                    {
                        int idLibroDaEliminare = Convert.ToInt32(dgv.Rows[rigaSelezionata].Cells["idLibro"].Value);

                        libriC.EliminaLibro(idLibroDaEliminare);

                        MessageBox.Show("Libro eliminato definitivamente.");
                        dgv.DataSource = libriC.GetLibri();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Errore durante l'eliminazione: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Seleziona prima il libro da eliminare facendo click sulla griglia!");
            }
        
        }

        private void btnModifica_Click(object sender, EventArgs e)
        {
            if (rigaSelezionata >= 0)
            {
                try
                {
                    int idLibroDaModificare = Convert.ToInt32(dgv.Rows[rigaSelezionata].Cells["idLibro"].Value);
                    int idGenereSelezionato = Convert.ToInt32(cmbGenere.SelectedValue);

                    int idAutoreCorretto = autoriC.TrovaOInserisciAutore(txtAutore.Text);

                    clsLibri libroModificato = new clsLibri(
                        idLibroDaModificare,
                        txtTitolo.Text,
                        Convert.ToInt32(txtNumeroPagine.Text),
                        chkDisponbiile.Checked,
                        txtCasaEditrice.Text,
                        idGenereSelezionato
                    );

                    libriC.ModificaLibro(libroModificato, idAutoreCorretto);

                    MessageBox.Show("Libro e autore modificati con successo!");

                    dgv.DataSource = libriC.GetLibri();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Errore durante la modifica: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Seleziona prima un libro dalla griglia facendo click su una riga!");
            }
        }
    }
}
