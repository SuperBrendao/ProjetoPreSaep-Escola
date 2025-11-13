namespace EscolaPresSaep
{
    partial class TelaMatricula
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
            this.label1 = new System.Windows.Forms.Label();
            this.TB_nomeMateria = new System.Windows.Forms.TextBox();
            this.DGV_ListaProfessor = new System.Windows.Forms.DataGridView();
            this.DGV_ListaTurma = new System.Windows.Forms.DataGridView();
            this.TB_NomeProfessor = new System.Windows.Forms.TextBox();
            this.TB_TurmaNome = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_ListaProfessor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_ListaTurma)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(579, 402);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 20);
            this.label1.TabIndex = 4;
            this.label1.Text = "Materia";
            // 
            // TB_nomeMateria
            // 
            this.TB_nomeMateria.Location = new System.Drawing.Point(537, 426);
            this.TB_nomeMateria.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.TB_nomeMateria.Name = "TB_nomeMateria";
            this.TB_nomeMateria.Size = new System.Drawing.Size(148, 26);
            this.TB_nomeMateria.TabIndex = 5;
            // 
            // DGV_ListaProfessor
            // 
            this.DGV_ListaProfessor.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV_ListaProfessor.Location = new System.Drawing.Point(156, 140);
            this.DGV_ListaProfessor.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.DGV_ListaProfessor.Name = "DGV_ListaProfessor";
            this.DGV_ListaProfessor.RowHeadersWidth = 62;
            this.DGV_ListaProfessor.Size = new System.Drawing.Size(360, 231);
            this.DGV_ListaProfessor.TabIndex = 6;
            this.DGV_ListaProfessor.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGV_ListaProfessor_CellClick);
            // 
            // DGV_ListaTurma
            // 
            this.DGV_ListaTurma.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV_ListaTurma.Location = new System.Drawing.Point(706, 140);
            this.DGV_ListaTurma.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.DGV_ListaTurma.Name = "DGV_ListaTurma";
            this.DGV_ListaTurma.RowHeadersWidth = 62;
            this.DGV_ListaTurma.Size = new System.Drawing.Size(360, 231);
            this.DGV_ListaTurma.TabIndex = 7;
            this.DGV_ListaTurma.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGV_ListaTurma_CellClick);
            // 
            // TB_NomeProfessor
            // 
            this.TB_NomeProfessor.Location = new System.Drawing.Point(255, 426);
            this.TB_NomeProfessor.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.TB_NomeProfessor.Name = "TB_NomeProfessor";
            this.TB_NomeProfessor.Size = new System.Drawing.Size(148, 26);
            this.TB_NomeProfessor.TabIndex = 8;
            // 
            // TB_TurmaNome
            // 
            this.TB_TurmaNome.Location = new System.Drawing.Point(819, 426);
            this.TB_TurmaNome.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.TB_TurmaNome.Name = "TB_TurmaNome";
            this.TB_TurmaNome.Size = new System.Drawing.Size(148, 26);
            this.TB_TurmaNome.TabIndex = 9;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(537, 535);
            this.button1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(150, 55);
            this.button1.TabIndex = 10;
            this.button1.Text = "Vincullar";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(285, 402);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 20);
            this.label2.TabIndex = 11;
            this.label2.Text = "Professor";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(864, 402);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(54, 20);
            this.label3.TabIndex = 12;
            this.label3.Text = "Turma";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(156, 118);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(98, 20);
            this.label4.TabIndex = 13;
            this.label4.Text = "Professores;";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(702, 115);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(66, 20);
            this.label5.TabIndex = 14;
            this.label5.Text = "Turmas:";
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = global::EscolaPresSaep.Properties.Resources._6652605;
            this.pictureBox4.Location = new System.Drawing.Point(1048, 40);
            this.pictureBox4.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(88, 75);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox4.TabIndex = 15;
            this.pictureBox4.TabStop = false;
            this.pictureBox4.Click += new System.EventHandler(this.pictureBox4_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.pictureBox2.Location = new System.Drawing.Point(63, 75);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(1074, 542);
            this.pictureBox2.TabIndex = 3;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = global::EscolaPresSaep.Properties.Resources.photo_1531512073830_ba890ca4eba2;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1200, 692);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // TelaMatricula
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 692);
            this.Controls.Add(this.pictureBox4);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.TB_TurmaNome);
            this.Controls.Add(this.TB_NomeProfessor);
            this.Controls.Add(this.DGV_ListaTurma);
            this.Controls.Add(this.DGV_ListaProfessor);
            this.Controls.Add(this.TB_nomeMateria);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "TelaMatricula";
            this.Text = "TelaMatricula";
            ((System.ComponentModel.ISupportInitialize)(this.DGV_ListaProfessor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_ListaTurma)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox TB_nomeMateria;
        private System.Windows.Forms.DataGridView DGV_ListaProfessor;
        private System.Windows.Forms.DataGridView DGV_ListaTurma;
        private System.Windows.Forms.TextBox TB_NomeProfessor;
        private System.Windows.Forms.TextBox TB_TurmaNome;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.PictureBox pictureBox4;
    }
}