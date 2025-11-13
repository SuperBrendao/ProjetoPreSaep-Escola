using BANCO;
using System;


namespace Modelo1
{
    abstract class USER : COMANDOS_BD // Changed class to abstract to fix CS0513
    {
        //-----------------------------------------------------------------------------------------------------------------------------------
        //ATRIBUIR
        public int idUser { get; protected set; }
        public string nameUser { get; protected set; }
        public string CPF { get; protected set; }
        public DateTime dataNacimentoUser { get; protected set; }
        public string emailUser { get; protected set; }
        public string numemroTelefoneUser { get; protected set; }
        //-----------------------------------------------------------------------------------------------------------------------------------
    }
}
