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
using System.Drawing.Printing;	

namespace Gestion_de_vente_de_Film.Control
{
    public partial class Commande : UserControl
    {
        SqlCommand cmd;
        SqlConnection cnx;
        public Commande()
        {
            InitializeComponent();
            ColonneCommande();
            cnx = new SqlConnection();
            cnx.ConnectionString = @"Data Source=(LocalDB)\v11.0;AttachDbFilename=D:\L2 DA2I 2024_2025\C#\Projet\Gestion de vente de Film\Gestion de vente de Film\VenteFilm.mdf;Integrated Security=True";
            ChargerFilms();
            dataGridViewPannier.AllowUserToAddRows = false;
            
        }

        private void Commande_Load(object sender, EventArgs e)
        {

        }

        private void AfficherFilms(DataTable dt)
        {
            dataGridViewCommande.Rows.Clear();

            foreach (DataRow row in dt.Rows)
            {
                int idFilm = Convert.ToInt32(row["IdFilm"]);
                string titre = row["Titre"].ToString();
                string type = row["TypeFilm"].ToString();
                int nbSaisons = Convert.ToInt32(row["NbSaisons"]);
                int prix = Convert.ToInt32(row["PrixUnitaire"]);

                dataGridViewCommande.Rows.Add(idFilm, titre, type, nbSaisons, prix, "Ajouter");
            }
        }

        private void ColonneCommande()
        {
            // Initialisation - ex : dans le constructeur
            dataGridViewPannier.Columns.Clear();
            dataGridViewPannier.Columns.Add("IdFilmPanier", "IdFilm");
            dataGridViewPannier.Columns["IdFilmPanier"].Visible = false;
            dataGridViewPannier.Columns.Add("Titre", "Titre");
            dataGridViewPannier.Columns.Add("TypeFilm", "Type");
            dataGridViewPannier.Columns.Add("Quantite", "Quantité");
            dataGridViewPannier.Columns.Add("PrixUnitaire", "Prix Unitaire");
            dataGridViewPannier.Columns["PrixUnitaire"].Visible = false;
            dataGridViewPannier.Columns.Add("PrixTotal", "Prix Total");

        }


        private void ChargerFilms()
        {
            try
            {
                cnx.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT IdFilm, Titre, TypeFilm, NbSaisons, PrixUnitaire FROM Films", cnx);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridViewCommande.DataSource = dt;

                if (!dataGridViewCommande.Columns.Contains("Action"))
                {
                    DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
                    btn.Name = "Action";
                    btn.HeaderText = "Action";
                    btn.Text = "Ajouter";
                    btn.UseColumnTextForButtonValue = true;
                    dataGridViewCommande.Columns.Add(btn);
                }

                cnx.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur chargement films : " + ex.Message);
                cnx.Close();
            }
        }

