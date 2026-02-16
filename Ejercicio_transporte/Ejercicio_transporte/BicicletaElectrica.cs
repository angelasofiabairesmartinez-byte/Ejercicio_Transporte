using System;

public class BicicletaElectrica : Vehiculo
{
    private double costoEnergiaPorKm;

    public BicicletaElectrica(string placa, int capacidad, double velocidad, double costo)
        : base(placa, capacidad, velocidad)
    {
        costoEnergiaPorKm = costo;
    }

    public override double CalcularCostoViaje()
    {
        return GetKilometros() * costoEnergiaPorKm;
    }

    public override void MostrarInformacion()
    {
        Console.WriteLine("Bicicleta Electrica");
        Console.WriteLine("Placa: " + GetPlaca());
        Console.WriteLine("Km recorridos: " + GetKilometros());
        Console.WriteLine("Costo total: " + CalcularCostoViaje());
        Console.WriteLine("----------------------");
    }
}

