using System;

namespace Veterinaria.Models;

public class Mascota {
    public string Nombre { get; set; }
    public int Edad { get; set; }
    public string Tipo { get; set; }
    static public List<Mascota> ListaMascotas = new List<Mascota>();

    public Mascota(string nombre, int edad, string tipo) {
        Nombre = nombre;
        Edad = edad;
        Tipo = tipo;
    }

    public static void MostrarMascotas() {
        Console.WriteLine($"\nCANTIDAD DE MASCOTAS: {ListaMascotas.Count}");
        foreach (var mascota in ListaMascotas)
        {
            mascota.MostrarInfo();
            Console.WriteLine(" ");
        }
    }
        
    public virtual void MostrarInfo()
    {
        Console.WriteLine($"\nInformacion de Mascota *{this.GetType().Name}*");
        Console.WriteLine($"Nombre: {Nombre}");
        Console.WriteLine($"Edad: {Edad}");
        Console.WriteLine($"Tipo: {Tipo}");
    }
}
