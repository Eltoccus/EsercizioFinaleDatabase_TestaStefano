    using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//
using TESTA_STEFANO_esDbFinale.View;

namespace TESTA_STEFANO_esDbFinale
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
        }

        private void btnLettori_Click(object sender, EventArgs e)
        {
            FrmLettori f = new FrmLettori();
            f.ShowDialog(); 
        }

        private void btnLibri_Click(object sender, EventArgs e)
        {
            FrmLibri f = new FrmLibri();
            f.ShowDialog();
        }

        private void btnPrestiti_Click(object sender, EventArgs e)
        {
            FrmPrestiti f = new FrmPrestiti();
            f.ShowDialog();
        }

        private void btnRestituzioni_Click(object sender, EventArgs e)
        {
            FrmRestituzioni f = new FrmRestituzioni();
            f.ShowDialog();
        }

        private void btnSondaggi_Click(object sender, EventArgs e)
        {
            FrmSondaggi f = new FrmSondaggi();
            f.ShowDialog();
        }
    }
}
