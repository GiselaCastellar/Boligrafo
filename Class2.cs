using System;

public class SmartPen
{
    public string Marca { get; private set; }
    public bool Conectado { get; private set; }

    public SmartPen(string marca)
    {
        Marca = marca;
        Conectado = false;
    }

    public string Conectar()
    {
        Conectado = true;
        return $"{Marca} conectado vía Bluetooth.";
    }

    public string Desconectar()
    {
        Conectado = false;
        return $"{Marca} desconectado.";
    }
}
