namespace EscolaPresSaep
{
    partial class TelaBoletim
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
            this.TB_Nome = new System.Windows.Forms.TextBox();
            this.BTM_Buscar = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.DGV_Tabela = new System.Windows.Forms.DataGridView();
            this.L_Nome = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.TB_Materia = new System.Windows.Forms.TextBox();
            this.TB_Nota1 = new System.Windows.Forms.TextBox();
            this.TB_Nota2 = new System.Windows.Forms.TextBox();
            this.TB_Nota3 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.BTM_Atualizar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Tabela)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.SuspendLayout();
            // 
            // TB_Nome
            // 
            this.TB_Nome.Location = new System.Drawing.Point(223, 85);
            this.TB_Nome.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.TB_Nome.Name = "TB_Nome";
            this.TB_Nome.Size = new System.Drawing.Size(420, 26);
            this.TB_Nome.TabIndex = 0;
            // 
            // BTM_Buscar
            // 
            this.BTM_Buscar.Location = new System.Drawing.Point(681, 81);
            this.BTM_Buscar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BTM_Buscar.Name = "BTM_Buscar";
            this.BTM_Buscar.Size = new System.Drawing.Size(112, 35);
            this.BTM_Buscar.TabIndex = 1;
            this.BTM_Buscar.Text = "Buscar";
            this.BTM_Buscar.UseVisualStyleBackColor = true;
            this.BTM_Buscar.Click += new System.EventHandler(this.BTM_Buscar_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(148, 91);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "Buscar: ";
            // 
            // DGV_Tabela
            // 
            this.DGV_Tabela.AllowUserToAddRows = false;
            this.DGV_Tabela.AllowUserToDeleteRows = false;
            this.DGV_Tabela.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV_Tabela.Location = new System.Drawing.Point(147, 174);
            this.DGV_Tabela.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.DGV_Tabela.Name = "DGV_Tabela";
            this.DGV_Tabela.ReadOnly = true;
            this.DGV_Tabela.RowHeadersWidth = 62;
            this.DGV_Tabela.Size = new System.Drawing.Size(928, 231);
            this.DGV_Tabela.TabIndex = 3;
            this.DGV_Tabela.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGV_Tabela_CellClick);
            // 
            // L_Nome
            // 
            this.L_Nome.AutoSize = true;
            this.L_Nome.Location = new System.Drawing.Point(148, 149);
            this.L_Nome.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.L_Nome.Name = "L_Nome";
            this.L_Nome.Size = new System.Drawing.Size(0, 20);
            this.L_Nome.TabIndex = 4;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::EscolaPresSaep.Properties.Resources._6652605;
            this.pictureBox1.Location = new System.Drawing.Point(1012, 64);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(100, 81);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.pictureBox2.Location = new System.Drawing.Point(73, 54);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(1074, 542);
            this.pictureBox2.TabIndex = 6;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.pictureBox3.Image = global::EscolaPresSaep.Properties.Resources.photo_1531512073830_ba890ca4eba2;
            this.pictureBox3.Location = new System.Drawing.Point(-1, 0);
            this.pictureBox3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(1203, 692);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox3.TabIndex = 7;
            this.pictureBox3.TabStop = false;
            // 
            // TB_Materia
            // 
            this.TB_Materia.Location = new System.Drawing.Point(147, 444);
            this.TB_Materia.Name = "TB_Materia";
            this.TB_Materia.Size = new System.Drawing.Size(173, 26);
            this.TB_Materia.TabIndex = 8;
            // 
            // TB_Nota1
            // 
            this.TB_Nota1.Location = new System.Drawing.Point(405, 444);
            this.TB_Nota1.Name = "TB_Nota1";
            this.TB_Nota1.Size = new System.Drawing.Size(173, 26);
            this.TB_Nota1.TabIndex = 9;
            // 
            // TB_Nota2
            // 
            this.TB_Nota2.Location = new System.Drawing.Point(659, 444);
            this.TB_Nota2.Name = "TB_Nota2";
            this.TB_Nota2.Size = new System.Drawing.Size(173, 26);
            this.TB_Nota2.TabIndex = 10;
            // 
            // TB_Nota3
            // 
            this.TB_Nota3.Location = new System.Drawing.Point(902, 444);
            this.TB_Nota3.Name = "TB_Nota3";
            this.TB_Nota3.Size = new System.Drawing.Size(173, 26);
            this.TB_Nota3.TabIndex = 11;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(148, 421);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 20);
            this.label2.TabIndex = 12;
            this.label2.Text = "Materia";
//            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(401, 421);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(56, 20);
            this.label3.TabIndex = 13;
            this.label3.Text = "Nota1:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(655, 421);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(56, 20);
            this.label4.TabIndex = 14;
            this.label4.Text = "Nota2:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(898, 421);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(56, 20);
            this.label5.TabIndex = 15;
            this.label5.Text = "Nota3:";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(81, 62);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 16;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // BTM_Atualizar
            // 
            this.BTM_Atualizar.Location = new System.Drawing.Point(566, 512);
            this.BTM_Atualizar.Name = "BTM_Atualizar";
            this.BTM_Atualizar.Size = new System.Drawing.Size(101, 64);
            this.BTM_Atualizar.TabIndex = 17;
            this.BTM_Atualizar.Text = "Atualizar";
            this.BTM_Atualizar.UseVisualStyleBackColor = true;
            this.BTM_Atualizar.Click += new System.EventHandler(this.BTM_Atualizar_Click);
            // 
            // TelaBoletim
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 692);
            this.Controls.Add(this.BTM_Atualizar);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.TB_Nota3);
            this.Controls.Add(this.TB_Nota2);
            this.Controls.Add(this.TB_Nota1);
            this.Controls.Add(this.TB_Materia);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.L_Nome);
            this.Controls.Add(this.DGV_Tabela);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.BTM_Buscar);
            this.Controls.Add(this.TB_Nome);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox3);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "TelaBoletim";
            this.Text = "TelaBoletim";
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Tabela)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox TB_Nome;
        private System.Windows.Forms.Button BTM_Buscar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView DGV_Tabela;
        private System.Windows.Forms.Label L_Nome;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.TextBox TB_Materia;
        private System.Windows.Forms.TextBox TB_Nota1;
        private System.Windows.Forms.TextBox TB_Nota2;
        private System.Windows.Forms.TextBox TB_Nota3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button BTM_Atualizar;
    }
}