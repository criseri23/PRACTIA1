using System;

namespace AutoDrive
{
    public class Vehiculo
    {
        private string marca;

        public string Marca
        {
            get { return marca; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    marca = value;
                }
                else
                {
                    marca = "Sin Marca";
                }
            }
        }

        public Vehiculo(string marca)
        {
            Marca = marca;
        }

        public virtual string Arrancar()
        {
            return Marca + " ha arrancado.";
        }
    }
}