using System;

class Program
{
    static void Main(string[] args)
    {

        Console.WriteLine("Nombre: Ángela sofía Baires");
        Console.WriteLine("Cuenta: 20251900129");
        Console.WriteLine("======================");

        Bus bus = new Bus("BUS123", 40, 80, 1.5);
        Taxi taxi = new Taxi("TAX456", 4, 120, 5, 2);
        BicicletaElectrica bici = new BicicletaElectrica("BICI789", 1, 35, 0.5);

        // Viaje de 10 km
        bus.RecorrerKilometros(10);
        taxi.RecorrerKilometros(10);
        bici.RecorrerKilometros(10);

        // Viaje de 30 km
        bus.RecorrerKilometros(30);
        taxi.RecorrerKilometros(30);
        bici.RecorrerKilometros(30);

        // Mostrar resultados
        bus.MostrarInformacion();
        taxi.MostrarInformacion();
        bici.MostrarInformacion();
    }
}
