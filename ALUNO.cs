using BANCO;
namespace Modelo1
{
    internal class ALUNO : USER
    {
        //
        //-----------------------------------------------------------------------------------------------------------------------------------
        //ATRIBUTOS 
        public string serieAluno { get; private set; }

        //
        //-----------------------------------------------------------------------------------------------------------------------------------
        //METODOS

        //add
        public override bool Adicionar(string campos)
        {
            string tabela = "aluno";
            string colunas = "Nome_Aluno,CPF_Aluno,DataNacimento_Aluno,NumeroTelefone_Aluno,Email_Aluno";
            return IntoValues(tabela, colunas, campos);
        }

        //upd
        public override bool Atualizar(string set)
        {
            string tabela = "aluno";
            string condicao = $"ID_Aluno='{this.idUser}'";
            return UpdateSetWere(tabela, set, condicao);
        }

        //delet
        public override bool Remover(int id)
        {
            string tabela = "aluno";
            string condicao = $"ID_{tabela}='{id}'";
            return DeleteWere(tabela, condicao);
        }

        //buscar
        public override void BuscarDadosDoBanco(string condicao)//Buscar e conter
        {
            //SE NAO DAR ERRO
            try
            {
                //CRIAR OBJ.
                COMANDOS_BD c = new COMANDOS_BD();

                //VERIFICAR SE EXISTE ALGUM REGISTRO COM A {condicao}
                if (c.SelectFromWhere("*", "aluno", condicao))
                {
                    //USAR DataReader QUE ESTA NA CLASS CONEXAO_BD
                    using (MySql.Data.MySqlClient.MySqlDataReader dataReader = c.DataRead("aluno", condicao))
                    {
                        //SE OUVER REGISTRO
                        if (dataReader.Read())
                        {
                            //CONTER RESISTRO
                            this.idUser = dataReader.GetInt32("ID_Aluno");
                            this.nameUser = dataReader.GetString("Nome_Aluno");
                            this.emailUser = dataReader.GetString("Email_Aluno");
                            this.CPF = dataReader.GetString("CPF_Aluno");
                            this.dataNacimentoUser = dataReader.GetDateTime("DataNacimento_Aluno");
                            this.numemroTelefoneUser = dataReader.GetString("Email_Aluno");
                        }
                    }
                }
            }
            catch { }
        }
    }
}
