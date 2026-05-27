using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Office.Interop.Word; 
using TESTA_STEFANO_esDbFinale.Controller;

namespace TESTA_STEFANO_esDbFinale.View
{
    public partial class FrmSondaggi : Form
    {
        private clsSondaggiController sondaggiC;

        public FrmSondaggi()
        {
            InitializeComponent();
        }

        private void FrmSondaggi_Load(object sender, EventArgs e)
        {
            try
            {
                sondaggiC = new clsSondaggiController();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Errore di inizializzazione: " + ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCaricaGrafico_Click(object sender, EventArgs e)
        {
            try
            {
                System.Data.DataTable dtTop = sondaggiC.GetTop7Lettori();

                chartTopLettori.Series["Prestiti"].Points.Clear();

                if (dtTop.Rows.Count > 0)
                {
                    for (int i = 0; i < dtTop.Rows.Count; i++)
                    {
                        string etichettaX = dtTop.Rows[i]["Cognome"].ToString().Trim() + " " + dtTop.Rows[i]["Nome"].ToString().Trim();
                        int valoreY = Convert.ToInt32(dtTop.Rows[i]["Numero Prestiti"]);

                        chartTopLettori.Series["Prestiti"].Points.AddXY(etichettaX, valoreY);
                    }
                }
                else
                {
                    MessageBox.Show("Nessun dato disponibile per il grafico.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Errore durante il caricamento del grafico: " + ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCaricaRitardi_Click(object sender, EventArgs e)
        {
            try
            {
                System.Data.DataTable dt = sondaggiC.GetSociInRitardo();
                if(dt.Rows.Count == 0)
                {
                    throw new Exception("Non è stato trovato nessun socio in ritardo con la restituzione del libro");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Errore durante il caricamento della griglia: " + ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGeneraAvvisiWord_Click(object sender, EventArgs e)
        {
            bool procedi = true;

            if (dgvSociInRitardo.Rows.Count == 0)
            {
                MessageBox.Show("Carica prima i dati dei soci in ritardo!", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                procedi = false;
            }

            if (procedi)
            {
                Microsoft.Office.Interop.Word.Application wordApp = null;

                try
                {
                    string cartellaDesktop = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "Solleciti_Biblioteca");
                    if (!Directory.Exists(cartellaDesktop))
                    {
                        Directory.CreateDirectory(cartellaDesktop);
                    }

                    wordApp = new Microsoft.Office.Interop.Word.Application();
                    wordApp.Visible = false;

                    int lettereGenerate = 0;

                    for (int i = 0; i < dgvSociInRitardo.Rows.Count; i++)
                    {
                        DataGridViewRow riga = dgvSociInRitardo.Rows[i];

                        if (riga.Cells["ID Lettore"].Value != null)
                        {
                            string idLettore = riga.Cells["ID Lettore"].Value.ToString();
                            string cognome = riga.Cells["Cognome"].Value.ToString().Trim();
                            string nome = riga.Cells["Nome"].Value.ToString().Trim();
                            string titoloLibro = riga.Cells["Titolo Libro"].Value.ToString().Trim();
                            string dataInizio = Convert.ToDateTime(riga.Cells["Data Inizio Prestito"].Value).ToShortDateString();
                            string giorniRitardo = riga.Cells["Giorni di Ritardo"].Value.ToString();

                            Document doc = wordApp.Documents.Add();

                            Paragraph pTitolo = doc.Content.Paragraphs.Add();
                            pTitolo.Range.Text = "SISTEMA BIBLIOTECARIO - SOLLECITO DI RESTITUZIONE";
                            pTitolo.Range.Font.Bold = 1;
                            pTitolo.Range.Font.Size = 14;
                            pTitolo.Alignment = WdParagraphAlignment.wdAlignParagraphCenter;
                            pTitolo.Format.SpaceAfter = 20;
                            pTitolo.Range.InsertParagraphAfter();

                            Paragraph pData = doc.Content.Paragraphs.Add();
                            pData.Range.Text = $"Data emissione: {DateTime.Now.ToShortDateString()}";
                            pData.Range.Font.Size = 11;
                            pData.Alignment = WdParagraphAlignment.wdAlignParagraphLeft;
                            pData.Format.SpaceAfter = 15;
                            pData.Range.InsertParagraphAfter();

                            Paragraph pDestinatario = doc.Content.Paragraphs.Add();
                            pDestinatario.Range.Text = $"Spett.le Socio/a:\n{cognome} {nome}\nCodice Lettore: {idLettore}";
                            pDestinatario.Range.Font.Bold = 1;
                            pDestinatario.Format.SpaceAfter = 20;
                            pDestinatario.Range.InsertParagraphAfter();

                            Paragraph pCorpo = doc.Content.Paragraphs.Add();
                            pCorpo.Range.Text = $"Con la presente si segnala che il prestito del libro \"{titoloLibro}\", " +
                                                $"avvenuto in data {dataInizio}, risulta SCADUTO ed è attualmente in ritardo di ben {giorniRitardo} giorni.\n\n" +
                                                $"Avendo superato il limite massimo di 30 giorni previsto dal nostro regolamento, " +
                                                $"Vi preghiamo di restituire il volume al più presto per evitare sanzioni o la sospensione del servizio.";
                            pCorpo.Range.Font.Bold = 0;
                            pCorpo.Range.Font.Size = 11;
                            pCorpo.Alignment = WdParagraphAlignment.wdAlignParagraphJustify;
                            pCorpo.Format.SpaceAfter = 30;
                            pCorpo.Range.InsertParagraphAfter();

                            Paragraph pFirma = doc.Content.Paragraphs.Add();
                            pFirma.Range.Text = "Cordiali saluti,\nLa Direzione della Biblioteca";
                            pFirma.Alignment = WdParagraphAlignment.wdAlignParagraphRight;
                            pFirma.Range.InsertParagraphAfter();

                            string percorsoCompleto = Path.Combine(cartellaDesktop, $"Sollecito_{idLettore}_{cognome}.docx");

                            object percorsoObj = percorsoCompleto;
                            doc.SaveAs2(ref percorsoObj, WdSaveFormat.wdFormatXMLDocument);

                            doc.Close(false);
                            lettereGenerate++;
                        }
                    }

                    MessageBox.Show($"Operazione completata!\nSono stati generati {lettereGenerate} file .docx nella cartella 'Solleciti_Biblioteca' sul Desktop.",
                                    "Successo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Errore nella creazione dei documenti Word: " + ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                if (wordApp != null)
                {
                     wordApp.Quit(false);
                }

            }
        }
    }
}
