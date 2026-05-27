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
    public partial class FrmLettori : Form
    {
        public FrmLettori()
        {
            InitializeComponent();
        }

        clsLettoriController lettoriC;
        static int rigaSelezionata = -1;

        private void btnIserisci_Click(object sender, EventArgs e)
        {
            try
            {
                clsLettori lettore = new clsLettori(txtNome.Text, txtCognome.Text, txtEmail.Text);

                int id = lettoriC.InsertLettori(lettore);
                dgv.DataSource = lettoriC.GetLettori();

                MessageBox.Show("Lettore inserito con id: " + id, Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModifica_Click(object sender, EventArgs e)
        {
            try
            {
                if (rigaSelezionata == -1)
                {
                    MessageBox.Show("Selezionare una riga da modificare", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                clsLettori lettore = new clsLettori(txtNome.Text, txtCognome.Text, txtEmail.Text);
                lettore.IdLettore = Convert.ToInt32(dgv.Rows[rigaSelezionata].Cells[0].Value);

                lettoriC.ModificaLettore(lettore);
                dgv.DataSource = lettoriC.GetLettori();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnElimina_Click(object sender, EventArgs e)
        {
            try
            {
                if (rigaSelezionata == -1)
                {
                    MessageBox.Show("Selezionare una riga da eliminare", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                lettoriC.EliminaLettore(Convert.ToInt32(dgv.Rows[rigaSelezionata].Cells[0].Value));
                dgv.DataSource = lettoriC.GetLettori();
                rigaSelezionata = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmLettori_Load_1(object sender, EventArgs e)
        {
            lettoriC = new clsLettoriController();
            try
            {
                dgv.DataSource = lettoriC.GetLettori();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgv_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            int riga = e.RowIndex;
            if (riga > -1)
            {
                txtCognome.Text = dgv.Rows[riga].Cells[1].Value.ToString();
                txtNome.Text = dgv.Rows[riga].Cells[2].Value.ToString();
                txtEmail.Text = dgv.Rows[riga].Cells[3].Value.ToString();
                rigaSelezionata = riga;
            }
        }
    }
}
