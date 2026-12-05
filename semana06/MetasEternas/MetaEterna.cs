using System;

namespace ProgramaMetasEternas
{
    public class MetaEterna : Meta
    {
        public MetaEterna(string nome, string descricao, string pontos)
            : base(nome, descricao, pontos)
        {
        }

        public override int RegistrarEvento()
        {
            return GetPontosNumericos();
        }

        public override bool EstaConcluida() => false;

        public override string ObterRepresentacaoEmTexto()
        {
            return $"MetaEterna:{GetNome()}|{GetDescricao()}|{GetPontos()}";
        }
    }
}