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
using System.Windows.Forms.DataVisualization.Charting;


namespace Gestion_de_vente_de_Film.Control
{
    public partial class Acceuil : UserControl
    {
        SqlCommand cmd;
        SqlConnection cnx;
        public Acceuil()
        {
            InitializeComponent();
            cnx = new SqlConnection();
            
            cnx.ConnectionString = @"Data Source=(LocalDB)\v11.0;AttachDbFilename=D:\L2 DA2I 2024_2025\C#\Projet\Gestion de vente de Film\Gestion de vente de Film\VenteFilm.mdf;Integrated Security=True";
            ChargerStatistiques();

        }

        private void ChargerStatistiques()
        {
            try
            {
                cnx.Open();

                // 1️⃣ Revenu du jour
                SqlCommand cmdJour = new SqlCommand(@"
            SELECT ISNULL(SUM(d.PrixTotal),0) 
            FROM [DETAIL_COMMANDE] d
            JOIN COMMANDES c ON d.IdCommande = c.IdCommande
            WHERE CONVERT(date, c.DateCommande) = CONVERT(date, GETDATE());", cnx);
                lblRevenueJour.Text = "Revenue du jour :\n      " + cmdJour.ExecuteScalar().ToString() + " Ar";

                // 2️⃣ Revenu du mois
                SqlCommand cmdMois = new SqlCommand(@"
            SELECT ISNULL(SUM(d.PrixTotal),0) 
            FROM [DETAIL_COMMANDE] d
            JOIN COMMANDES c ON d.IdCommande = c.IdCommande
            WHERE MONTH(c.DateCommande) = MONTH(GETDATE()) 
              AND YEAR(c.DateCommande) = YEAR(GETDATE());", cnx);
                lblRevenueMois.Text = "Revenue du mois :\n      " + cmdMois.ExecuteScalar().ToString() + " Ar";

                // 3️⃣ Nombre de ventes aujourd’hui
                SqlCommand cmdVente = new SqlCommand(@"
            SELECT COUNT(*) 
            FROM COMMANDES 
            WHERE CONVERT(date, DateCommande) = CONVERT(date, GETDATE());", cnx);
                lblNbVente.Text = "Ventes du jour :\n      " + cmdVente.ExecuteScalar().ToString();

                // 4️⃣ Remplir le graphique avec la semaine en cours
                SqlCommand cmdGraph = new SqlCommand(@"
            SELECT DATENAME(weekday, c.DateCommande) AS JourSemaine, 
                   SUM(d.PrixTotal) AS Revenue
            FROM [DETAIL_COMMANDE] d
            JOIN COMMANDES c ON d.IdCommande = c.IdCommande
            WHERE DATEPART(week, c.DateCommande) = DATEPART(week, GETDATE())
              AND YEAR(c.DateCommande) = YEAR(GETDATE())
            GROUP BY DATENAME(weekday, c.DateCommande), DATEPART(weekday, c.DateCommande)
            ORDER BY DATEPART(weekday, c.DateCommande);", cnx);

                SqlDataReader dr = cmdGraph.ExecuteReader();
                chartVenteJour.Series.Clear();
                Series serie = new Series("Revenue");
                serie.ChartType = SeriesChartType.Column;

                // Ajout des jours avec les revenus
                while (dr.Read())
                {
                    string jour = dr["JourSemaine"].ToString();
                    int revenu = Convert.ToInt32(dr["Revenue"]);
                    serie.Points.AddXY(jour, revenu);
                }
                dr.Close();

                chartVenteJour.Series.Add(serie);

                cnx.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur stats : " + ex.Message);
                cnx.Close();
            }
        }




        private void chart1_Click(object sender, EventArgs e)
        {

        }

        private void Acceuil_Load(object sender, EventArgs e)
        {

        }
    }
}
