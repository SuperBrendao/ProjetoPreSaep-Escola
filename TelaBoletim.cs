using BANCO;
using Modelo1;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing.Drawing2D;
using System.Windows.Forms;


namespace EscolaPresSaep
{
    public partial class TelaBoletim : Form
    {
        public TelaBoletim()
        {
            InitializeComponent();
        }

        private int idBoletim=0;
        private string nomeAluno="";    

        private void BTM_Buscar_Click(object sender, EventArgs e)
        {
            if (TB_Nome.Text != "")
            {
                nomeAluno = TB_Nome.Text;
                Carregar_Dados(TB_Nome.Text);
            }
            else
            {
                MessageBox.Show("add nome");
                TB_Nome.Focus();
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
                            "SELECT p.nome_professor as Professor, m.nome_materia as materia,j.nota1 as 'Nota 1º trimestre',j.nota2 as 'Nota 2º trimestre',j.nota3 as 'Nota 3º trimestre',SUM(j.nota1 + j.nota2 + j.nota3)as 'soma' "+
                            "FROM Turma AS t "+
                            "Join matricula as ma ON ma.id_turma = t.id_turma "+
                            "join Aluno AS a ON ma.id_aluno = a.id_aluno "+
                            "Join Boletim as j on a.id_aluno = j.id_aluno "+
                            "JOIN Materia as m on j.ID_Materia = m.ID_Materia "+
                            "JOIN Professor as p on p.id_professor = m.id_professor "+
                            $"where Nome_aluno = '{nome}' "+
                            "group by m.nome_materia; ";

                    MySqlDataAdapter MostrarDataPendente = new MySqlDataAdapter(selecaoMais60, connet);
                    DataTable tabela2 = new DataTable();
                    MostrarDataPendente.Fill(tabela2);
                    DGV_Tabela.DataSource = tabela2;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro: " + ex.Message);
                }
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();   
        }

        private void DGV_Tabela_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                if (e.RowIndex >= 0)
                {
                    object valorCelula = DGV_Tabela.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;

                    if ((valorCelula != null))
                    {
                        TB_Materia.Text = valorCelula.ToString();

                        CONEXAO_BD c = new CONEXAO_BD();

                        using (MySqlConnection cone = c.ConexaoBD())
                        {
                            string comando = "" +
                            "SELECT * FROM Materia AS m " +
                            "Join Boletim AS b ON b.ID_Materia = m.ID_materia " +
                            $"WHERE m.Nome_Materia = '{TB_Materia.Text}';";

                            using (MySqlCommand cod = new MySqlCommand(comando, cone))
                            {
                                using (MySqlDataReader dataReader = cod.ExecuteReader())
                                {
                                    if (dataReader.Read())
                                        {
                                        idBoletim = dataReader.GetInt32("ID_Boletim");
                                        TB_Nota1.Text = Convert.ToString(dataReader.GetInt64("nota1"));
                                        TB_Nota2.Text = Convert.ToString(dataReader.GetInt64("nota2"));
                                        TB_Nota3.Text = Convert.ToString(dataReader.GetInt64("nota3"));
                                    }

                                }
                            }
                        } 
                    }
                    else
                    {
                        TB_Materia.Text = string.Empty;
                    }
                }
            }
        }

       

        private void BTM_Atualizar_Click(object sender, EventArgs e)
        {
            if (idBoletim > 0)
            {
                COMANDOS_BD c = new COMANDOS_BD();
                string tabela = "Boletim";
                string set = $"nota1='{TB_Nota1.Text}',nota2='{TB_Nota2.Text}',nota3='{TB_Nota3.Text}'";
                string condicao = $"id_BOLETIM='{this.idBoletim}'";

                if (c.UpdateSetWere(tabela, set, condicao))
                {
                    Carregar_Dados(nomeAluno);
                }
            }
        }
    }
}