       private void AjouterAuPanier_Unbound(int idFilm, string titre, string type, int prixUnitaire, int nbSaisons)
        {
            // Cherche si le film est déjà dans le panier
            foreach (DataGridViewRow row in dataGridViewPannier.Rows)
            {
                var cellVal = row.Cells["IdFilmPanier"].Value;
                if (cellVal != null && cellVal != DBNull.Value && Convert.ToInt32(cellVal) == idFilm)
                {
                    int q = 1;
                    var qCell = row.Cells["Quantite"].Value;
                    if (qCell != null)
                    {
                        int.TryParse(qCell.ToString(), out q);
                    }

                    // Vérifie que la quantité ne dépasse pas le nombre de saisons
                    if (q < nbSaisons)
                    {
                        q++;
                        row.Cells["Quantite"].Value = q;
                        row.Cells["PrixTotal"].Value = q * prixUnitaire;
                    }
                    else
                    {
                        MessageBox.Show("Vous ne pouvez pas dépasser "+nbSaisons+" pour ce film !");
                    }

                    return; // fin de la méthode
                }
            }

            // Si le film n'était pas déjà dans le panier, on l'ajoute avec quantité = 1
            dataGridViewPannier.Rows.Add(idFilm, titre, type, 1, prixUnitaire, prixUnitaire);
        }




        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dataGridViewCommande.Columns["Action"].Index)
            {
                int idFilm = Convert.ToInt32(dataGridViewCommande.Rows[e.RowIndex].Cells["IdFilm"].Value);
                string titre = dataGridViewCommande.Rows[e.RowIndex].Cells["Titre"].Value.ToString();
                string type = dataGridViewCommande.Rows[e.RowIndex].Cells["TypeFilm"].Value.ToString();
                int nbSaisons = Convert.ToInt32(dataGridViewCommande.Rows[e.RowIndex].Cells["NbSaisons"].Value);
                int prixUnitaire = Convert.ToInt32(dataGridViewCommande.Rows[e.RowIndex].Cells["PrixUnitaire"].Value);

                AjouterAuPanier_Unbound(idFilm, titre, type, prixUnitaire, nbSaisons);

            }
        }

        private void dataGridViewCommande_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dataGridViewCommande.Columns["Action"].Index)
            {
                int idFilm = Convert.ToInt32(dataGridViewCommande.Rows[e.RowIndex].Cells["IdFilm"].Value);
                string titre = dataGridViewCommande.Rows[e.RowIndex].Cells["Titre"].Value.ToString();
                string type = dataGridViewCommande.Rows[e.RowIndex].Cells["TypeFilm"].Value.ToString();
                int prixUnitaire = Convert.ToInt32(dataGridViewCommande.Rows[e.RowIndex].Cells["PrixUnitaire"].Value);
                int nbSaisons = Convert.ToInt32(dataGridViewCommande.Rows[e.RowIndex].Cells["NbSaisons"].Value);

                AjouterAuPanier_Unbound(idFilm, titre, type, prixUnitaire, nbSaisons);

            }
        }

        private void Retirer_Click(object sender, EventArgs e)
        {
            if (dataGridViewPannier.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in dataGridViewPannier.SelectedRows)
                {
                    if (!row.IsNewRow) // pour éviter d'essayer de supprimer la ligne vide
                    {
                        dataGridViewPannier.Rows.Remove(row);
                    }
                }
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner un film à retirer !");
            }
        }

        private void Filtre_Click(object sender, EventArgs e)
        {
            string recherche = Recherche.Text.Trim();

            if (string.IsNullOrEmpty(recherche))
            {
                MessageBox.Show("Le champ de recherche est vide !");
                // Affiche tous les films si le champ est vide
                ChargerFilms();
                return;
            }

            try
            {
                cnx.Open();
                string sql = "SELECT Titre, TypeFilm, NbSaisons, PrixUnitaire, IdFilm FROM Films WHERE Titre LIKE @titre";
                cmd = new SqlCommand(sql, cnx);
                cmd.Parameters.AddWithValue("@titre", "%" + recherche + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridViewCommande.DataSource = dt;

                // Forcer l'ordre des colonnes
                dataGridViewCommande.Columns["IdFilm"].DisplayIndex = 0;
                dataGridViewCommande.Columns["Titre"].DisplayIndex = 1;
                dataGridViewCommande.Columns["TypeFilm"].DisplayIndex = 2;
                dataGridViewCommande.Columns["NbSaisons"].DisplayIndex = 3;
                dataGridViewCommande.Columns["PrixUnitaire"].DisplayIndex = 4;

                // Ajouter bouton Action à la dernière position
                if (!dataGridViewCommande.Columns.Contains("Action"))
                {
                    DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
                    btn.Name = "Action";
                    btn.HeaderText = "Action";
                    btn.Text = "Ajouter";
                    btn.UseColumnTextForButtonValue = true;
                    btn.DisplayIndex = 5;
                    dataGridViewCommande.Columns.Add(btn);
                }


                cnx.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur recherche : " + ex.Message);
                cnx.Close();
            }
        }

        

        private void GenererPDF(int idCommande)
        {
            try
            {
                // 1️⃣ Charger les infos commande
                string sqlCommande = "SELECT NomClient, DateCommande FROM Commandes WHERE IdCommande = @idCmd";
                SqlCommand cmdCommande = new SqlCommand(sqlCommande, cnx);
                cmdCommande.Parameters.AddWithValue("@idCmd", idCommande);

                cnx.Open();
                SqlDataReader reader = cmdCommande.ExecuteReader();
                string nomClient = "";
                DateTime dateCommande = DateTime.Now;

                if (reader.Read())
                {
                    nomClient = reader["NomClient"].ToString();
                    dateCommande = Convert.ToDateTime(reader["DateCommande"]);
                }
                reader.Close();

                // 2️⃣ Charger les détails
                string sqlDetails = @"
                    SELECT F.Titre, F.TypeFilm, D.Quantite, F.PrixUnitaire, D.PrixTotal
                    FROM DETAIL_COMMANDE D
                    INNER JOIN FILMS F ON D.IdFilm = F.IdFilm
                    WHERE D.IdCommande = @idCmd";

                SqlDataAdapter da = new SqlDataAdapter(sqlDetails, cnx);
                da.SelectCommand.Parameters.AddWithValue("@idCmd", idCommande);
                DataTable dtDetails = new DataTable();
                da.Fill(dtDetails);

                cnx.Close();

                // 3️⃣ Créer le document PDF via PrintDocument
                PrintDocument doc = new PrintDocument();
                doc.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                doc.PrinterSettings.PrintFileName = "Facture_Commande_"+idCommande+".pdf";
                doc.PrinterSettings.PrintToFile = true;

                int yPos = 100;
                Font font = new Font("Arial", 12);

                doc.PrintPage += (s, e) =>
                {
                    e.Graphics.DrawString("FACTURE DE COMMANDE", new Font("Arial", 16, FontStyle.Bold), Brushes.Black, 250, 50);
                    e.Graphics.DrawString("Commande N°: "+idCommande, font, Brushes.Black, 50, yPos); yPos += 30;
                    e.Graphics.DrawString("Client: "+nomClient, font, Brushes.Black, 50, yPos); yPos += 30;
                    e.Graphics.DrawString("Date: "+dateCommande, font, Brushes.Black, 50, yPos); yPos += 40;

                    // En-tête tableau
                    e.Graphics.DrawString("Titre", font, Brushes.Black, 50, yPos);
                    e.Graphics.DrawString("Type", font, Brushes.Black, 250, yPos);
                    e.Graphics.DrawString("Qté", font, Brushes.Black, 400, yPos);
                    e.Graphics.DrawString("Prix U.", font, Brushes.Black, 450, yPos);
                    e.Graphics.DrawString("Total", font, Brushes.Black, 550, yPos);
                    yPos += 30;

                    int totalGeneral = 0;
                    foreach (DataRow row in dtDetails.Rows)
                    {
                        e.Graphics.DrawString(row["Titre"].ToString(), font, Brushes.Black, 50, yPos);
                        e.Graphics.DrawString(row["TypeFilm"].ToString(), font, Brushes.Black, 250, yPos);
                        e.Graphics.DrawString(row["Quantite"].ToString(), font, Brushes.Black, 400, yPos);
                        e.Graphics.DrawString(row["PrixUnitaire"].ToString(), font, Brushes.Black, 450, yPos);
                        e.Graphics.DrawString(row["PrixTotal"].ToString(), font, Brushes.Black, 550, yPos);

                        totalGeneral += Convert.ToInt32(row["PrixTotal"]);
                        yPos += 25;
                    }

                    yPos += 30;
                    e.Graphics.DrawString("TOTAL GENERAL : "+totalGeneral+" Ar", new Font("Arial", 14, FontStyle.Bold), Brushes.Black, 400, yPos);
                };

                doc.Print();

                MessageBox.Show("Facture PDF générée avec succès !");
            }
            catch (Exception ex)
            {
                cnx.Close();
                MessageBox.Show("Erreur génération PDF : " + ex.Message);
            }
        }


        private void Facturation_Click(object sender, EventArgs e)
        {
            if (NomClient.Text.Trim() == "")
            {
                MessageBox.Show("Veuillez entrer le nom du client !");
                return;
            }

            if (dataGridViewPannier.Rows.Count == 0)
            {
                MessageBox.Show("Le panier est vide !");
                return;
            }

            try
            {
                cnx.Open();
                SqlTransaction transaction = cnx.BeginTransaction();

                // 1️⃣ Insérer la commande principale
                string sqlCommande = "INSERT INTO Commandes (NomClient, DateCommande) VALUES (@nomClient, GETDATE()); SELECT SCOPE_IDENTITY();";
                SqlCommand cmdCommande = new SqlCommand(sqlCommande, cnx, transaction);
                cmdCommande.Parameters.AddWithValue("@nomClient", NomClient.Text.Trim());

                // SCOPE_IDENTITY() renvoie decimal -> conversion nécessaire
                int idCommande = Convert.ToInt32(cmdCommande.ExecuteScalar());

                // 2️⃣ Insérer chaque film dans DETAIL_COMMANDE
                foreach (DataGridViewRow row in dataGridViewPannier.Rows)
                {
                    if (row.IsNewRow) continue; // sécurité

                    int idFilm = Convert.ToInt32(row.Cells["IdFilmPanier"].Value);
                    int quantite = Convert.ToInt32(row.Cells["Quantite"].Value);
                    int prixTotal = Convert.ToInt32(row.Cells["PrixTotal"].Value);

                    string sqlDetail = "INSERT INTO DETAIL_COMMANDE (IdCommande, IdFilm, Quantite, PrixTotal) VALUES (@idCmd, @idFilm, @q, @prix)";
                    SqlCommand cmdDetail = new SqlCommand(sqlDetail, cnx, transaction);
                    cmdDetail.Parameters.AddWithValue("@idCmd", idCommande);
                    cmdDetail.Parameters.AddWithValue("@idFilm", idFilm);
                    cmdDetail.Parameters.AddWithValue("@q", quantite);
                    cmdDetail.Parameters.AddWithValue("@prix", prixTotal);
                    cmdDetail.ExecuteNonQuery();
                }

                // 3️⃣ Valider la transaction
                transaction.Commit();
                cnx.Close();

                MessageBox.Show("Commande enregistrée !");
                GenererPDF(idCommande); // tu génères ensuite le PDF

                dataGridViewPannier.Rows.Clear();
                NomClient.Clear();
            }
            catch (Exception ex)
            {
                cnx.Close();
                MessageBox.Show("Erreur facturation : " + ex.Message);
            }
        }

        
    }
}
