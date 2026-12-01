using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Lista do tipo da classe base: aceita qualquer figura derivada
        List<Figura> figuras = new List<Figura>();

        figuras.Add(new Quadrado("Vermelho", 3));
        figuras.Add(new Retangulo("Azul", 4, 5));
        figuras.Add(new Circulo("Verde", 6));

        foreach (Figura figura in figuras)
        {
            // Polimorfismo: a mesma linha chama o ObterArea() de cada tipo
            string cor = figura.ObterCor();
            double area = figura.ObterArea();

            Console.WriteLine($"A figura {cor} tem área de {area:F2}.");
        }
    }
}
