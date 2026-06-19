using System;
using System.Collections.Generic;

namespace AutoDrive
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Vehiculo> vehiculos = new List<Vehiculo>();

            vehiculos.Add(new AutoElectrico("Tesla", 550));
            vehiculos.Add(new Camioneta("Toyota Hilux", true));
            vehiculos.Add(new AutoElectrico("Nissan Leaf", 380));
            vehiculos.Add(new Camioneta("Ford Ranger", false));

            Console.WriteLine("=== CONCESIONARIA AUTODRIVE ===");
            Console.WriteLine();

            foreach (Vehiculo vehiculo in vehiculos)
            {
                Console.WriteLine(vehiculo.Arrancar());
            }

            Console.ReadKey();
        }
    }
}