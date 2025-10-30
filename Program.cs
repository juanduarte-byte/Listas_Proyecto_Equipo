using System;

namespace ListasProyecto
{
    /// <summary>
    /// Programa principal que contiene el menú para seleccionar entre los ejercicios de listas
    /// Ejercicio 4: Eliminar y ordenar productos
    /// Ejercicio 5: Listar palabras por letra
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            int opcion;
            bool continuar = true;

            Console.WriteLine("=== PROYECTO DE LISTAS ===");
            Console.WriteLine("Ejercicios 4 y 5");
            Console.WriteLine();

            while (continuar)
            {
                MostrarMenu();
                
                try
                {
                    Console.Write("Seleccione una opción: ");
                    opcion = int.Parse(Console.ReadLine());

                    switch (opcion)
                    {
                        case 1:
                            EjercicioProductos ejercicio4 = new EjercicioProductos();
                            ejercicio4.Ejecutar();
                            break;
                        case 2:
                            EjercicioPalabras ejercicio5 = new EjercicioPalabras();
                            ejercicio5.Ejecutar();
                            break;
                        case 3:
                            continuar = false;
                            Console.WriteLine("¡Gracias por usar el programa!");
                            break;
                        default:
                            Console.WriteLine("Opción no válida. Intente nuevamente.");
                            break;
                    }

                    if (continuar)
                    {
                        Console.WriteLine("\nPresione cualquier tecla para continuar...");
                        Console.ReadKey();
                        Console.Clear();
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Error: Debe ingresar un número válido.");
                    Console.WriteLine("Presione cualquier tecla para continuar...");
                    Console.ReadKey();
                    Console.Clear();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error inesperado: {ex.Message}");
                    Console.WriteLine("Presione cualquier tecla para continuar...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }

        /// <summary>
        /// Muestra el menú principal del programa
        /// </summary>
        static void MostrarMenu()
        {
            Console.WriteLine("=== MENÚ PRINCIPAL ===");
            Console.WriteLine("1. Ejercicio 4 - Eliminar y ordenar productos");
            Console.WriteLine("2. Ejercicio 5 - Listar palabras por letra");
            Console.WriteLine("3. Salir");
            Console.WriteLine();
        }
    }
}