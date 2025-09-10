using System;

namespace Veterinaria.Models {
    public class Perro : Mascota {
        public int Peso { get; set; }

        public Perro(string Nombre, int Edad, string Tipo, int peso)
        : base(Nombre, Edad, Tipo)
        {
            Peso = peso;
        }
        
        public Perro() : base("", 0, "") { }
        
        public override void MostrarInfo(){
            base.MostrarInfo();
            Console.WriteLine($"Peso: {Peso}");
        }
    }
}