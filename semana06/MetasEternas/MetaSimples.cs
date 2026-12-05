using System;

namespace ProgramaMetasEternas
{
    public class MetaSimples : Meta
    {
        private bool _estaConcluida;

        public MetaSimples(string nome, string descricao, string pontos, bool estaConcluida = false)
            : base(nome, descricao, pontos)
        {
            _estaConcluida = estaConcluida;
        }

        public override int RegistrarEvento()
        {
            if (!_estaConcluida)
            {
                _estaConcluida = true;
                return GetPontosNumericos();
            }
            else
            {
                Console.WriteLine("Esta meta simples já foi concluída anteriormente!");
                return 0;
            }
        }

        public override bool EstaConcluida() => _estaConcluida;

        public override string ObterRepresentacaoEmTexto()
        {
            return $"MetaSimples:{GetNome()}|{GetDescricao()}|{GetPontos()}|{_estaConcluida}";
        }
    }
}