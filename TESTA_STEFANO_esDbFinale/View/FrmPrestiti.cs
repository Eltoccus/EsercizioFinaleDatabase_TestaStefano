using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TESTA_STEFANO_esDbFinale.Controller;

namespace TESTA_STEFANO_esDbFinale.View
{
    public partial class FrmPrestiti : Form
    {
        private int rigaSelezionata = -1;

        private clsLettoriController lettoriC;
        private clsLibriController libriC;
        private clsAutoriController autoriC;
        private clsGeneriController generiC;
        private clsPrestitiController prestitiC;

        public FrmPrestiti()
        {
            InitializeComponent();
        }

        private void FrmPrestiti_Load(object sender, EventArgs e)
        {
            lettoriC = new clsLettoriController();
            libriC = new clsLibriController();
            autoriC = new clsAutoriController();
            generiC = new clsGeneriController();
            prestitiC = new clsPrestitiController();

            cmbLettori.ValueMember = "idLettore";
            cmbLettori.DisplayMember = "cognome";
            cmbLettori.DataSource = lettoriC.GetLettori();

            cmbAutori.ValueMember = "idAutore";
            cmbAutori.DisplayMember = "cognome";
            cmbAutori.DataSource = autoriC.GetAutori();
            cmbAutori.SelectedIndex = -1; 

            cmbGenereFiltro.ValueMember = "idGenere";
            cmbGenereFiltro.DisplayMember = "genere";
            cmbGenereFiltro.DataSource = generiC.GetGeneri();
            cmbGenereFiltro.SelectedIndex = -1; 

            AggiornaGrigliaLibri();
        }

        private void AggiornaGrigliaLibri()
        {
            int idAutore = -1;
            int idGenere = -1;
            
            idAutore = Convert.ToInt32(cmbAutori.SelectedValue);
           
            idGenere = Convert.ToInt32(cmbGenereFiltro.SelectedValue);
            

            dgv.DataSource = libriC.GetLibriDisponibiliPerVisualizzazione(idAutore, idGenere);
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            rigaSelezionata = e.RowIndex;
        }

        private void Filtri_SelectedIndexChanged(object sender, EventArgs e)
        {
            AggiornaGrigliaLibri();
        }

        private void btnAssegnaPrestito_Click(object sender, EventArgs e)
        {
            try
            {
                int idLettore = Convert.ToInt32(cmbLettori.SelectedValue);
                int idLibro = Convert.ToInt32(dgv.Rows[rigaSelezionata].Cells["Codice Libro"].Value);

                prestitiC.InserisciPrestitoConControllo(idLettore, idLibro);

                MessageBox.Show("Prestito registrato con successo!");

                rigaSelezionata = -1;
                AggiornaGrigliaLibri();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Errore: " + ex.Message);
            }
        }

        private void btnFiltra_Click(object sender, EventArgs e)
        {
            int idAutore = -1;
            int idGenere = -1;

            if (cmbAutori.SelectedIndex != -1 && cmbAutori.SelectedValue != null)
            {
                idAutore = Convert.ToInt32(cmbAutori.SelectedValue);
            }

            if (cmbGenereFiltro.SelectedIndex != -1 && cmbGenereFiltro.SelectedValue != null)
            {
                idGenere = Convert.ToInt32(cmbGenereFiltro.SelectedValue);
            }

            CaricaLibri(idAutore, idGenere);
        }

        private void CaricaLibri(int idAutore, int idGenere)
        {
            dgv.DataSource = libriC.GetLibriDisponibiliPerVisualizzazione(idAutore, idGenere);
        }

        private void btnAnnullaFiltro_Click(object sender, EventArgs e)
        {
            cmbAutori.SelectedIndex = -1;
            cmbGenereFiltro.SelectedIndex = -1;

            CaricaLibri(-1, -1);
        }
    }
}
