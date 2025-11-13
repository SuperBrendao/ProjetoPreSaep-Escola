using BANCO;
using Modelo1;
using MySql.Data.MySqlClient;
using System;
using System.Data;

using System.Windows.Forms;

namespace EscolaPresSaep
{
    public partial class TelaMateria : Form
    {
        public TelaMateria()
        {
            InitializeComponent();
            Carregar_Dados();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //VERIFICAR CAMPOS NAO NULOS
            if (TB_NomeAluno.Text!=""&&TB_NomeTurma.Text != "") 
            {
                COMANDOS_BD c = new COMANDOS_BD();

                //VERIFICAR SE EXISTE NO BANCO
                if (c.SelectFromWhere("*", "Aluno", $"Nome_Aluno='{TB_NomeAluno.Text}'") && c.SelectFromWhere("*", "Turma", $"Nome_Turma='{TB_NomeTurma.Text}'")) 
                {
                    TURMA t = new TURMA();
                    ALUNO a = new ALUNO();

                    t.BuscarDadosDoBanco($"Nome_Turma='{TB_NomeTurma.Text}'");
                    a.BuscarDadosDoBanco($"Nome_Aluno='{TB_NomeAluno.Text}'");

                    string condicao = $"id_Aluno='{a.idUser}' AND id_Turma='{t.idTurma}'";

                    //VERIFICAR SE - AINDA NAO FOI REGISTRADO(ALUNO) NO TURMA
                    if (1>c.NumeroDeRegistros("matricula",condicao)) 
                    {
                        MessageBox.Show(c.IntoValues("Matricula", "ID_Aluno,ID_Turma", $"'{a.idUser}','{t.idTurma}'") ? "" : "");

                        TB_NomeAluno.Clear();
                        TB_NomeTurma.Clear();
                        return;

                    }MessageBox.Show("Nao é possivel fazer o cadastro de um aluno que ja esta carastrado na turma");

                    TB_NomeAluno.Clear();
                    TB_NomeTurma.Clear();
                    return;
                }
            }MessageBox.Show("Por favor,");
            TB_NomeAluno.Clear();
            TB_NomeTurma.Clear();
        }










        private void Carregar_Dados() 
        {
            using (MySqlConnection connet = new CONEXAO_BD().ConexaoBD())
            {
                try
                {
                    MySqlDataAdapter MostarLista;
                    DataTable tabela;
                    //Lista concluida  
                    string ListaAluno = "SELECT Nome_Aluno AS Nome FROM Aluno;";
                    string ListaTurma = "SELECT Nome_Turma AS Turma FROM Turma;";

                    MostarLista = new MySqlDataAdapter(ListaAluno, connet);
                    tabela = new DataTable();
                    MostarLista.Fill(tabela);
                    DGV_ListaAluno.DataSource = tabela;

                    MostarLista = new MySqlDataAdapter(ListaTurma, connet);
                    tabela = new DataTable();
                    MostarLista.Fill(tabela);
                    DGV_ListaTurma.DataSource = tabela;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro: " + ex.Message);
                }
            }
        }

        private void DGV_ListaAluno_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                object valorCelula = DGV_ListaAluno.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
                TB_NomeAluno.Text = (valorCelula != null) ? valorCelula.ToString() : string.Empty;
            }
        }
        
        private void DGV_ListaTurma_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                if (e.RowIndex >= 0)
                {
                    object valorCelula = DGV_ListaTurma.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
                    TB_NomeTurma.Text = (valorCelula != null) ? valorCelula.ToString() : string.Empty;
                }
            }
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       
    }
}
