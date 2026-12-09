using System;

public abstract class Atividade
{
    private string _data;
    private int _duracaoMinutos;

    public Atividade(string data, int duracaoMinutos)
    {
        _data = data;
        _duracaoMinutos = duracaoMinutos;
    }

    protected int ObterDuracaoMinutos()
    {
        return _duracaoMinutos;
    }

    protected virtual string ObterNomeAtividade()
    {
        return GetType().Name;
    }

    public abstract double ObterDistancia();

    public abstract double ObterVelocidade();

    public abstract double ObterRitmo();

    public string ObterResumo()
    {
        return $"{_data} {ObterNomeAtividade()} ({_duracaoMinutos} min): Distância {ObterDistancia():F1} km, Velocidade: {ObterVelocidade():F1} km/h, Ritmo: {ObterRitmo():F2} min por km";
    }
}