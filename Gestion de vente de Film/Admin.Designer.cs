namespace Gestion_de_vente_de_Film
{
    partial class Admin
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Admin));
            this.panel1 = new System.Windows.Forms.Panel();
            this.Deco = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.Commande = new System.Windows.Forms.Button();
            this.Films = new System.Windows.Forms.Button();
            this.Utilisateur = new System.Windows.Forms.Button();
            this.Acceuil = new System.Windows.Forms.Button();
            this.panelContainer = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(14)))), ((int)(((byte)(18)))));
            this.panel1.Controls.Add(this.Deco);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.pictureBox1);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // Deco
            // 
            resources.ApplyResources(this.Deco, "Deco");
            this.Deco.Name = "Deco";
            this.Deco.UseVisualStyleBackColor = true;
            this.Deco.Click += new System.EventHandler(this.Deco_Click);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Name = "label1";
            // 
            // pictureBox1
            // 
            resources.ApplyResources(this.pictureBox1, "pictureBox1");
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.Commande);
            this.panel2.Controls.Add(this.Films);
            this.panel2.Controls.Add(this.Utilisateur);
            this.panel2.Controls.Add(this.Acceuil);
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.Name = "panel2";
            // 
            // Commande
            // 
            resources.ApplyResources(this.Commande, "Commande");
            this.Commande.Name = "Commande";
            this.Commande.UseVisualStyleBackColor = true;
            this.Commande.Click += new System.EventHandler(this.Commande_Click);
            // 
            // Films
            // 
            resources.ApplyResources(this.Films, "Films");
            this.Films.Name = "Films";
            this.Films.UseVisualStyleBackColor = true;
            this.Films.Click += new System.EventHandler(this.Films_Click);
            // 
            // Utilisateur
            // 
            resources.ApplyResources(this.Utilisateur, "Utilisateur");
            this.Utilisateur.Name = "Utilisateur";
            this.Utilisateur.UseVisualStyleBackColor = true;
            this.Utilisateur.Click += new System.EventHandler(this.button1_Click);
            // 
            // Acceuil
            // 
            resources.ApplyResources(this.Acceuil, "Acceuil");
            this.Acceuil.Name = "Acceuil";
            this.Acceuil.UseVisualStyleBackColor = true;
            this.Acceuil.Click += new System.EventHandler(this.Acceuil_Click);
            // 
            // panelContainer
            // 
            this.panelContainer.Cursor = System.Windows.Forms.Cursors.Default;
            resources.ApplyResources(this.panelContainer, "panelContainer");
            this.panelContainer.Name = "panelContainer";
            this.panelContainer.Paint += new System.Windows.Forms.PaintEventHandler(this.panelContainer_Paint);
            // 
            // Admin
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelContainer);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Admin";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panelContainer;
        private System.Windows.Forms.Button Utilisateur;
        private System.Windows.Forms.Button Acceuil;
        private System.Windows.Forms.Button Deco;
        private System.Windows.Forms.Button Commande;
        private System.Windows.Forms.Button Films;
    }
}