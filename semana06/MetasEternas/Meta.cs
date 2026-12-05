using System;

namespace ProgramaMetasEternas
{
    public abstract class Meta
    {
        private string _nome;
        private string _descricao;
        private string _pontos;

        public Meta(string nome, string descricao, string pontos)
        {
            _nome = nome;
            _descricao = descricao;
            _pontos = pontos;
        }

        public string GetNome() => _nome;
        public string GetDescricao() => _descricao;
        public string GetPontos() => _pontos;
        public int GetPontosNumericos() => int.Parse(_pontos);

        public abstract int RegistrarEvento();
        public abstract bool EstaConcluida();
        public abstract string ObterRepresentacaoEmTexto();

        public virtual string ObterDetalhesEmTexto()
        {
            string caixaStatus = EstaConcluida() ? "[X]" : "[ ]";
            return $"{caixaStatus} {_nome} ({_descricao})";
        }
    }
}