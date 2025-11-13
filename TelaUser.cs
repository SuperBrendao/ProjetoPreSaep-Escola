using BANCO;
using Modelo1;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;

namespace EscolaPresSaep
{
    public partial class TelaUser : Form
    {
        string select = "";
        string from = "";
        string condicao = "";
        
        //
        //------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //
        public TelaUser(string tipo)
        {
 
            InitializeComponent();

            from = (tipo == "professor")?"professor": "aluno";
            
            select = $"nome_{from} as Nome,cpf_{from} AS cpf,DataNacimento_{from} AS 'Data Nacimento',NumeroTelefone_{from} AS numero,Email_{from} AS Email";
            Carregar_Dados();
        }
        //
        //------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //
        private void button1_Click(object sender, EventArgs e)
        {
            if (TB_Buscar.Text != "")
            {
                Carregar_Dados(TB_Buscar.Text);
                USER user;

                if (from == "professor") 
                { user = new PROFESSOR(); } 
                else 
                { user = new ALUNO(); }

                if (user.SelectFromWhere("*", from, $"nome_{from}='{TB_Buscar.Text}'"))
                {
                    user.BuscarDadosDoBanco($"nome_{from}='{TB_Buscar.Text}'");
                    TB_Nome.Text = user.nameUser;
                    TB_CPF.Text = user.CPF;
                    TB_Data.Text = Convert.ToString(user.dataNacimentoUser);
                    TB_Telefone.Text = user.numemroTelefoneUser;
                    TB_Email.Text = user.emailUser;
                    return;
                }

            }
            MessageBox.Show("Por favor, preencha o campos de buscar para fazer as modificação necessarias");
            AllClear();
        }

        private void BTM_Adicionar_Click(object sender, EventArgs e)
        {
            if (TB_Nome.Text != "" && TB_CPF.Text != "") 
            {
                string campos = $"'{TB_Nome.Text}','{TB_CPF.Text}','{TB_Data.Text}','{TB_Telefone.Text}','{TB_Email.Text}'";

                USER user;

                if (from == "professor") 
                { user = new PROFESSOR(); } 
                else 
                { user = new ALUNO(); }

                user.Adicionar(campos);
                MessageBox.Show($"Cadastos de {TB_Nome.Text} feito com sucesso!!!");
                AllClear();
                return;
            }
            MessageBox.Show("Por favor, preencha, pelo menos, os campos de nome e cpf");
            AllClear();
            return;
        }


        private void BTM_Atualizar_Click(object sender, EventArgs e)
        {
            if (TB_Buscar.Text != "")
            {
                string set = $"Nome_{from}='{TB_Nome.Text}',CPF_{from}='{TB_CPF.Text}',DataNacimento_{from}='{TB_Data.Text}',NumeroTelefone_{from}='{TB_Telefone.Text}',Email_{from}='{TB_Email.Text}'";

                USER user;

                if (from == "professor")
                {
                    user = new PROFESSOR();
                }
                else 
                {
                    user = new ALUNO();
                }

                user.BuscarDadosDoBanco($"nome_{from}='{TB_Buscar.Text}'");
                user.Atualizar(set);
                MessageBox.Show($"UPD feito com sucesso!!!");
                AllClear();
                return;
            }
            MessageBox.Show("Por favor, preencha o campos de buscar para fazer as modificação necessarias");
            AllClear();
            return;
        }


        private void BTM_Remover_Click(object sender, EventArgs e)
        {
            if (TB_Buscar.Text != "" && TB_Nome.Text!="")
            {
                string condicao = $" Nome_{from}='{TB_Nome.Text}'";
                COMANDOS_BD c = new COMANDOS_BD();
                USER user;

                if (from == "professor")
                {
                     user = new PROFESSOR();
                    user.BuscarDadosDoBanco(condicao);

                    //DELETAR TODOS OS MEMBROS DATABELA MATRIA QUE TEM A CHAVE ESTRANGEIRA DE PROFESSOR
                    c.DeleteWere("MATERIA", $"ID_{from}='{user.idUser}'");
                    user.Remover(user.idUser);
                }
                else if (from == "aluno")
                {
                    user = new ALUNO();
                    user.BuscarDadosDoBanco(condicao);

                    //DELETAR TODOS OS MEMBROS DATABELA MATRIA QUE TEM A CHAVE ESTRANGEIRA DE ALUNO
                    c.DeleteWere("BOLETIM",$"ID_{from}='{user.idUser}'");
                    c.DeleteWere("MATRICULA", $"ID_{from}='{user.idUser}'");
                    user.Remover(user.idUser);
                }
                

                MessageBox.Show($"Remoção feito com sucesso!!!");
                AllClear();
                return;
            }
            MessageBox.Show("Por favor, preencha o campos de buscar para fazer as modificação necessarias");
            AllClear();
            return;
        }


        //
        //------------------------------------------------------------------------------------------------------------------------------------------------------------------
        //

        private void Carregar_Dados()
        {
            using (MySqlConnection connet = new CONEXAO_BD().ConexaoBD())
            {
                try
                {
                    //Lista concluida  
                    string selecaoMais60 = $"SELECT {select} FROM {from};";
                   

                    MySqlDataAdapter MostrarDataPendente = new MySqlDataAdapter(selecaoMais60, connet);
                    DataTable tabela2 = new DataTable();
                    MostrarDataPendente.Fill(tabela2);
                    dataGridView1.DataSource = tabela2;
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
                    condicao = $"WHERE Nome_{from}='{nome}'";
                    string selecaoMais60 = $"SELECT {select} FROM {from} {condicao};";

                    MySqlDataAdapter MostrarDataPendente = new MySqlDataAdapter(selecaoMais60, connet);
                    DataTable tabela2 = new DataTable();
                    MostrarDataPendente.Fill(tabela2);
                    dataGridView1.DataSource = tabela2;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro: " + ex.Message);
                }
            }
        }

        private void AllClear() 
        {
            TB_Buscar.Clear();
            TB_CPF.Clear();
            TB_Data.Clear();
            TB_Email.Clear();
            TB_Nome.Clear();
            TB_Telefone.Clear();
            this.condicao = "";
            Carregar_Dados();
        }

        private void teste(string oi) 
        {
            MessageBox.Show(oi);
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
