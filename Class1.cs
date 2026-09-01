using System;

public class Boligrafo
{
    private int capacidadTintaMaxima;
    private int cantidadTinta;
    private string grosorPunta;
    private string color;

    public Boligrafo(string color, string grosorPunta)
    {
        this.capacidadTintaMaxima = 100;
        this.cantidadTinta = 80;
        this.color = color;
        this.grosorPunta = grosorPunta;
    }

    public string Escribir(string texto)
    {
        int gastoTinta = texto.Length;

        if (grosorPunta.ToLower() == "grueso")
        {
            gastoTinta *= 2;
        }

        if (cantidadTinta >= gastoTinta)
        {
            cantidadTinta -= gastoTinta;
            return $"{color}: {texto}";
        }
        else
        {
            return "No alcanza la tinta";
        }
    }
    public string Recargar(int cantidad)
    {
        int tintaFinal = cantidadTinta + cantidad;

        if (tintaFinal > capacidadTintaMaxima)
        {
            int sobrante = tintaFinal - capacidadTintaMaxima;
            cantidadTinta = capacidadTintaMaxima;
            return $"Se recargó la lapicera y sobró {sobrante} de tinta.";
        }
        else
        {
            cantidadTinta = tintaFinal;
            return "Lapicera recargada";
        }
    }
    public void MostrarEstado()
    {
        Console.WriteLine($"Bolígrafo {color}, punta {grosorPunta}, tinta: {cantidadTinta}/{capacidadTintaMaxima}");
    }
}
