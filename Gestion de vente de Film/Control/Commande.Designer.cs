namespace Gestion_de_vente_de_Film.Control
{
    partial class Commande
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
            this.dataGridViewCommande = new System.Windows.Forms.DataGridView();
            this.dataGridViewPannier = new System.Windows.Forms.DataGridView();
            this.Recherche = new System.Windows.Forms.TextBox();
            this.NomClient = new System.Windows.Forms.TextBox();
            this.Filtre = new System.Windows.Forms.Button();
            this.Facturation = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.Retirer = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCommande)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPannier)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewCommande
            // 
            this.dataGridViewCommande.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewCommande.Location = new System.Drawing.Point(49, 119);
            this.dataGridViewCommande.Name = "dataGridViewCommande";
            this.dataGridViewCommande.Size = new System.Drawing.Size(674, 394);
            this.dataGridViewCommande.TabIndex = 0;
            this.dataGridViewCommande.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewCommande_CellContentClick);
            // 
            // dataGridViewPannier
            // 
            this.dataGridViewPannier.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewPannier.Location = new System.Drawing.Point(745, 119);
            this.dataGridViewPannier.Name = "dataGridViewPannier";
            this.dataGridViewPannier.Size = new System.Drawing.Size(518, 394);
            this.dataGridViewPannier.TabIndex = 1;
            this.dataGridViewPannier.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // Recherche
            // 
            this.Recherche.Location = new System.Drawing.Point(49, 86);
            this.Recherche.Name = "Recherche";
            this.Recherche.Size = new System.Drawing.Size(339, 20);
            this.Recherche.TabIndex = 2;
            // 
            // NomClient
            // 
            this.NomClient.Location = new System.Drawing.Point(824, 87);
            this.NomClient.Name = "NomClient";
            this.NomClient.Size = new System.Drawing.Size(233, 20);
            this.NomClient.TabIndex = 3;
            // 
            // Filtre
            // 
            this.Filtre.Location = new System.Drawing.Point(389, 84);
            this.Filtre.Name = "Filtre";
            this.Filtre.Size = new System.Drawing.Size(90, 23);
            this.Filtre.TabIndex = 4;
            this.Filtre.Text = "Rechercher";
            this.Filtre.UseVisualStyleBackColor = true;
            this.Filtre.Click += new System.EventHandler(this.Filtre_Click);
            // 
            // Facturation
            // 
            this.Facturation.Location = new System.Drawing.Point(1157, 519);
            this.Facturation.Name = "Facturation";
            this.Facturation.Size = new System.Drawing.Size(90, 23);
            this.Facturation.TabIndex = 5;
            this.Facturation.Text = "Facturée";
            this.Facturation.UseVisualStyleBackColor = true;
            this.Facturation.Click += new System.EventHandler(this.Facturation_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(742, 90);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "Nom Client :";
            // 
            // Retirer
            // 
            this.Retirer.Location = new System.Drawing.Point(786, 519);
            this.Retirer.Name = "Retirer";
            this.Retirer.Size = new System.Drawing.Size(90, 23);
            this.Retirer.TabIndex = 7;
            this.Retirer.Text = "Retirer";
            this.Retirer.UseVisualStyleBackColor = true;
            this.Retirer.Click += new System.EventHandler(this.Retirer_Click);
            // 
            // Commande
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.Controls.Add(this.Retirer);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Facturation);
            this.Controls.Add(this.Filtre);
            this.Controls.Add(this.NomClient);
            this.Controls.Add(this.Recherche);
            this.Controls.Add(this.dataGridViewPannier);
            this.Controls.Add(this.dataGridViewCommande);
            this.Name = "Commande";
            this.Size = new System.Drawing.Size(1366, 635);
            this.Load += new System.EventHandler(this.Commande_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCommande)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPannier)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewCommande;
        private System.Windows.Forms.DataGridView dataGridViewPannier;
        private System.Windows.Forms.TextBox Recherche;
        private System.Windows.Forms.TextBox NomClient;
        private System.Windows.Forms.Button Filtre;
        private System.Windows.Forms.Button Facturation;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button Retirer;
    }
}
