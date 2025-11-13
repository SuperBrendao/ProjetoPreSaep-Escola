using BANCO;

namespace Modelo1
{
    internal class BOLETIM : COMANDOS_BD
    {
        //
        //-----------------------------------------------------------------------------------------------------------------------------------
        //ATRIBUTOS
        public int idBoletim { get; private set; }
        public int idProfessor { get; private set; }
        public int idAluno { get; private set; }
        public int nota1 { get; private set; }
        public int nota2 { get; private set; }
        public int nota3 { get; private set; }
        //
        //-----------------------------------------------------------------------------------------------------------------------------------
        //

        private int notaAprovatoAno = 60;
        private int notaRecuperacaoAno = 50;
        //
        private int notaAprovatoTrimestes = 22;
        //
        //-----------------------------------------------------------------------------------------------------------------------------------
        //METODOS

        //adicionar
        public override bool Adicionar(string valores)
        {
            string tabela = "boletim";
            string campos = "id_professor,id_aluno,nota1,nota2,nota3";
            return IntoValues(tabela, campos, valores);
        }

        //ipd
        public override bool Atualizar(string set)
        {
            string tabela = "boletim";
            string condicao = $"id_boletim={this.idBoletim}";
            return UpdateSetWere(tabela, set, condicao);
        }

        //remover
        public override bool Remover(int id)
        {
            string tabela = "boletim";
            return DeleteWere(tabela, $"id_{tabela}={id}");
        }

        //buscar dados
        public override void BuscarDadosDoBanco(string condicao)
        {
            try
            {
                using (MySql.Data.MySqlClient.MySqlDataReader dataReader = DataRead("boletim", condicao))
                {
                    if (dataReader.Read())
                    {
                        this.idBoletim = dataReader.GetInt32("id_boletim");
                        this.idProfessor = dataReader.GetInt32("id_professor");
                        this.idAluno = dataReader.GetInt32("id_aluno");
                        this.nota1 = dataReader.GetInt32("nota1");
                        this.nota2 = dataReader.GetInt32("nota2");
                        this.nota3 = dataReader.GetInt32("nota3");
                    }
                }
            }
            catch { }
        }

        //RETORNAR ESTADO DO ALUNO NO ANO
        public string EstadoAlunoAno()
        {
            int soma = this.nota1 + this.nota2 + this.nota3;
            return (soma >= notaAprovatoAno) ? "aprovado" : (soma >= notaRecuperacaoAno) ? "recuperação" : "reprovado";
        }

        //RETORNA ESTADO DO ALUNO TRIMESTRE
        public string EstadoAlunoTrimestre(int nota)
        {
            return (nota >= notaAprovatoTrimestes) ? "aprovado" : "recuperação";
        }
    }
}
