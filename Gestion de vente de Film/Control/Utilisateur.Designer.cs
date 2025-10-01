namespace Gestion_de_vente_de_Film.Control
{
    partial class Utilisateur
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
            this.TextBName = new System.Windows.Forms.TextBox();
            this.Txtpwds = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.venteFilmDataSet = new Gestion_de_vente_de_Film.VenteFilmDataSet();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.Ajout = new System.Windows.Forms.Button();
            this.Bdelete = new System.Windows.Forms.Button();
            this.Bmodif = new System.Windows.Forms.Button();
            this.BAnnule = new System.Windows.Forms.Button();
            this.dataGridViewUtil = new System.Windows.Forms.DataGridView();
            this.IdUtil = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.venteFilmDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewUtil)).BeginInit();
            this.SuspendLayout();
            // 
            // TextBName
            // 
            this.TextBName.Location = new System.Drawing.Point(358, 214);
            this.TextBName.Name = "TextBName";
            this.TextBName.Size = new System.Drawing.Size(162, 20);
            this.TextBName.TabIndex = 1;
            this.TextBName.TextChanged += new System.EventHandler(this.TextBName_TextChanged);
            // 
            // Txtpwds
            // 
            this.Txtpwds.Location = new System.Drawing.Point(358, 258);
            this.Txtpwds.Name = "Txtpwds";
            this.Txtpwds.Size = new System.Drawing.Size(162, 20);
            this.Txtpwds.TabIndex = 2;
            this.Txtpwds.TextChanged += new System.EventHandler(this.Txtpwds_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(261, 215);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 19);
            this.label1.TabIndex = 5;
            this.label1.Text = "Nom :";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(261, 259);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 19);
            this.label2.TabIndex = 6;
            this.label2.Text = "Password :";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(261, 304);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(50, 19);
            this.label3.TabIndex = 7;
            this.label3.Text = "Rôle :";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // venteFilmDataSet
            // 
            this.venteFilmDataSet.DataSetName = "VenteFilmDataSet";
            this.venteFilmDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.radioButton2.Location = new System.Drawing.Point(449, 304);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(91, 23);
            this.radioButton2.TabIndex = 4;
            this.radioButton2.TabStop = true;
            this.radioButton2.Text = "Employer";
            this.radioButton2.UseVisualStyleBackColor = true;
            this.radioButton2.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.radioButton1.Location = new System.Drawing.Point(338, 304);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(70, 23);
            this.radioButton1.TabIndex = 3;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "Admin";
            this.radioButton1.UseVisualStyleBackColor = true;
            this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // Ajout
            // 
            this.Ajout.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.Ajout.Location = new System.Drawing.Point(207, 358);
            this.Ajout.Name = "Ajout";
            this.Ajout.Size = new System.Drawing.Size(71, 33);
            this.Ajout.TabIndex = 8;
            this.Ajout.Text = "Ajouter";
            this.Ajout.UseVisualStyleBackColor = true;
            this.Ajout.Click += new System.EventHandler(this.Ajout_Click);
            // 
            // Bdelete
            // 
            this.Bdelete.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.Bdelete.Location = new System.Drawing.Point(417, 358);
            this.Bdelete.Name = "Bdelete";
            this.Bdelete.Size = new System.Drawing.Size(87, 33);
            this.Bdelete.TabIndex = 9;
            this.Bdelete.Text = "Supprimer";
            this.Bdelete.UseVisualStyleBackColor = true;
            this.Bdelete.Click += new System.EventHandler(this.Bdelete_Click);
            // 
            // Bmodif
            // 
            this.Bmodif.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.Bmodif.Location = new System.Drawing.Point(297, 358);
            this.Bmodif.Name = "Bmodif";
            this.Bmodif.Size = new System.Drawing.Size(94, 33);
            this.Bmodif.TabIndex = 10;
            this.Bmodif.Text = "Modifier";
            this.Bmodif.UseVisualStyleBackColor = true;
            this.Bmodif.Click += new System.EventHandler(this.Bmodif_Click);
            // 
            // BAnnule
            // 
            this.BAnnule.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.BAnnule.Location = new System.Drawing.Point(529, 358);
            this.BAnnule.Name = "BAnnule";
            this.BAnnule.Size = new System.Drawing.Size(71, 33);
            this.BAnnule.TabIndex = 11;
            this.BAnnule.Text = "Annuler";
            this.BAnnule.UseVisualStyleBackColor = true;
            this.BAnnule.Click += new System.EventHandler(this.button4_Click);
            // 
            // dataGridViewUtil
            // 
            this.dataGridViewUtil.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewUtil.Location = new System.Drawing.Point(733, 191);
            this.dataGridViewUtil.Name = "dataGridViewUtil";
            this.dataGridViewUtil.Size = new System.Drawing.Size(442, 200);
            this.dataGridViewUtil.TabIndex = 12;
            this.dataGridViewUtil.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewUtil_CellContentClick);
            // 
            // IdUtil
            // 
            this.IdUtil.Location = new System.Drawing.Point(329, 119);
            this.IdUtil.Name = "IdUtil";
            this.IdUtil.Size = new System.Drawing.Size(162, 20);
            this.IdUtil.TabIndex = 13;
            // 
            // Utilisateur
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.IdUtil);
            this.Controls.Add(this.dataGridViewUtil);
            this.Controls.Add(this.BAnnule);
            this.Controls.Add(this.Bmodif);
            this.Controls.Add(this.Bdelete);
            this.Controls.Add(this.Ajout);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.radioButton2);
            this.Controls.Add(this.radioButton1);
            this.Controls.Add(this.Txtpwds);
            this.Controls.Add(this.TextBName);
            this.Name = "Utilisateur";
            this.Size = new System.Drawing.Size(1366, 635);
            ((System.ComponentModel.ISupportInitialize)(this.venteFilmDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewUtil)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox TextBName;
        private System.Windows.Forms.TextBox Txtpwds;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private VenteFilmDataSet venteFilmDataSet;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.Button Ajout;
        private System.Windows.Forms.Button Bdelete;
        private System.Windows.Forms.Button Bmodif;
        private System.Windows.Forms.Button BAnnule;
        private System.Windows.Forms.DataGridView dataGridViewUtil;
        private System.Windows.Forms.TextBox IdUtil;
    }
}
