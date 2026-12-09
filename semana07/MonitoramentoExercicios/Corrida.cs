using System;

public class Corrida : Atividade
{
    private double _distancia;

    public Corrida(string data, int duracaoMinutos, double distancia)
        : base(data, duracaoMinutos)
    {
        _distancia = distancia;
    }

    public override double ObterDistancia()
    {
        return _distancia;
    }

    public override double ObterVelocidade()
    {
        return (_distancia / ObterDuracaoMinutos()) * 60;
    }

    public override double ObterRitmo()
    {
        return ObterDuracaoMinutos() / _distancia;
    }
}