using System;
namespace BANCO

{
    public class COMANDOS_BD : CONEXAO_BD
    {
        //
        //-----------------------------------------------------------------------------------------------------------------------------------
        //ATRIBUTOS

        //
        //-----------------------------------------------------------------------------------------------------------------------------------
        //METODOS


        //METODO INSERT SIMPLES
        public bool IntoValues(string tabela, string colunas, string valores)
        {
            string comando = $"INSERT INTO {tabela} ({colunas}) VALUES ({valores});";
            return ComandoBD(comando);
        }
        //METODO DELETE SIMPLES 
        public bool DeleteWere(string tabela, string condicao)
        {
            string codigo = $"DELETE FROM {tabela} WHERE {condicao};";
            return ComandoBD(codigo);
        }

        //METODO UPDATE SIMPLES
        public bool UpdateSetWere(string tabela, string set, string condicao)
        {
            string codigo = $"UPDATE {tabela} SET {set} WHERE {condicao};";
            return ComandoBD(codigo);
        }

        //METODO SELECT SIMPLES
        public bool SelectFromWhere(string colunas, string tabela, string condicao)
        {
            string comando = $"SELECT {colunas} FROM {tabela} WHERE {condicao};";
            return ComandoBD(comando);
        }

        public int NumeroDeRegistros( string tabela, string condicao) 
        {
            string comando = $"SELECT COUNT(*) FROM {tabela} WHERE {condicao};";
            MySql.Data.MySqlClient.MySqlConnection conexao = ConexaoBD();
            MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(comando, conexao);
            //System.Windows.Forms.MessageBox.Show(comando);
          
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        //METODO READ
        public MySql.Data.MySqlClient.MySqlDataReader DataRead(string tabela, string condicao)
        {
            string comando = $"SELECT * FROM {tabela} WHERE {condicao};";
            MySql.Data.MySqlClient.MySqlConnection conexao = ConexaoBD();
            MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(comando, conexao);
            return cmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection);
        }
        //


        //
        //-----------------------------------------------------------------------------------------------------------------------------------
        //BUSCA DADOS
        public virtual void BuscarDadosDoBanco(string condicao) { }
        public virtual bool Adicionar(string valores) { return false; }
        public virtual bool Remover(int id) { return false; }
        public virtual bool Atualizar(string set) { return false; }
    }
}