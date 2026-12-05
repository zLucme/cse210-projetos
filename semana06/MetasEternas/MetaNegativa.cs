using System;

namespace ProgramaMetasEternas
{
    public class MetaNegativa : Meta
    {
        private int _deslizes;

        public MetaNegativa(string nome, string descricao, string pontosPenalidade, int deslizes = 0)
            : base(nome, descricao, pontosPenalidade)
        {
            _deslizes = deslizes;
        }

        public override int RegistrarEvento()
        {
            _deslizes++;
            int penalidade = GetPontosNumericos();
            Console.WriteLine($"\n⚠️ Que pena! Você cedeu a este mau hábito e perdeu {penalidade} pontos. Não desista, tente novamente!");
            return -penalidade;
        }

        public override bool EstaConcluida() => false;

        public override string ObterDetalhesEmTexto()
        {
            return $"[!] {GetNome()} ({GetDescricao()}) -- Penalidade: -{GetPontos()} pts | Deslizes: {_deslizes}";
        }

        public override string ObterRepresentacaoEmTexto()
        {
            return $"MetaNegativa:{GetNome()}|{GetDescricao()}|{GetPontos()}|{_deslizes}";
        }
    }
}