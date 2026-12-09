using System;

public class Natacao : Atividade
{
    private int _voltas;

    public Natacao(string data, int duracaoMinutos, int voltas)
        : base(data, duracaoMinutos)
    {
        _voltas = voltas;
    }

    protected override string ObterNomeAtividade()
    {
        return "Natação";
    }

    public override double ObterDistancia()
    {
        return _voltas * 50 / 1000.0;
    }

    public override double ObterVelocidade()
    {
        return (ObterDistancia() / ObterDuracaoMinutos()) * 60;
    }

    public override double ObterRitmo()
    {
        return ObterDuracaoMinutos() / ObterDistancia();
    }
}