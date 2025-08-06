using System;
using System.Collections.Generic;

class Program
{
    static List<string> historial = new List<string>();

    static void Main(string[] args)
    {
        double resultado = 0;
        bool continuar = true;

        Console.WriteLine("=== Calculadora Avanzada en C# ===");

        while (continuar)
        {
            MostrarMenu();

            Console.Write("Selecciona una opcion: ");
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    resultado = RealizarOperacion();
                    break;
                case "2":
                    MostrarHistorial();
                    break;
                case "3":
                    continuar = false;
                    break;
                default:
                    Console.WriteLine("Opción no válida. Intenta de nuevo.\n");
                    break;
            }
        }

        Console.WriteLine("¡Gracias por usar la calculadora!");
    }

    static void MostrarMenu()
    {
        Console.WriteLine("\n--- Menú ---");
        Console.WriteLine("1. Nueva operación");
        Console.WriteLine("2. Ver historial");
        Console.WriteLine("3. Salir");
    }
    
    static double RealizarOperacion()
    {
        try
        {
            Console.Write("Ingresa el primer número: ");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Ingresa el segundo número: ");
            double num2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Selecciona operación (+, -, *, /): ");
            string op = Console.ReadLine();

            double resultado = 0;

            switch (op)
            {
                case "+":
                    resultado = num1 + num2;
                    break;
                case "-":
                    resultado = num1 - num2;
                    break;
                case "*":
                    resultado = num1 * num2;
                    break;
                case "/":
                    if (num2 == 0)
                    {
                        Console.WriteLine("❌ Error: División entre cero.");
                        return 0;
                    }
                    resultado = num1 / num2;
                    break;
                default:
                    Console.WriteLine("❌ Operación inválida.");
                    return 0;
            }

            string operacion = $"{num1} {op} {num2} = {resultado}";
            historial.Add(operacion);
            Console.WriteLine($"✅ Resultado: {resultado}\n");

            return resultado;
        }
        catch (FormatException)
        {
            Console.WriteLine("❌ Entrada inválida. Intenta con números válidos.\n");
            return 0;
        }
    }

    static void MostrarHistorial()
    {
        Console.WriteLine("\n--- Historial de operaciones ---");

        if (historial.Count == 0)
        {
            Console.WriteLine("Aún no has realizado operaciones.");
        }
        else
        {
            foreach (var item in historial)
            {
                Console.WriteLine(item);
            }
        }

        Console.WriteLine(); // Espacio extra
    }
}