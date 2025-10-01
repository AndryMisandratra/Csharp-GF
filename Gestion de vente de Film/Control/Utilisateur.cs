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

namespace Gestion_de_vente_de_Film.Control
{
    public partial class Utilisateur : UserControl
    {
        SqlCommand cmd;
        SqlConnection cnx;
        
        public Utilisateur()
        {
            InitializeComponent();
            cnx = new SqlConnection();
            cnx.ConnectionString = @"Data Source=(LocalDB)\v11.0;AttachDbFilename=D:\L2 DA2I 2024_2025\C#\Projet\Gestion de vente de Film\Gestion de vente de Film\VenteFilm.mdf;Integrated Security=True";
            IdUtil.Visible = false;
            Afficher(); // afficher les utilisateurs dès l'ouverture
        }

        private void textBName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar)) { 
                e.Handled = true;
            }
        }

        private void effacerChamp(){
            IdUtil.Text = "";
            TextBName.Text = "";
            Txtpwds.Text = "";
            radioButton1.Checked = false;
            radioButton2.Checked = false;
        }

        private string choixrole(){
            if (radioButton1.Checked)
                return "Admin";
            else if (radioButton2.Checked)
                return "Employe";
            else
                return "";
        }

        private void Afficher()
        {
            try
            {
                cnx.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT IdUsers, NameUsers, Pwrd, Role FROM Users", cnx);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridViewUtil.DataSource = dt;
                cnx.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur affichage : " + ex.Message);
                cnx.Close();
            }
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            effacerChamp();
        }

        private void Ajout_Click(object sender, EventArgs e)
        {
            string role = choixrole();
            if (TextBName.Text == "" || Txtpwds.Text == "" || role =="")
            {
                MessageBox.Show("Remplisser tout les champs");
            }
            else
            {
                try
                {
                    cnx.Open();
                    String sql = "insert into  USERS (NameUsers, Pwrd, Role) values ('" + TextBName.Text + "','" + Txtpwds.Text + "','" + role + "')";
                    SqlCommand cmd = new SqlCommand(sql, cnx);
                    cmd.ExecuteNonQuery();
                    cnx.Close();
                    effacerChamp();
                    MessageBox.Show("Insertion Reussi");
                    Afficher();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }

        private void Bmodif_Click(object sender, EventArgs e)
        {
            if (dataGridViewUtil.CurrentRow != null)
            {
                int id = Convert.ToInt32(IdUtil.Text);
                string role = choixrole();

                if (IdUtil.Text == "" || TextBName.Text == "" || Txtpwds.Text == "" || role == "")
                {
                    MessageBox.Show("Remplissez tous les champs");
                    return;
                }

                try
                {
                    cnx.Open();
                    string sql = "UPDATE Users SET NameUsers=@name, Pwrd=@pwd, Role=@role WHERE IdUsers=@id";
                    cmd = new SqlCommand(sql, cnx);
                    cmd.Parameters.AddWithValue("@name", TextBName.Text);
                    cmd.Parameters.AddWithValue("@pwd", Txtpwds.Text);
                    cmd.Parameters.AddWithValue("@role", role);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    cnx.Close();
                    MessageBox.Show("Modification réussie !");
                    effacerChamp();
                    Afficher();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur modification : " + ex.Message);
                    cnx.Close();
                }
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner un utilisateur à modifier");
            }

        }

        private void Bdelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewUtil.CurrentRow != null)
            {
                

                if (IdUtil.Text == "")
                {
                    MessageBox.Show("Selectionné celui a supprimé");
                    return;
                }

                int id = Convert.ToInt32(IdUtil.Text);

                try
                {
                    cnx.Open();
                    string sql = "DELETE FROM Users WHERE IdUsers=@id";
                    cmd = new SqlCommand(sql, cnx);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    cnx.Close();

                    MessageBox.Show("Suppression réussie !");
                    effacerChamp();
                    Afficher();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur suppression : " + ex.Message);
                    cnx.Close();
                }
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner un utilisateur à supprimer");
            }

        }

        private void dataGridViewUtil_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewUtil.Rows[e.RowIndex];

                IdUtil.Text = row.Cells["IdUsers"].Value.ToString();
                TextBName.Text = row.Cells["NameUsers"].Value.ToString();
                Txtpwds.Text = row.Cells["Pwrd"].Value.ToString();

                string role = row.Cells["Role"].Value.ToString().Trim().ToLower();

                if (role == "admin")
                {
                    radioButton1.Checked = true;
                    radioButton2.Checked = false;
                }
                else if (role == "employe")
                {
                    radioButton1.Checked = false;
                    radioButton2.Checked = true;
                }
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Txtpwds_TextChanged(object sender, EventArgs e)
        {

        }

        private void TextBName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
