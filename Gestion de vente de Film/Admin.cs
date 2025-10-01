using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gestion_de_vente_de_Film
{
    public partial class Admin : Form
    {
        public Admin(string role)
        {
            
            InitializeComponent();
            if (role == "Employe") // 🔥 utiliser this.role
            {
                Utilisateur.Visible = false;
                Films.Visible = false;
            }

            this.Load += Admin_Load;

            
        }

        private void Admin_Load(object sender, EventArgs e)
        {
            LoadControl(new Control.Acceuil());
        }

        private void LoadControl(UserControl uc)
        {
            panelContainer.Controls.Clear();   // Vide le panel
            uc.Dock = DockStyle.Fill;          // S’adapte à la taille du panel
            panelContainer.Controls.Add(uc);   // Ajoute le UserControl
        }


        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadControl(new Control.Utilisateur());

        }

        private void Acceuil_Click(object sender, EventArgs e)
        {
            LoadControl(new Control.Acceuil());
        }

        private void Films_Click(object sender, EventArgs e)
        {
            LoadControl(new Control.Film());
        }

        private void Commande_Click(object sender, EventArgs e)
        {
            LoadControl(new Control.Commande());
        }

        private void panelContainer_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Deco_Click(object sender, EventArgs e)
        {
            this.Hide();

            // Ouvrir la fenêtre de Login
            Login login = new Login();
            login.Show();
        }
    }
}
