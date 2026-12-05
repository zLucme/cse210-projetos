using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Figura> figuras = new List<Figura>();

        figuras.Add(new Quadrado("Vermelho", 4.0));
        figuras.Add(new Retangulo("Azul", 5.0, 3.0));
        figuras.Add(new Circulo("Verde", 2.5));

        foreach (Figura figura in figuras)
        {
            Console.WriteLine($"Cor: {figura.ObterCor()} - Área: {figura.ObterArea():F2}");
        }
    }
}
