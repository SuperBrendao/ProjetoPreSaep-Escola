using System.Configuration;
using System.Windows.Forms;
using BANCO;
using Mysqlx.Prepare;

namespace Modelo1
{
    internal class TURMA : COMANDOS_BD
    {
        //
        //-----------------------------------------------------------------------------------------------------------------------------------
        //ATRIBUTOS
        public int idTurma { get; private set; }
        public string nomeTurma { get; private set; }
        public char turnoTurma { get; private set; }//m,t,n
        public string tipoTurma { get; private set; }
        //
        //-----------------------------------------------------------------------------------------------------------------------------------
        //METODOS
        public override bool Adicionar(string valores)
        {
            string tabela = "turma";
            string campos = "nome_turma,turno_turma,tipo_turma";
            return IntoValues(tabela, campos, valores);
        }
        public override bool Atualizar(string set)
        {
            string tabela = "turma";
            string condicao = $"id_{tabela}={this.idTurma}";
            return UpdateSetWere(tabela, set, condicao);
        }

        public override bool Remover(int id)
        {
            string tabela = "turma";
            string condicao = $"id_{tabela}={id}";
            return DeleteWere(tabela, condicao);
        }

        //BUSCAR DADOS DO BANCO
        public override void BuscarDadosDoBanco(string condicao)
        {
            try
            {
                using (MySql.Data.MySqlClient.MySqlDataReader dataReader = DataRead("turma", condicao))
                {
                    if (dataReader.Read())
                    {
                        this.idTurma = dataReader.GetInt32("id_turma");
                        this.nomeTurma = dataReader.GetString("nome_turma");
                        this.tipoTurma = dataReader.GetString("tipo_turma");
                        this.turnoTurma = dataReader.GetChar("turno_turma");
                    }
                }
            }
            catch  
            {
               
            }
        }
    }
}
