using System;
using System.Text.RegularExpressions;

namespace AutoDrive
{
    public class Camioneta : Vehiculo
    {
        public bool Traccion4x4 { get; set; }

        public Camioneta(string marca, bool traccion4x4)
            : base(marca)
        {
            Traccion4x4 = traccion4x4;
        }

        public override string Arrancar()
        {
            if (Traccion4x4)
            {
                return Marca + " arrancó con tracción 4x4 activada.";
            }
            else
            {
                return Marca + " arrancó con tracción simple.";
            }
        }
    }
}