using System;
using System.Data;
using System.Windows.Forms;
using BANCO;
using Modelo1;
using MySql.Data.MySqlClient;


namespace EscolaPresSaep
{
    public partial class TelaTurma : Form
    {
        public TelaTurma()
        {
            InitializeComponent();
            Carregar_Dados();
        }

        
        //
        //VOLTAR
        //
        private void pictureBox4_Click(object sender, EventArgs e)
        {
            this.Close();   
        }
        //
        //BTM_BUSCA
        //
        private void BTM_Buscar_Click(object sender, EventArgs e)
        {
            if (TB_Buscar.Text != "") 
            {
                TURMA t = new TURMA();

                if (t.SelectFromWhere("*","turma",$"Nome_Turma='{TB_Buscar.Text}'")) 
                {
                    t.BuscarDadosDoBanco($"Nome_Turma='{TB_Buscar.Text}'");
                    Carregar_Dados(TB_Buscar.Text);
                    
                    TB_Nome.Text = t.nomeTurma;
                    TB_Tipo.Text = t.tipoTurma;
                    TB_Turno.Text = Convert.ToString(t.turnoTurma);
                    TB_Buscar.Clear();
                    MessageBox.Show($"{t.nomeTurma}  {t.tipoTurma}   {Convert.ToString(t.turnoTurma)}");
                    return;

                }MessageBox.Show($"Nao existe {TB_Buscar.Text}");
                 return;

            }MessageBox.Show("Por favor, coloque o nome de uma turma no campo de Buscar");
            Carregar_Dados();
            return;
        }
        //
        //BTM_CAD
        //
        private void BTM_Cadastrar_Click(object sender, EventArgs e)
        {
            if (TB_Nome.Text != "" && TB_Tipo.Text != "" && TB_Turno.Text != "")
            {
                TURMA t = new TURMA();
                string campos = $"'{TB_Nome.Text}','{TB_Turno.Text}','{TB_Tipo.Text}'";
                
                string mensagem = (t.Adicionar(campos)) ? "cadastro efetuado com sucesso" : "erro para efetuar o cadastro";
                MessageBox.Show(mensagem);
            }
            else 
            {
                MessageBox.Show("Por favor, preencha todos os campos");
                return;
            }
        }
        //
        //BTM_UPD
        //
        private void BTM_Atualizar_Click(object sender, EventArgs e)
        {
            if (TB_Buscar.Text!="") 
            {
                TURMA t = new TURMA();
                t.BuscarDadosDoBanco($"Nome_Turma='{TB_Buscar.Text}'");

                string set = $"Nome_Turma='{TB_Nome.Text}',Turno_Turma='{TB_Turno.Text}',Tipo_Turma='{TB_Tipo.Text}'";

                MessageBox.Show((t.Atualizar(set)) ? "Atualização efetuada com sucesso" : "Não foi possivel fazer a atualizaçao");
                Carregar_Dados();
            }
        }
        //
        //BTM_REV
        //
        private void BTM_Remover_Click(object sender, EventArgs e)
        {
            if (TB_Buscar.Text != "") 
            {
                TURMA t = new TURMA();
                COMANDOS_BD c = new COMANDOS_BD();
                t.BuscarDadosDoBanco($"Nome_Turma='{TB_Buscar.Text}'");
                
                c.DeleteWere("materia",$"ID_Turma='{t.idTurma}'");
                c.DeleteWere("matricula", $"ID_Turma='{t.idTurma}'");

                MessageBox.Show(t.Remover(t.idTurma) ?"Delete efetuada com sucesso":"Não foi possivel fazer o remoção da turma");
            }
        }
        //
        //===============================================================================================================================================================
        //
        private void Carregar_Dados()
        {
            using (MySqlConnection connet = new CONEXAO_BD().ConexaoBD())
            {
                try
                {
                    //Lista concluida  

                    string selecaoMais60 = "" +
                        "SELECT Nome_Turma as 'Nome Turma', Turno_Turma AS 'Turno', Tipo_Turma as 'tipo', COUNT(m.ID_Aluno) as 'numero de alunos' " +
                        "FROM Turma AS t " +
                        "JOIN matricula as m ON m.ID_turma = t.ID_TURMA " +
                        "group by m.ID_turma;";

                    MySqlDataAdapter MostrarDataPendente = new MySqlDataAdapter(selecaoMais60, connet);
                    DataTable tabela2 = new DataTable();
                    MostrarDataPendente.Fill(tabela2);
                    DGV_Lista.DataSource = tabela2;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro: " + ex.Message);
                }
            }
        }

        private void Carregar_Dados(string nome)
        {
            using (MySqlConnection connet = new CONEXAO_BD().ConexaoBD())
            {
                try
                {
                    //Lista concluida  

                    string selecaoMais60 = "" +
                        "SELECT Nome_Turma as 'Nome Turma', Turno_Turma AS 'Turno', Tipo_Turma as 'tipo', COUNT(m.ID_Aluno) as 'numero de alunos' " +
                        "FROM Turma AS t " +
                        "JOIN matricula as m ON m.ID_turma = t.ID_TURMA " +
                        "group by m.ID_turma "+
                        $"WHERE Nome_Turma='{nome}';";

                    MySqlDataAdapter MostrarDataPendente = new MySqlDataAdapter(selecaoMais60, connet);
                    DataTable tabela2 = new DataTable();
                    MostrarDataPendente.Fill(tabela2);
                    DGV_Lista.DataSource = tabela2;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro: " + ex.Message);
                }
            }
        }

    }
}
