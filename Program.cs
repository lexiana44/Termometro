using System;
using Termometro;
class Program
{
    static void Main(string[] args)
    {

        termometro termometro1 = new termometro(25);
        termometro termometro2 = new termometro(10);

        Console.WriteLine("Termómetro 1");
        Console.WriteLine("Celsius: " + termometro1.GetTemperaturaCelsius());
        Console.WriteLine("Fahrenheit: " + termometro1.obtenerFahrenheit());
        Console.WriteLine("Kelvin: " + termometro1.obtenerKelvin());

        Console.WriteLine();

        termometro1.SetTemperaturaCelsius(-100);

        Console.WriteLine("Nueva temperatura:");
        Console.WriteLine("Celsius: " + termometro1.GetTemperaturaCelsius());
        Console.WriteLine("Fahrenheit: " + termometro1.obtenerFahrenheit());
        Console.WriteLine("Kelvin: " + termometro1.obtenerKelvin());
    }
}