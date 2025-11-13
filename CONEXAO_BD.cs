using MySql.Data.MySqlClient;
using System.Windows.Forms;


namespace BANCO
{
    public class CONEXAO_BD
    {
        // Atributos para conexao BancoDeDados
        private string server = "localhost";
        private string database = "EscolaSaep";
        private string uid = "root";
        private string password = "";

        // Construtor para inicializar o comando
        private string comando;

        //construtor
        public CONEXAO_BD()
        {
            comando = $"server='{server}';database='{database}';uid='{uid}';pwd='{password}';";
        }

        // Fazer Conexao
        public MySqlConnection ConexaoBD()
        {
            MySqlConnection conexao = new MySqlConnection(comando);
            conexao.Open();
            return conexao;

        }

        //Efetuar Comandos
        protected bool ComandoBD(string codigoBD)
        {
          //MessageBox.Show(codigoBD);
            try
            {
                using (var conexao = new CONEXAO_BD().ConexaoBD())
                {
                    using (var comandoBD = new MySqlCommand(codigoBD, conexao))
                    {
                        comandoBD.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch
            {
                return false;
            }
        }
    }
}