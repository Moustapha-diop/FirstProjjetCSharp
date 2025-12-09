using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        List<Personne> List_Personnes=new List<Personne>();
        public Form1()
        {
            InitializeComponent();
            this.dataGridView1.CellClick += new DataGridViewCellEventHandler(this.dataGridView1_CellClick);
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            cmbClasse.SelectedIndex = 0;
            this.load_table();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            Personne P=new Personne();
            P.Prenom = txtPrenom.Text;
            P.Nom = txtNom.Text;
            P.Age=int.Parse(txtAge.Text);
            P.Sexe = (rbFemme.Checked == true) ? "Femme" : "Homme";
            String tmp = "";
            if (cbFR.Checked)
            {
                tmp += " FR";
            }
            if (cbEN.Checked)
            {
                tmp += " EN";
            }
            if (cbESP.Checked)
            {
                tmp += " ESP";
            }
            if (cbAR.Checked)
            {
                tmp += " AR";
            }
            P.Langue = tmp;
            P.Classe = cmbClasse.Text;
            P.Id = List_Personnes.Count+1;
            List_Personnes.Add(P);
            MessageBox.Show("Personne ajouté","Enregistrement",MessageBoxButtons.OK,MessageBoxIcon.Information);
            this.vider();
            this.load_table();
            

        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            this.vider();
        }
        private void vider()
        {
            txtPrenom.Text = String.Empty;
            txtNom.Text = String.Empty;
            txtAge.Text = String.Empty;
            rbFemme.Checked = false;
            rbHomme.Checked = false;
            cbFR.Checked = false;
            cbEN.Checked = false;
            cbAR.Checked = false;
            cbESP.Checked = false;

            cmbClasse.SelectedIndex = 0;

        }

        private void load_table()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = List_Personnes;
        }

        

        private void btnFermer_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex > 0)
            {
                MessageBox.Show("test");
            }
        }
    }
}
