using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== REGISTRO DE PERSONAS ===\n");

        int cantidadPersonas = SolicitarCantidadPersonas();
        List<string> nombres = new List<string>();
        List<int> edades = new List<int>();

        // Registrar cada persona
        for (int i = 0; i < cantidadPersonas; i++)
        {
            Console.WriteLine($"\n--- Persona {i + 1} ---");

            // Solicitar nombre con validación de solo letras y espacios
            string nombre = SolicitarNombre();
            nombres.Add(nombre);

            // Solicitar edad con validación
            int edad = SolicitarEdad();
            edades.Add(edad);
        }

        Console.WriteLine("\n========================================\n");

        // Caso especial: una sola persona
        if (cantidadPersonas == 1)
        {
            string nombre = nombres[0];
            int edad = edades[0];
            string mensaje = edad >= 18 ? "mayor" : "menor";
            Console.WriteLine($"{nombre} tiene {edad} años y es {mensaje} de edad.");
        }
        else // Caso general: dos o más personas
        {
            // 1. Mostrar lista general
            Console.WriteLine("=== LISTA GENERAL DE PERSONAS REGISTRADAS ===\n");
            for (int i = 0; i < cantidadPersonas; i++)
            {
                Console.WriteLine($"{nombres[i]} - {edades[i]} años");
            }

            Console.WriteLine("\n----------------------------------------\n");

            // 2. Clasificar en mayores y menores de edad
            List<string> mayoresNombres = new List<string>();
            List<int> mayoresEdades = new List<int>();
            List<string> menoresNombres = new List<string>();
            List<int> menoresEdades = new List<int>();

            for (int i = 0; i < cantidadPersonas; i++)
            {
                if (edades[i] >= 18)
                {
                    mayoresNombres.Add(nombres[i]);
                    mayoresEdades.Add(edades[i]);
                }
                else
                {
                    menoresNombres.Add(nombres[i]);
                    menoresEdades.Add(edades[i]);
                }
            }

            // 3. Mostrar listados separados (solo si tienen datos)
            if (mayoresNombres.Count > 0)
            {
                Console.WriteLine("=== MAYORES DE EDAD (18 años o más) ===\n");
                for (int i = 0; i < mayoresNombres.Count; i++)
                {
                    Console.WriteLine($"{mayoresNombres[i]} - {mayoresEdades[i]} años");
                }
                Console.WriteLine();
            }

            if (menoresNombres.Count > 0)
            {
                Console.WriteLine("=== MENORES DE EDAD (menos de 18 años) ===\n");
                for (int i = 0; i < menoresNombres.Count; i++)
                {
                    Console.WriteLine($"{menoresNombres[i]} - {menoresEdades[i]} años");
                }
                Console.WriteLine();
            }
        }

        Console.WriteLine("\n=== PROGRAMA FINALIZADO ===");
    }

    static int SolicitarCantidadPersonas()
    {
        int cantidad;
        Console.Write("Ingrese la cantidad de personas a registrar: ");

        while (!int.TryParse(Console.ReadLine(), out cantidad) || cantidad < 1)
        {
            Console.Write("VALOR NO VÁLIDO. Debe ingresar un número entero mayor o igual a 1: ");
        }

        return cantidad;
    }

    static string SolicitarNombre()
    {
        string nombre;

        while (true)
        {
            Console.Write("Nombre: ");
            nombre = Console.ReadLine().Trim();

            // Validar que no esté vacío
            if (string.IsNullOrWhiteSpace(nombre))
            {
                Console.WriteLine("NOMBRE NO VÁLIDO. El nombre no puede estar vacío.");
                continue;
            }

            // Validar que solo contenga letras y espacios
            bool esValido = nombre.All(c => char.IsLetter(c) || char.IsWhiteSpace(c));

            if (!esValido)
            {
                Console.WriteLine("NOMBRE NO VÁLIDO. Solo se permiten letras y espacios.");
                continue;
            }

            // Capitalizar el nombre (primera letra de cada palabra en mayúscula)
            nombre = System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(nombre.ToLower());
            break;
        }

        return nombre;
    }

    static int SolicitarEdad()
    {
        int edad;
        Console.Write("Edad: ");

        while (!int.TryParse(Console.ReadLine(), out edad) || edad < 0 || edad > 120)
        {
            Console.Write("EDAD NO VÁLIDA. Ingrese un número entre 0 y 120: ");
        }

        return edad;
    }
}
