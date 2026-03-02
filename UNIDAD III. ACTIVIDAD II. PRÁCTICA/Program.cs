using System.ComponentModel.DataAnnotations;

class Program
{
    static void err()
    {
        Console.WriteLine("Entrada inválida. Debe ingresar un número entero.\n");
    }

    static int ValidarEntero(string mensaje)
    {
        int valor;
        while (true)
        {
            try
            {
                Console.Write(mensaje);
                valor = int.Parse(Console.ReadLine());
                return valor;
            }
            catch (FormatException)
            {
                err();
            }
        }
    }


        static void Main(string[] args)
    {
        int Personas = 0, edad = 0;
        string nombre;

        //Validar cantidad de personas
        Personas = ValidarEntero("¿Cuántas personas desea ingresar? ");

        List<string> nombres = new List<string>();
        List<int> edades = new List<int>();

        // Solicitar datos
        for (int i = 0; i < Personas; i++)
        {
            Console.WriteLine($"\nPersona #{i + 1}");

            Console.Write("Nombre: ");
            nombre = Console.ReadLine();
            nombres.Add(nombre);

            // Validar edad con try-catch
           
            edad = ValidarEntero("Edad: ");

            edades.Add(edad);
        }

        // Caso especial: una sola persona
        if (Personas == 1)
        {
            Console.WriteLine("\n--- Resultado ---");
            Console.WriteLine($"Nombre: {nombres[0]}");

            if (edades[0] >= 18)
                Console.WriteLine("Es mayor de edad.");
            else
                Console.WriteLine("Es menor de edad.");

            return;
        }

        // Caso general
        Console.WriteLine("\n--- Lista Mayores ---");
        for (int i = 0; i < nombres.Count; i++)
        {
            if (edades[i] >= 18)
            {
                Console.WriteLine($"{nombres[i]} - {edades[i]} años");
            }
        }
        Console.WriteLine("\n--- Lista menores ---");
        for (int i = 0; i < nombres.Count; i++)
        {
            if (edades[i] < 18)
            {
                Console.WriteLine($"{nombres[i]} - {edades[i]} años");
            }
        }
    }
}