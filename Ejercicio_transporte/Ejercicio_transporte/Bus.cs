using System;

public class Bus : Vehiculo
{
    private double tarifaPorKm;

    public Bus(string placa, int capacidad, double velocidad, double tarifa)
        : base(placa, capacidad, velocidad)
    {
        tarifaPorKm = tarifa;
    }

    public override double CalcularCostoViaje()
    {
        return GetKilometros() * tarifaPorKm;
    }

    public override void MostrarInformacion()
    {
        Console.WriteLine("Bus Urbano");
        Console.WriteLine("Placa: " + GetPlaca());
        Console.WriteLine("Km recorridos: " + GetKilometros());
        Console.WriteLine("Costo total: " + CalcularCostoViaje());
        Console.WriteLine("----------------------");
    }
}
