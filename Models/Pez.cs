using System;

namespace Veterinaria.Models
{
    public class Pez : Mascota
    {
        public string Color { get; set; }

        public Pez(string nombre, int edad, string tipo, string color) : base(nombre, edad, tipo)
        {
            Color = color;
        }

        public Pez() : base("", 0, "") { }

        public override void MostrarInfo()
        {
            base.MostrarInfo();
            Console.WriteLine($"Color: {Color}");
        }
    }
}