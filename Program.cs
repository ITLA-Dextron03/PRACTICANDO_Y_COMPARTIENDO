using Veterinaria.Models;

namespace Veterinaria;
class Program {

    static void Main(string[] args)
    {

        void AgregarMascota<T>(Func<T> factory) where T : Mascota
        {
            var mascota = factory();
            Mascota.ListaMascotas.Add(mascota);
        }


        void MostrarMenu()
        {
            Console.WriteLine("\nMENU PRINCIPAL:");
            Console.WriteLine("1.Mostrar Mascotas\n2.Agregar Mascota\n3.Salir");
        }

        int opcion = 0;
        do
        {
            MostrarMenu();
            Console.Write("Elige la opcion: ");
            if (int.TryParse(Console.ReadLine(), out opcion)) {
                switch (opcion) {
                    case 1:
                        Mascota.MostrarMascotas();
                        break;

                    case 2:
                        Console.WriteLine("Elige tipo de mascota:");
                        Console.WriteLine("1. Perro");
                        Console.WriteLine("2. Pez");

                        int tipo = int.Parse(Console.ReadLine()!);

                        Console.Write("Nombre: ");
                        string nombre = Console.ReadLine()!;

                        Console.Write("Edad: ");
                        int edad = int.Parse(Console.ReadLine()!);

                        switch(tipo)
                        {
                            case 1:
                                Console.Write("Raza: ");
                                string raza = Console.ReadLine()!;
                                Console.Write("Peso: ");
                                int peso = int.Parse(Console.ReadLine()!);

                                AgregarMascota(() => new Perro(nombre, edad, raza, peso));
                                break;

                            case 2:
                                Console.Write("Color: ");
                                string color = Console.ReadLine()!;

                                AgregarMascota(() => new Pez(nombre, edad, "Pez", color));
                                break;
                        }
                    break;

                    default:
                        Console.WriteLine("Opcion no reconocida.");
                    break;
                }
            }
        } while (opcion != 3);
        Console.WriteLine("Programa terminado.");
    }
}
