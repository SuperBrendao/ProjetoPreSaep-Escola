namespace EscolaPresSaep
{
    partial class TelaTurma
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
            this.TB_Buscar = new System.Windows.Forms.TextBox();
            this.BTM_Buscar = new System.Windows.Forms.Button();
            this.DGV_Lista = new System.Windows.Forms.DataGridView();
            this.TB_Nome = new System.Windows.Forms.TextBox();
            this.TB_Turno = new System.Windows.Forms.TextBox();
            this.TB_Tipo = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.BTM_Cadastrar = new System.Windows.Forms.Button();
            this.BTM_Atualizar = new System.Windows.Forms.Button();
            this.BTM_Remover = new System.Windows.Forms.Button();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Lista)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // TB_Buscar
            // 
            this.TB_Buscar.Location = new System.Drawing.Point(260, 153);
            this.TB_Buscar.Name = "TB_Buscar";
            this.TB_Buscar.Size = new System.Drawing.Size(441, 26);
            this.TB_Buscar.TabIndex = 7;
            // 
            // BTM_Buscar
            // 
            this.BTM_Buscar.Location = new System.Drawing.Point(721, 153);
            this.BTM_Buscar.Name = "BTM_Buscar";
            this.BTM_Buscar.Size = new System.Drawing.Size(75, 26);
            this.BTM_Buscar.TabIndex = 8;
            this.BTM_Buscar.Text = "Busca";
            this.BTM_Buscar.UseVisualStyleBackColor = true;
            this.BTM_Buscar.Click += new System.EventHandler(this.BTM_Buscar_Click);
            // 
            // DGV_Lista
            // 
            this.DGV_Lista.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV_Lista.Location = new System.Drawing.Point(179, 230);
            this.DGV_Lista.Name = "DGV_Lista";
            this.DGV_Lista.RowHeadersWidth = 62;
            this.DGV_Lista.RowTemplate.Height = 28;
            this.DGV_Lista.Size = new System.Drawing.Size(846, 150);
            this.DGV_Lista.TabIndex = 9;
            // 
            // TB_Nome
            // 
            this.TB_Nome.Location = new System.Drawing.Point(179, 431);
            this.TB_Nome.Name = "TB_Nome";
            this.TB_Nome.Size = new System.Drawing.Size(239, 26);
            this.TB_Nome.TabIndex = 10;
            // 
            // TB_Turno
            // 
            this.TB_Turno.Location = new System.Drawing.Point(486, 431);
            this.TB_Turno.Name = "TB_Turno";
            this.TB_Turno.Size = new System.Drawing.Size(239, 26);
            this.TB_Turno.TabIndex = 11;
            // 
            // TB_Tipo
            // 
            this.TB_Tipo.Location = new System.Drawing.Point(786, 431);
            this.TB_Tipo.Name = "TB_Tipo";
            this.TB_Tipo.Size = new System.Drawing.Size(239, 26);
            this.TB_Tipo.TabIndex = 12;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(256, 121);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(58, 20);
            this.label1.TabIndex = 13;
            this.label1.Text = "Busca:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(175, 408);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(122, 20);
            this.label2.TabIndex = 14;
            this.label2.Text = "Nome da turma:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(482, 408);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(54, 20);
            this.label3.TabIndex = 15;
            this.label3.Text = "Turno:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(782, 408);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(116, 20);
            this.label4.TabIndex = 16;
            this.label4.Text = "Tipo de encino:";
            // 
            // BTM_Cadastrar
            // 
            this.BTM_Cadastrar.Location = new System.Drawing.Point(306, 502);
            this.BTM_Cadastrar.Name = "BTM_Cadastrar";
            this.BTM_Cadastrar.Size = new System.Drawing.Size(122, 96);
            this.BTM_Cadastrar.TabIndex = 17;
            this.BTM_Cadastrar.Text = "Cadastrar";
            this.BTM_Cadastrar.UseVisualStyleBackColor = true;
            this.BTM_Cadastrar.Click += new System.EventHandler(this.BTM_Cadastrar_Click);
            // 
            // BTM_Atualizar
            // 
            this.BTM_Atualizar.Location = new System.Drawing.Point(542, 502);
            this.BTM_Atualizar.Name = "BTM_Atualizar";
            this.BTM_Atualizar.Size = new System.Drawing.Size(122, 96);
            this.BTM_Atualizar.TabIndex = 18;
            this.BTM_Atualizar.Text = "Atualizar";
            this.BTM_Atualizar.UseVisualStyleBackColor = true;
            this.BTM_Atualizar.Click += new System.EventHandler(this.BTM_Atualizar_Click);
            // 
            // BTM_Remover
            // 
            this.BTM_Remover.Location = new System.Drawing.Point(786, 502);
            this.BTM_Remover.Name = "BTM_Remover";
            this.BTM_Remover.Size = new System.Drawing.Size(122, 96);
            this.BTM_Remover.TabIndex = 19;
            this.BTM_Remover.Text = "Remover";
            this.BTM_Remover.UseVisualStyleBackColor = true;
            this.BTM_Remover.Click += new System.EventHandler(this.BTM_Remover_Click);
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = global::EscolaPresSaep.Properties.Resources._6652605;
            this.pictureBox4.Location = new System.Drawing.Point(1025, 104);
            this.pictureBox4.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(88, 75);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox4.TabIndex = 6;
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
            this.pictureBox2.TabIndex = 4;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.pictureBox1.Image = global::EscolaPresSaep.Properties.Resources.photo_1531512073830_ba890ca4eba2;
            this.pictureBox1.Location = new System.Drawing.Point(-1, 0);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1203, 692);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            // 
            // TelaTurma
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 692);
            this.Controls.Add(this.BTM_Remover);
            this.Controls.Add(this.BTM_Atualizar);
            this.Controls.Add(this.BTM_Cadastrar);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.TB_Tipo);
            this.Controls.Add(this.TB_Turno);
            this.Controls.Add(this.TB_Nome);
            this.Controls.Add(this.DGV_Lista);
            this.Controls.Add(this.BTM_Buscar);
            this.Controls.Add(this.TB_Buscar);
            this.Controls.Add(this.pictureBox4);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Name = "TelaTurma";
            this.Text = "TelaTurma";
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Lista)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.TextBox TB_Buscar;
        private System.Windows.Forms.Button BTM_Buscar;
        private System.Windows.Forms.DataGridView DGV_Lista;
        private System.Windows.Forms.TextBox TB_Nome;
        private System.Windows.Forms.TextBox TB_Turno;
        private System.Windows.Forms.TextBox TB_Tipo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button BTM_Cadastrar;
        private System.Windows.Forms.Button BTM_Atualizar;
        private System.Windows.Forms.Button BTM_Remover;
    }
}