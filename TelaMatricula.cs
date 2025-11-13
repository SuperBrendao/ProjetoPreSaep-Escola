using BANCO;
using Modelo1;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace EscolaPresSaep
{
    public partial class TelaMatricula : Form
    {
        public TelaMatricula()
        {
            InitializeComponent();
            Carregar_Dados();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            //VERIFICAR CAMPOS NAO NULL
            if (TB_NomeProfessor.Text!=""&&TB_TurmaNome.Text != "" &&TB_nomeMateria.Text != "") 
            {
                COMANDOS_BD c = new COMANDOS_BD();


                //VERIFICA VALIDADE DOS DADOS NO BANCO DE DADO
                if (c.SelectFromWhere("*","Professor",$"Nome_Professor='{TB_NomeProfessor.Text}'")&& c.SelectFromWhere("*","Turma", $"Nome_Turma='{TB_TurmaNome.Text}'")) 
                {
                    PROFESSOR p = new PROFESSOR();
                    TURMA t = new TURMA();

                    p.BuscarDadosDoBanco($"Nome_Professor='{TB_NomeProfessor.Text}'");
                    t.BuscarDadosDoBanco($"Nome_turma='{TB_TurmaNome}'");

                    //VERIFICAR SE A COMBINAÇÃO DE VALORES - PARA SER ADD - E INEDITA
                    if (1<c.NumeroDeRegistros("Materia",$"ID_turma='{t.idTurma}' AND ID_Professor='{p.nameUser}' and nome_materia='{TB_nomeMateria.Text}'")) 
                    {
                        string tabela = "materia";
                        string campos = "ID_Turma,ID_Professor,Nome_Materia";
                        string valores = $"'{t.idTurma}','{p.idUser}','{TB_nomeMateria.Text}'";
                        MessageBox.Show((c.IntoValues(tabela, campos, valores) ?"Cadastro efetuado com sucesso":"erro ao fazer o cadastro"));
                        return;
                    }
                    MessageBox.Show("Nao e possivel atribuir um professor na mesma materia se tiver a mesma materia");
                    return;             
                }
                MessageBox.Show("Valores nao foram cadastrados");
                return;
            }
            MessageBox.Show("PF");
            return;
        }




        private void DGV_ListaProfessor_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                if (e.RowIndex >= 0)
                {
                    object valorCelula = DGV_ListaProfessor.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
                    TB_NomeProfessor.Text = (valorCelula != null) ? valorCelula.ToString() : string.Empty;
                }
            }
        }

        private void DGV_ListaTurma_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                if (e.RowIndex >= 0)
                {
                    object valorCelula = DGV_ListaTurma.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
                    DGV_ListaTurma.Text = (valorCelula != null) ? valorCelula.ToString() : string.Empty;
                }
            }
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
                    string ListaAluno = "SELECT Nome_Professor AS Nome FROM Professor;";
                    string ListaTurma = "SELECT Nome_Turma AS Turma FROM Turma;";

                    MostarLista = new MySqlDataAdapter(ListaAluno, connet);
                    tabela = new DataTable();
                    MostarLista.Fill(tabela);
                    DGV_ListaProfessor.DataSource = tabela;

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

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            this.Show();
        }
    }
}
