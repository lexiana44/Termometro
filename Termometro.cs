using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Termometro
{
    class termometro
    {
        private double temperaturaCelsius;

        public termometro(double temperatura)
        {
            SetTemperaturaCelsius(temperatura);
        }

        public double GetTemperaturaCelsius()
        {
            return temperaturaCelsius;
        }

        public void SetTemperaturaCelsius(double temperatura)
        {
            if (temperatura >= -273.15)
            {
                temperaturaCelsius = temperatura;
            }
            else
            {
                Console.WriteLine("Temperatura inválida");
            }
        }

        public double obtenerFahrenheit()
        {
            return (temperaturaCelsius * 9 / 5) + 32;
        }

        public double obtenerKelvin()
        {
            return temperaturaCelsius + 273.15;
        }
    }
}
