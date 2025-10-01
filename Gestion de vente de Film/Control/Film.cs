using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace Gestion_de_vente_de_Film.Control
{
    public partial class Film : UserControl
    {
        SqlCommand cmd;
        SqlConnection cnx;

        public Film()
        {
            InitializeComponent();
            // Initialiser la connexion
            cnx = new SqlConnection();
            cnx.ConnectionString = @"Data Source=(LocalDB)\v11.0;AttachDbFilename= D:\L2 DA2I 2024_2025\C#\Projet\Gestion de vente de Film\Gestion de vente de Film\VenteFilm.mdf;Integrated Security=True";

            // Ajouter les types de film dans le ComboBox
            comboTypeFilm.Items.AddRange(new string[] { "Manga", "Drama", "Long-metrage", "Serie" });
            numericNbSaisons.Value = 1;

            IdFilms.Visible = false;
            // Charger les films dans le DataGridView
            Afficher();
        }

        private void effacerChamp()
        {
            // Réinitialiser uniquement les champs d'entrée utilisateur
            if (IdFilms != null)
                IdFilms.Text = "";

            if (TxtTitre != null)
                TxtTitre.Text = "";

            if (comboTypeFilm != null)
            {
                // Décocher la sélection sans déclencher d'événement
                comboTypeFilm.SelectedIndex = -1;
            }

            if (numericNbSaisons != null)
            {
                numericNbSaisons.Value = 1;
                numericNbSaisons.Enabled = true; // Assurez-vous qu'il est activé
            }
        }


        private void Afficher()
        {
            try
            {
                if (cnx.State == ConnectionState.Closed)
                    cnx.Open();

                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Films", cnx);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridViewFilm.DataSource = dt;
                cnx.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur affichage : " + ex.Message);
            }
        }

        private void Film_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewFilm.Rows[e.RowIndex];
                IdFilms.Text = row.Cells["IdFilm"].Value.ToString();
                TxtTitre.Text = row.Cells["Titre"].Value.ToString();
                comboTypeFilm.SelectedItem = row.Cells["TypeFilm"].Value.ToString();
                numericNbSaisons.Value = (row.Cells["TypeFilm"].Value.ToString() != "Long-metrage")
                    ? Convert.ToInt32(row.Cells["NbSaisons"].Value)
                    : 1;
            }
        }

        private void BAnnule_Click(object sender, EventArgs e)
        {
            effacerChamp();
        }

        private void Bmodif_Click(object sender, EventArgs e)
        {
            if (dataGridViewFilm.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridViewFilm.CurrentRow.Cells["IdFilm"].Value);
                string titre = TxtTitre.Text.Trim();
                string type = comboTypeFilm.SelectedItem.ToString();
                int nbSaisons = (type != "Long-metrage") ? (int)numericNbSaisons.Value : 1;

                int prix = 0;
                switch (type)
                {
                    case "Manga":
                        prix = 1000;
                        break;
                    case "Drama":
                        prix = 1500;
                        break;
                    case "Serie":
                        prix = 1500;
                        break;
                    case "Long-metrage":
                        prix = 500;
                        break;
                    default:
                        prix = 0;
                        break;
                }

                cnx.Open();
                string sql = "UPDATE Films SET Titre=@titre, TypeFilm=@type, NbSaisons=@nb, PrixUnitaire=@prix WHERE IdFilm=@id";
                cmd = new SqlCommand(sql, cnx);
                cmd.Parameters.AddWithValue("@titre", titre);
                cmd.Parameters.AddWithValue("@type", type);
                cmd.Parameters.AddWithValue("@nb", nbSaisons);
                cmd.Parameters.AddWithValue("@prix", prix);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                cnx.Close();

                MessageBox.Show("Film modifié !");
                Afficher();
                effacerChamp();
            }

        }

        private void Bdelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewFilm.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridViewFilm.CurrentRow.Cells["IdFilm"].Value);

                cnx.Open();
                string sql = "DELETE FROM Films WHERE IdFilm=@id";
                cmd = new SqlCommand(sql, cnx);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                cnx.Close();

                MessageBox.Show("Film supprimé !");
                    
                Afficher();
                effacerChamp();
            }
        }

        private void Ajout_Click(object sender, EventArgs e)
        {
            if (TxtTitre.Text == "" || comboTypeFilm.SelectedIndex == -1)
            {
                MessageBox.Show("Remplissez tous les champs !");
                return;
            }

            string titre = TxtTitre.Text.Trim();
            string type = comboTypeFilm.SelectedItem.ToString();
            int nbSaisons = (type != "Long-metrage") ? (int)numericNbSaisons.Value : 1;

            int prix = 0;
            switch (type)
            {
                case "Manga": prix = 1000; break;
                case "Drama": prix = 1500; break;
                case "Serie": prix = 1500; break;
                case "Long-metrage": prix = 500; break;
            }

            cnx.Open();

            string sql = "INSERT INTO Films (Titre, TypeFilm, NbSaisons, PrixUnitaire) " +
                            "VALUES (@titre, @type, @nb, @prix)";
            using (cmd = new SqlCommand(sql, cnx))
            {
                cmd.Parameters.AddWithValue("@titre", titre);
                cmd.Parameters.AddWithValue("@type", type);
                cmd.Parameters.AddWithValue("@nb", nbSaisons);
                cmd.Parameters.AddWithValue("@prix", prix);

                cmd.ExecuteNonQuery();
            }

            cnx.Close();

            MessageBox.Show("Film ajouté !");
            Afficher();
            effacerChamp();
            

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void comboTypeFilm_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboTypeFilm.SelectedItem.ToString() == "Long-metrage")
            {
                numericNbSaisons.Value = 1;
                numericNbSaisons.Enabled = false;
            }
            else
            {
                numericNbSaisons.Enabled = true;
                numericNbSaisons.Value = 1;
            }
        }

        private void TxtTitre_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
