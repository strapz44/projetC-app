using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace projetC_app
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ChargerEmployes();
            ChargerMateriels();
        }

        // EMPLOYÉS

        private void ChargerEmployes()
        {
            List<Employe> employes = ClassBDcs.SelectEmployes();

            dataGridView2.DataSource = null;
            dataGridView2.DataSource = employes;

            comboBox2.DataSource = employes;
            comboBox2.DisplayMember = "Nom";
            comboBox2.ValueMember = "IdEmploye";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Employe emp = new Employe(
                comboBox2.Text,
                textBox3.Text,
                textBox8.Text,
                textBox9.Text
            );

            ClassBDcs.AjouterEmploye(emp);
            MessageBox.Show("Employé ajouté !");
            ChargerEmployes();
        }

        //  MATÉRIEL 

        private void ChargerMateriels()
        {
            List<Materiel> materiels = ClassBDcs.SelectMateriel();

            comboBox3.DataSource = materiels;
            comboBox3.DisplayMember = "NomMat";
            comboBox3.ValueMember = "IdMateriel";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox3.SelectedValue == null)
                return;

            Materiel mat = new Materiel(
                textBox1.Text,
                textBox2.Text,
                dateTimePicker1.Value,
                textBox7.Text,
                Convert.ToInt32(comboBox3.SelectedValue)
            );

            ClassBDcs.AjouterMateriel(mat);
            MessageBox.Show("Matériel ajouté !");
            ChargerMateriels();
        }

        //  SUPPRESSION

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Fonction suppression à implémenter");
        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // on laisse vide volontairement
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void label7_Click(object sender, EventArgs e)
        {
        }

        private void label9_Click(object sender, EventArgs e)
        {
        }

        private void label14_Click(object sender, EventArgs e)
        {
        }
    }
}



