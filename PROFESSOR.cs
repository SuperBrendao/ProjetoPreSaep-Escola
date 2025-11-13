using BANCO;
using System.Windows.Forms;

namespace Modelo1
{
    internal class PROFESSOR : USER
    {
        //
        //-----------------------------------------------------------------------------------------------------------------------------------
        //ATRIBUTOS
        public string materiaProfessor { get; private set; } = "";
        //
        //-----------------------------------------------------------------------------------------------------------------------------------
        //METODOS
        public override bool Adicionar(string campos)
        {
            string tabela = "professor";
            string colunas = "Nome_professor,CPF_professor,DataNacimento_professor,NumeroTelefone_professor,Email_professor";
            return IntoValues(tabela, colunas, campos);
        }

        public override bool Atualizar(string set)
        {
            string tabela = "professor";
            string condicao = $"ID_Professor='{this.idUser}'";
            return UpdateSetWere(tabela, set, condicao);
        }

        public override bool Remover(int id)
        {
            string tabela = "professor";
            string condicao = $"ID_{tabela}='{id}'";
            return DeleteWere(tabela, condicao);
        }
        public override void BuscarDadosDoBanco(string condicao)//Buscar e conter
        {
            //SE NAO DAR ERRO
            try
            {
                //CRIAR OBJ.
                COMANDOS_BD c = new COMANDOS_BD();

                //VERIFICAR SE EXISTE ALGUM REGISTRO COM A {condicao}
                if (c.SelectFromWhere("*","professor",condicao))
                {
                    //USAR DataReader QUE ESTA NA CLASS CONEXAO_BD
                    using (MySql.Data.MySqlClient.MySqlDataReader dataReader = c.DataRead("professor", condicao))
                    {
                      //  MessageBox.Show("teste1");
                        //SE OUVER REGISTRO
                        if (dataReader.Read())
                        {
                          //  MessageBox.Show("teste");
                            //CONTER RESISTRO
                            this.idUser = dataReader.GetInt32("id_Professor");
                            this.nameUser = dataReader.GetString("nome_professor");
                            this.emailUser = dataReader.GetString("email_professor");
                            this.CPF = dataReader.GetString("CPF_PROFESSOR");
                            this.dataNacimentoUser = dataReader.GetDateTime("DataNacimento_professor");
                            this.numemroTelefoneUser = dataReader.GetString("NumeroTelefone_PROFESSOR");
                        }
                    }
                }

            }
            catch
            { }
        }
    }
}
