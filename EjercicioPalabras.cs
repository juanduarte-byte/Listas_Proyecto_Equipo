using System;
using System.Collections.Generic;
using System.Linq;

namespace ListasProyecto
{
    /// <summary>
    /// Clase que implementa el Ejercicio 5: Listar palabras por letra
    /// Clasifica palabras en diferentes listas según su primera letra
    /// </summary>
    public class EjercicioPalabras
    {
        // Diccionario que almacena listas de palabras organizadas por letra inicial
        private Dictionary<char, List<string>> diccionarioPalabras;

        /// <summary>
        /// Constructor de la clase
        /// </summary>
        public EjercicioPalabras()
        {
            diccionarioPalabras = new Dictionary<char, List<string>>();
        }

        /// <summary>
        /// Método principal que ejecuta el ejercicio
        /// </summary>
        public void Ejecutar()
        {
            int opcion;
            bool continuar = true;

            Console.WriteLine("=== EJERCICIO 5: LISTAR PALABRAS POR LETRA ===");
            Console.WriteLine();

            while (continuar)
            {
                MostrarMenuPalabras();

                try
                {
                    Console.Write("Seleccione una opción: ");
                    opcion = int.Parse(Console.ReadLine());

                    switch (opcion)
                    {
                        case 1:
                            AgregarPalabra();
                            break;
                        case 2:
                            AgregarVariasPalabras();
                            break;
                        case 3:
                            MostrarPalabrasPorLetra();
                            break;
                        case 4:
                            MostrarTodasLasPalabras();
                            break;
                        case 5:
                            MostrarEstadisticas();
                            break;
                        case 6:
                            LimpiarPalabras();
                            break;
                        case 7:
                            continuar = false;
                            break;
                        default:
                            Console.WriteLine("Opción no válida. Intente nuevamente.");
                            break;
                    }

                    if (continuar && opcion != 7)
                    {
                        Console.WriteLine("\nPresione cualquier tecla para continuar...");
                        Console.ReadKey();
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Error: Debe ingresar un número válido.");
                    Console.WriteLine("Presione cualquier tecla para continuar...");
                    Console.ReadKey();
                }
            }
        }

        /// <summary>
        /// Muestra el menú de opciones para el ejercicio de palabras
        /// </summary>
        private void MostrarMenuPalabras()
        {
            Console.WriteLine("\n=== MENÚ DE PALABRAS ===");
            Console.WriteLine("1. Agregar una palabra");
            Console.WriteLine("2. Agregar varias palabras");
            Console.WriteLine("3. Mostrar palabras clasificadas por letra");
            Console.WriteLine("4. Mostrar todas las palabras");
            Console.WriteLine("5. Mostrar estadísticas");
            Console.WriteLine("6. Limpiar todas las palabras");
            Console.WriteLine("7. Volver al menú principal");
            Console.WriteLine();
        }

        /// <summary>
        /// Método para agregar una sola palabra
        /// </summary>
        private void AgregarPalabra()
        {
            Console.WriteLine("\n--- AGREGAR PALABRA ---");
            Console.Write("Ingrese una palabra: ");
            string palabra = Console.ReadLine();

            if (ValidarPalabra(palabra))
            {
                ClasificarPalabra(palabra.Trim());
                Console.WriteLine("¡Palabra agregada exitosamente!");
            }
        }

        /// <summary>
        /// Método para agregar varias palabras separadas por espacios o comas
        /// </summary>
        private void AgregarVariasPalabras()
        {
            Console.WriteLine("\n--- AGREGAR VARIAS PALABRAS ---");
            Console.WriteLine("Ingrese las palabras separadas por espacios o comas:");
            Console.Write("Palabras: ");
            string entrada = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(entrada))
            {
                Console.WriteLine("Error: No se ingresaron palabras.");
                return;
            }

            // Separar por espacios y comas
            string[] separadores = { " ", ",", ";", "\t" };
            string[] palabras = entrada.Split(separadores, StringSplitOptions.RemoveEmptyEntries);

            int palabrasAgregadas = 0;
            foreach (string palabra in palabras)
            {
                string palabraLimpia = palabra.Trim();
                if (ValidarPalabra(palabraLimpia))
                {
                    ClasificarPalabra(palabraLimpia);
                    palabrasAgregadas++;
                }
            }

            Console.WriteLine($"¡Se agregaron {palabrasAgregadas} palabras exitosamente!");
        }

        /// <summary>
        /// Valida si una palabra es válida (no vacía y solo contiene letras)
        /// </summary>
        /// <param name="palabra">Palabra a validar</param>
        /// <returns>True si es válida, False si no</returns>
        private bool ValidarPalabra(string palabra)
        {
            if (string.IsNullOrWhiteSpace(palabra))
            {
                Console.WriteLine("Error: La palabra no puede estar vacía.");
                return false;
            }

            // Verificar que solo contenga letras
            if (!palabra.All(c => char.IsLetter(c)))
            {
                Console.WriteLine($"Error: '{palabra}' contiene caracteres no válidos. Solo se permiten letras.");
                return false;
            }

            return true;
        }

