class Program
{
    static void Main(string[] args)
    {
        // Usar la clase Boligrafo
        Boligrafo b1 = new Boligrafo("Azul", 3);
        b1.Escribir("Hola mundo");
        b1.Escribir("Segunda línea");
        b1.Escribir("Última tinta");
        b1.Escribir("Esto ya no se escribe");

        // Usar la clase SmartPen
        SmartPen sp = new SmartPen("SmartPen Pro");
        sp.EscribirDigital("Intento sin conexión");
        sp.Conectar();
        sp.EscribirDigital("Ahora sí conectado");
    }
}
