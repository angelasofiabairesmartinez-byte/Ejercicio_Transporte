using System;

public abstract class Vehiculo
{
    private string placa;
    private int capacidadPasajeros;
    private double velocidadMaxima;
    protected double kilometrosRecorridos;

    public Vehiculo(string placa, int capacidad, double velocidad)
    {
        this.placa = placa;
        this.capacidadPasajeros = capacidad;
        this.velocidadMaxima = velocidad;
        this.kilometrosRecorridos = 0;
    }

    public void RecorrerKilometros(double km)
    {
        kilometrosRecorridos += km;
    }

    public abstract double CalcularCostoViaje();
    public abstract void MostrarInformacion();

    public string GetPlaca()
    {
        return placa;
    }

    public double GetKilometros()
    {
        return kilometrosRecorridos;
    }
}
