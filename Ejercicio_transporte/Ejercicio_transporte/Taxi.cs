using System;

public class Taxi : Vehiculo
{
    private double tarifaBase;
    private double tarifaPorKm;

    public Taxi(string placa, int capacidad, double velocidad, double baseTarifa, double tarifa)
        : base(placa, capacidad, velocidad)
    {
        tarifaBase = baseTarifa;
        tarifaPorKm = tarifa;
    }

    public override double CalcularCostoViaje()
    {
        return tarifaBase + (GetKilometros() * tarifaPorKm);
    }

    public override void MostrarInformacion()
    {
        Console.WriteLine("Taxi");
        Console.WriteLine("Placa: " + GetPlaca());
        Console.WriteLine("Km recorridos: " + GetKilometros());
        Console.WriteLine("Costo total: " + CalcularCostoViaje());
        Console.WriteLine("----------------------");
    }
}
