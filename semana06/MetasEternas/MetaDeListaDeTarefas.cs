using System;

namespace ProgramaMetasEternas
{
    public class MetaDeListaDeTarefas : Meta
    {
        private int _concluidas;
        private int _total;
        private int _bonus;

        public MetaDeListaDeTarefas(string nome, string descricao, string pontos, int total, int bonus, int concluidas = 0)
            : base(nome, descricao, pontos)
        {
            _total = total;
            _bonus = bonus;
            _concluidas = concluidas;
        }

        public override int RegistrarEvento()
        {
            if (_concluidas < _total)
            {
                _concluidas++;
                int pontosGanhos = GetPontosNumericos();

                if (_concluidas == _total)
                {
                    Console.WriteLine($"\n🎉 PARABÉNS! Você atingiu o objetivo e ganhou um BÔNUS de {_bonus} pontos! 🎉");
                    pontosGanhos += _bonus;
                }
                return pontosGanhos;
            }
            else
            {
                Console.WriteLine("Você já completou todas as etapas desta meta!");
                return 0;
            }
        }

        public override bool EstaConcluida() => _concluidas >= _total;

        public override string ObterDetalhesEmTexto()
        {
            string caixaStatus = EstaConcluida() ? "[X]" : "[ ]";
            return $"{caixaStatus} {GetNome()} ({GetDescricao()}) -- Concluída {_concluidas}/{_total} vezes";
        }

        public override string ObterRepresentacaoEmTexto()
        {
            return $"MetaDeListaDeTarefas:{GetNome()}|{GetDescricao()}|{GetPontos()}|{_bonus}|{_total}|{_concluidas}";
        }
    }
}