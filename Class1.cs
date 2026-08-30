using System;

public class Boligrafo
{
    public string Color { get; set; }
    public int Tinta { get; set; }

    public Boligrafo(string color, int tintaInicial)
    {
        Color = color;
        Tinta = tintaInicial;
    }

    public void Escribir(string texto)
    {
        if (Tinta > 0)
        {
            Console.WriteLine($"{Color}: {texto}");
            Tinta--;
        }
        else
        {
            Console.WriteLine("No queda tinta en el bolígrafo.");
        }
    }
}

