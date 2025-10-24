using System;

class Program
{
    const int TOPE_CM = 6000;
    static int excedente = 0;

    static void Main()
    {
        mostrarMenu();
    }

    static void mostrarMenu()
    {
        Console.WriteLine("=== Menú de Gestión de Ventanas ===");
        Console.WriteLine("1. Crear nueva ventana");
        Console.WriteLine("2. Salir");
        Console.Write("Seleccione una opción: ");

        bool opcion = false;
        while (!opcion)
        {
            switch (Console.ReadLine())
            {
                case "1":
                    Console.Clear();
                    crearVentana();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\n=== Presione una tecla para volver atras ===");
                    Console.ResetColor();
                    Console.ReadLine();
                    opcion = true;
                    break;
                case "2":
                    Console.WriteLine("Saliendo del programa...");
                    opcion = true;
                    break;
                default:
                    Console.WriteLine("Opción inválida. Intente de nuevo:");
                    break;
            }
        }

        static int LeerEnteroPositivo()
        {
            while (true)
            {
                string input = Console.ReadLine();
                if (int.TryParse(input, out int valor) && valor > 0)
                    return valor;

                Console.WriteLine("Ingrese un número entero positivo.");
            }
        }

        static decimal LeerDecimalPositivo()
        {
            while (true)
            {
                string input = Console.ReadLine();
                if (decimal.TryParse(input, out decimal valor) && valor > 0)
                    return valor;

                Console.WriteLine("Ingrese un número decimal positivo.");
            }
        }

        static void crearVentana()
        {
            Console.WriteLine("Ingrese el precio por cada 1000 cm (puede usar decimales):");
            decimal precioPor1000 = LeerDecimalPositivo();

            int numeroVentana = 1;
            bool seguir = true;

            while (seguir)
            {
                Console.WriteLine($"\n Ventana #{numeroVentana}");
                int totalCm = excedente;
                excedente = 0;

                Console.WriteLine($"Excedente anterior: {totalCm}cm");

                while (totalCm < TOPE_CM)
                {
                    Console.WriteLine($"Ingrese centímetros de la barra (total actual: {totalCm}cm):");
                    int barra = LeerEnteroPositivo();

                    if (totalCm + barra <= TOPE_CM)
                    {
                        totalCm += barra;
                    }
                    else
                    {
                        int espacio = TOPE_CM - totalCm;
                        totalCm += espacio;
                        excedente = barra - espacio;
                        Console.WriteLine($" Se usaron {espacio}cm. Se guardan {excedente}cm para la próxima ventana.");
                        break;
                    }
                }

                decimal precio = (totalCm / 1000m) * precioPor1000;
                Console.WriteLine($"\n Ventana #{numeroVentana} creada con {totalCm}cm. Precio: ${precio:F2}");

                Console.WriteLine("\n¿Desea crear otra ventana? (s/n)");
                string respuesta = Console.ReadLine().ToLower();
                if (respuesta != "s") seguir = false;

                numeroVentana++;
            }

            Console.WriteLine($"\nPrograma finalizado. Excedente restante: {excedente}cm");
        }
    }
}
