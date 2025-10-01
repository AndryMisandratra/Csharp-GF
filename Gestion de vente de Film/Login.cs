using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Gestion_de_vente_de_Film
{
    public partial class Login : Form
    {
        SqlCommand cmd;
        SqlDataReader dr;
        SqlConnection cnx;
        public Login()
        {
            InitializeComponent();
            cnx = new SqlConnection();
            cnx.ConnectionString = @"Data Source=(LocalDB)\v11.0;AttachDbFilename= D:\L2 DA2I 2024_2025\C#\Projet\Gestion de vente de Film\Gestion de vente de Film\VenteFilm.mdf;Integrated Security=True";
        }

        private void PwrdShow_CheckedChanged(object sender, EventArgs e)
        {
            Pwrd_Users.PasswordChar = PwrdShow.Checked ? '\0' : '*';
        }

        private void Fermeture_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void Connect_Click(object sender, EventArgs e)
        {
            string username = Name_Users.Text.Trim();
            string password = Pwrd_Users.Text.Trim();

            try
            {
                cnx.Open();
                string query = @"SELECT Role 
                 FROM Users 
                 WHERE NameUsers COLLATE SQL_Latin1_General_CP1_CS_AS = @user 
                   AND Pwrd COLLATE SQL_Latin1_General_CP1_CS_AS = @pass";


                cmd = new SqlCommand(query, cnx);
                cmd.Parameters.AddWithValue("@user", username);
                cmd.Parameters.AddWithValue("@pass", password);
                dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    string role = dr["Role"].ToString();

                    MessageBox.Show("Bienvenue " + username +"!", "Connexion réussie",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.Hide();

                    Admin adminForm = new Admin(role);
                    adminForm.Show();
                }

                
                else
                {
                    MessageBox.Show("Nom d'utilisateur ou mot de passe incorrect !", "Erreur",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                dr.Close();
                cnx.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
                cnx.Close();

            }
        }
    }
}
    
