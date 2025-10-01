namespace Gestion_de_vente_de_Film.Control
{
    partial class Film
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
            this.TxtTitre = new System.Windows.Forms.TextBox();
            this.comboTypeFilm = new System.Windows.Forms.ComboBox();
            this.numericNbSaisons = new System.Windows.Forms.NumericUpDown();
            this.BAnnule = new System.Windows.Forms.Button();
            this.Bmodif = new System.Windows.Forms.Button();
            this.Bdelete = new System.Windows.Forms.Button();
            this.Ajout = new System.Windows.Forms.Button();
            this.dataGridViewFilm = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.IdFilms = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.numericNbSaisons)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewFilm)).BeginInit();
            this.SuspendLayout();
            // 
            // TxtTitre
            // 
            this.TxtTitre.Location = new System.Drawing.Point(282, 241);
            this.TxtTitre.Name = "TxtTitre";
            this.TxtTitre.Size = new System.Drawing.Size(236, 20);
            this.TxtTitre.TabIndex = 0;
            this.TxtTitre.TextChanged += new System.EventHandler(this.TxtTitre_TextChanged);
            // 
            // comboTypeFilm
            // 
            this.comboTypeFilm.FormattingEnabled = true;
            this.comboTypeFilm.Location = new System.Drawing.Point(282, 287);
            this.comboTypeFilm.Name = "comboTypeFilm";
            this.comboTypeFilm.Size = new System.Drawing.Size(236, 21);
            this.comboTypeFilm.TabIndex = 1;
            this.comboTypeFilm.SelectedIndexChanged += new System.EventHandler(this.comboTypeFilm_SelectedIndexChanged);
            // 
            // numericNbSaisons
            // 
            this.numericNbSaisons.Location = new System.Drawing.Point(284, 337);
            this.numericNbSaisons.Name = "numericNbSaisons";
            this.numericNbSaisons.Size = new System.Drawing.Size(120, 20);
            this.numericNbSaisons.TabIndex = 2;
            this.numericNbSaisons.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
            // 
            // BAnnule
            // 
            this.BAnnule.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.BAnnule.Location = new System.Drawing.Point(516, 407);
            this.BAnnule.Name = "BAnnule";
            this.BAnnule.Size = new System.Drawing.Size(71, 33);
            this.BAnnule.TabIndex = 15;
            this.BAnnule.Text = "Annuler";
            this.BAnnule.UseVisualStyleBackColor = true;
            this.BAnnule.Click += new System.EventHandler(this.BAnnule_Click);
            // 
            // Bmodif
            // 
            this.Bmodif.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.Bmodif.Location = new System.Drawing.Point(284, 407);
            this.Bmodif.Name = "Bmodif";
            this.Bmodif.Size = new System.Drawing.Size(94, 33);
            this.Bmodif.TabIndex = 14;
            this.Bmodif.Text = "Modifier";
            this.Bmodif.UseVisualStyleBackColor = true;
            this.Bmodif.Click += new System.EventHandler(this.Bmodif_Click);
            // 
            // Bdelete
            // 
            this.Bdelete.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.Bdelete.Location = new System.Drawing.Point(404, 407);
            this.Bdelete.Name = "Bdelete";
            this.Bdelete.Size = new System.Drawing.Size(87, 33);
            this.Bdelete.TabIndex = 13;
            this.Bdelete.Text = "Supprimer";
            this.Bdelete.UseVisualStyleBackColor = true;
            this.Bdelete.Click += new System.EventHandler(this.Bdelete_Click);
            // 
            // Ajout
            // 
            this.Ajout.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.Ajout.Location = new System.Drawing.Point(194, 407);
            this.Ajout.Name = "Ajout";
            this.Ajout.Size = new System.Drawing.Size(71, 33);
            this.Ajout.TabIndex = 12;
            this.Ajout.Text = "Ajouter";
            this.Ajout.UseVisualStyleBackColor = true;
            this.Ajout.Click += new System.EventHandler(this.Ajout_Click);
            // 
            // dataGridViewFilm
            // 
            this.dataGridViewFilm.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.dataGridViewFilm.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewFilm.GridColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dataGridViewFilm.Location = new System.Drawing.Point(678, 227);
            this.dataGridViewFilm.Name = "dataGridViewFilm";
            this.dataGridViewFilm.Size = new System.Drawing.Size(590, 213);
            this.dataGridViewFilm.TabIndex = 16;
            this.dataGridViewFilm.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(215, 242);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(51, 19);
            this.label1.TabIndex = 17;
            this.label1.Text = "Titre :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(215, 287);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(51, 19);
            this.label2.TabIndex = 18;
            this.label2.Text = "Type :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(215, 338);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 19);
            this.label3.TabIndex = 19;
            this.label3.Text = "Saison :";
            // 
            // IdFilms
            // 
            this.IdFilms.Location = new System.Drawing.Point(282, 195);
            this.IdFilms.Name = "IdFilms";
            this.IdFilms.Size = new System.Drawing.Size(236, 20);
            this.IdFilms.TabIndex = 20;
            // 
            // Film
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.IdFilms);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridViewFilm);
            this.Controls.Add(this.BAnnule);
            this.Controls.Add(this.Bmodif);
            this.Controls.Add(this.Bdelete);
            this.Controls.Add(this.Ajout);
            this.Controls.Add(this.numericNbSaisons);
            this.Controls.Add(this.comboTypeFilm);
            this.Controls.Add(this.TxtTitre);
            this.Name = "Film";
            this.Size = new System.Drawing.Size(1366, 635);
            this.Load += new System.EventHandler(this.Film_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numericNbSaisons)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewFilm)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox TxtTitre;
        private System.Windows.Forms.ComboBox comboTypeFilm;
        private System.Windows.Forms.NumericUpDown numericNbSaisons;
        private System.Windows.Forms.Button BAnnule;
        private System.Windows.Forms.Button Bmodif;
        private System.Windows.Forms.Button Bdelete;
        private System.Windows.Forms.Button Ajout;
        private System.Windows.Forms.DataGridView dataGridViewFilm;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox IdFilms;
    }
}
