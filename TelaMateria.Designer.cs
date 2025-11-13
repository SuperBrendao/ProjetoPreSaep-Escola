namespace EscolaPresSaep
{
    partial class TelaMateria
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
            this.DGV_ListaAluno = new System.Windows.Forms.DataGridView();
            this.DGV_ListaTurma = new System.Windows.Forms.DataGridView();
            this.TB_NomeAluno = new System.Windows.Forms.TextBox();
            this.TB_NomeTurma = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_ListaAluno)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_ListaTurma)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // DGV_ListaAluno
            // 
            this.DGV_ListaAluno.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV_ListaAluno.Location = new System.Drawing.Point(141, 149);
            this.DGV_ListaAluno.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.DGV_ListaAluno.Name = "DGV_ListaAluno";
            this.DGV_ListaAluno.RowHeadersWidth = 62;
            this.DGV_ListaAluno.Size = new System.Drawing.Size(360, 231);
            this.DGV_ListaAluno.TabIndex = 4;
            this.DGV_ListaAluno.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGV_ListaAluno_CellClick);
            // 
            // DGV_ListaTurma
            // 
            this.DGV_ListaTurma.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV_ListaTurma.Location = new System.Drawing.Point(682, 149);
            this.DGV_ListaTurma.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.DGV_ListaTurma.Name = "DGV_ListaTurma";
            this.DGV_ListaTurma.RowHeadersWidth = 62;
            this.DGV_ListaTurma.Size = new System.Drawing.Size(360, 231);
            this.DGV_ListaTurma.TabIndex = 5;
            this.DGV_ListaTurma.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGV_ListaTurma_CellContentClick);
            // 
            // TB_NomeAluno
            // 
            this.TB_NomeAluno.Location = new System.Drawing.Point(224, 408);
            this.TB_NomeAluno.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.TB_NomeAluno.Name = "TB_NomeAluno";
            this.TB_NomeAluno.Size = new System.Drawing.Size(200, 26);
            this.TB_NomeAluno.TabIndex = 6;
            // 
            // TB_NomeTurma
            // 
            this.TB_NomeTurma.Location = new System.Drawing.Point(768, 408);
            this.TB_NomeTurma.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.TB_NomeTurma.Name = "TB_NomeTurma";
            this.TB_NomeTurma.Size = new System.Drawing.Size(200, 26);
            this.TB_NomeTurma.TabIndex = 7;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(531, 526);
            this.button1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(148, 52);
            this.button1.TabIndex = 8;
            this.button1.Text = "Matricular";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(156, 125);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(58, 20);
            this.label1.TabIndex = 9;
            this.label1.Text = "Alunos";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(678, 125);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 20);
            this.label2.TabIndex = 10;
            this.label2.Text = "Turmas";
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = global::EscolaPresSaep.Properties.Resources._6652605;
            this.pictureBox4.Location = new System.Drawing.Point(1048, 49);
            this.pictureBox4.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(88, 75);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox4.TabIndex = 11;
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
            this.pictureBox1.Image = global::EscolaPresSaep.Properties.Resources.photo_1531512073830_ba890ca4eba2;
            this.pictureBox1.Location = new System.Drawing.Point(-2, 0);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1203, 692);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // TelaMateria
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 692);
            this.Controls.Add(this.pictureBox4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.TB_NomeTurma);
            this.Controls.Add(this.TB_NomeAluno);
            this.Controls.Add(this.DGV_ListaTurma);
            this.Controls.Add(this.DGV_ListaAluno);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "TelaMateria";
            this.Text = "TelaMateria";
   //         this.Load += new System.EventHandler(this.TelaMateria_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DGV_ListaAluno)).EndInit();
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
        private System.Windows.Forms.DataGridView DGV_ListaAluno;
        private System.Windows.Forms.DataGridView DGV_ListaTurma;
        private System.Windows.Forms.TextBox TB_NomeAluno;
        private System.Windows.Forms.TextBox TB_NomeTurma;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox4;
    }
}