namespace Gestion_de_vente_de_Film.Control
{
    partial class Acceuil
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.chartVenteJour = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblRevenueJour = new System.Windows.Forms.Label();
            this.lblRevenueMois = new System.Windows.Forms.Label();
            this.lblNbVente = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.chartVenteJour)).BeginInit();
            this.SuspendLayout();
            // 
            // chartVenteJour
            // 
            chartArea1.Name = "ChartArea1";
            this.chartVenteJour.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartVenteJour.Legends.Add(legend1);
            this.chartVenteJour.Location = new System.Drawing.Point(244, 261);
            this.chartVenteJour.Name = "chartVenteJour";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartVenteJour.Series.Add(series1);
            this.chartVenteJour.Size = new System.Drawing.Size(869, 300);
            this.chartVenteJour.TabIndex = 0;
            this.chartVenteJour.Text = "chart1";
            this.chartVenteJour.Click += new System.EventHandler(this.chart1_Click);
            // 
            // lblRevenueJour
            // 
            this.lblRevenueJour.AutoSize = true;
            this.lblRevenueJour.Location = new System.Drawing.Point(340, 101);
            this.lblRevenueJour.Name = "lblRevenueJour";
            this.lblRevenueJour.Size = new System.Drawing.Size(13, 13);
            this.lblRevenueJour.TabIndex = 4;
            this.lblRevenueJour.Text = "0";
            // 
            // lblRevenueMois
            // 
            this.lblRevenueMois.AutoSize = true;
            this.lblRevenueMois.Location = new System.Drawing.Point(641, 101);
            this.lblRevenueMois.Name = "lblRevenueMois";
            this.lblRevenueMois.Size = new System.Drawing.Size(13, 13);
            this.lblRevenueMois.TabIndex = 5;
            this.lblRevenueMois.Text = "0";
            // 
            // lblNbVente
            // 
            this.lblNbVente.AutoSize = true;
            this.lblNbVente.Location = new System.Drawing.Point(1009, 101);
            this.lblNbVente.Name = "lblNbVente";
            this.lblNbVente.Size = new System.Drawing.Size(13, 13);
            this.lblNbVente.TabIndex = 6;
            this.lblNbVente.Text = "0";
            // 
            // Acceuil
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.HighlightText;
            this.Controls.Add(this.lblNbVente);
            this.Controls.Add(this.lblRevenueMois);
            this.Controls.Add(this.lblRevenueJour);
            this.Controls.Add(this.chartVenteJour);
            this.Name = "Acceuil";
            this.Size = new System.Drawing.Size(1366, 635);
            this.Load += new System.EventHandler(this.Acceuil_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chartVenteJour)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chartVenteJour;
        private System.Windows.Forms.Label lblRevenueJour;
        private System.Windows.Forms.Label lblRevenueMois;
        private System.Windows.Forms.Label lblNbVente;
    }
}