        /// <summary>
        /// Clasifica una palabra en la lista correspondiente según su primera letra
        /// </summary>
        /// <param name="palabra">Palabra a clasificar</param>
        private void ClasificarPalabra(string palabra)
        {
            // Obtener la primera letra en mayúscula
            char primeraLetra = char.ToUpper(palabra[0]);

            // Si no existe una lista para esa letra, crearla
            if (!diccionarioPalabras.ContainsKey(primeraLetra))
            {
                diccionarioPalabras[primeraLetra] = new List<string>();
            }

            // Agregar la palabra (capitalizada) si no existe ya en la lista
            string palabraCapitalizada = CapitalizarPalabra(palabra);
            if (!diccionarioPalabras[primeraLetra].Contains(palabraCapitalizada))
            {
                diccionarioPalabras[primeraLetra].Add(palabraCapitalizada);
            }
        }

        /// <summary>
        /// Capitaliza una palabra (primera letra mayúscula, resto minúscula)
        /// </summary>
        /// <param name="palabra">Palabra a capitalizar</param>
        /// <returns>Palabra capitalizada</returns>
        private string CapitalizarPalabra(string palabra)
        {
            if (string.IsNullOrEmpty(palabra))
                return palabra;

            return char.ToUpper(palabra[0]) + palabra.Substring(1).ToLower();
        }

        /// <summary>
        /// Muestra las palabras clasificadas por letra inicial
        /// </summary>
        private void MostrarPalabrasPorLetra()
        {
            if (diccionarioPalabras.Count == 0)
            {
                Console.WriteLine("\nNo hay palabras clasificadas.");
                return;
            }

            Console.WriteLine("\n--- PALABRAS CLASIFICADAS POR LETRA ---");
            Console.WriteLine("═══════════════════════════════════════════════════");

            // Ordenar las letras alfabéticamente
            var letrasOrdenadas = diccionarioPalabras.Keys.OrderBy(k => k);

            int numeroLista = 1;
            foreach (char letra in letrasOrdenadas)
            {
                Console.WriteLine($"\nLista {numeroLista} - Letra '{letra}':");
                Console.WriteLine("─────────────────────────────────");
                
                var palabrasOrdenadas = diccionarioPalabras[letra].OrderBy(p => p);
                Console.WriteLine(string.Join(", ", palabrasOrdenadas));
                Console.WriteLine($"Total de palabras: {diccionarioPalabras[letra].Count}");
                
                numeroLista++;
            }

            Console.WriteLine("\n═══════════════════════════════════════════════════");
        }

        /// <summary>
        /// Muestra todas las palabras sin clasificar
        /// </summary>
        private void MostrarTodasLasPalabras()
        {
            if (diccionarioPalabras.Count == 0)
            {
                Console.WriteLine("\nNo hay palabras almacenadas.");
                return;
            }

            Console.WriteLine("\n--- TODAS LAS PALABRAS ---");
            Console.WriteLine("──────────────────────────");

            List<string> todasLasPalabras = new List<string>();
            foreach (var lista in diccionarioPalabras.Values)
            {
                todasLasPalabras.AddRange(lista);
            }

            var palabrasOrdenadas = todasLasPalabras.OrderBy(p => p);
            Console.WriteLine(string.Join(", ", palabrasOrdenadas));
            Console.WriteLine($"\nTotal de palabras: {todasLasPalabras.Count}");
        }

        /// <summary>
        /// Muestra estadísticas de las palabras clasificadas
        /// </summary>
        private void MostrarEstadisticas()
        {
            if (diccionarioPalabras.Count == 0)
            {
                Console.WriteLine("\nNo hay palabras para mostrar estadísticas.");
                return;
            }

            Console.WriteLine("\n--- ESTADÍSTICAS ---");
            Console.WriteLine("═══════════════════════");

            int totalPalabras = diccionarioPalabras.Values.Sum(lista => lista.Count);
            int totalLetras = diccionarioPalabras.Count;

            Console.WriteLine($"Total de palabras almacenadas: {totalPalabras}");
            Console.WriteLine($"Total de letras diferentes: {totalLetras}");
            Console.WriteLine($"Promedio de palabras por letra: {(double)totalPalabras / totalLetras:F2}");

            // Encontrar la letra con más palabras
            var letraConMasPalabras = diccionarioPalabras.OrderByDescending(kv => kv.Value.Count).First();
            Console.WriteLine($"Letra con más palabras: '{letraConMasPalabras.Key}' ({letraConMasPalabras.Value.Count} palabras)");

            // Encontrar la letra con menos palabras
            var letraConMenosPalabras = diccionarioPalabras.OrderBy(kv => kv.Value.Count).First();
            Console.WriteLine($"Letra con menos palabras: '{letraConMenosPalabras.Key}' ({letraConMenosPalabras.Value.Count} palabras)");

            Console.WriteLine("\nDetalle por letra:");
            Console.WriteLine("──────────────────");
            foreach (var kvp in diccionarioPalabras.OrderBy(kv => kv.Key))
            {
                Console.WriteLine($"Letra '{kvp.Key}': {kvp.Value.Count} palabras");
            }
        }

        /// <summary>
        /// Limpia todas las palabras almacenadas
        /// </summary>
        private void LimpiarPalabras()
        {
            if (diccionarioPalabras.Count == 0)
            {
                Console.WriteLine("\nNo hay palabras para limpiar.");
                return;
            }

            Console.WriteLine("\n--- LIMPIAR PALABRAS ---");
            Console.Write("¿Está seguro de eliminar todas las palabras? (s/n): ");
            string confirmacion = Console.ReadLine().ToLower();

            if (confirmacion == "s" || confirmacion == "si")
            {
                diccionarioPalabras.Clear();
                Console.WriteLine("¡Todas las palabras han sido eliminadas!");
            }
            else
            {
                Console.WriteLine("Operación cancelada.");
            }
        }
    }
}