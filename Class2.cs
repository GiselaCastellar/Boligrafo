using System;

public class SmartPen
{
    public string Marca { get; set; }
    public bool Conectado { get; set; }

    public SmartPen(string marca)
    {
        Marca = marca;
        Conectado = false;
    }

    public void Conectar()
    {
        Conectado = true;
        Console.WriteLine($"{Marca} conectado vía Bluetooth.");
    }

    public void EscribirDigital(string texto)
    {
        if (Conectado)
        {
            Console.WriteLine($"[{Marca}] escribe digitalmente: {texto}");
        }
        else
        {
            Console.WriteLine("El SmartPen no está conectado.");
        }
    }
}
