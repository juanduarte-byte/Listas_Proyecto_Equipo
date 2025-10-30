using System;
using System.Collections.Generic;
using System.Linq;

namespace ListasProyecto
{
    /// <summary>
    /// Clase que implementa el Ejercicio 4: Eliminar y ordenar productos
    /// Permite agregar productos, eliminar por clave, ordenar y calcular total
    /// </summary>
    public class EjercicioProductos
    {
        // Lista para almacenar los productos
        private List<Producto> lstProductos;

        /// <summary>
        /// Constructor de la clase
        /// </summary>
        public EjercicioProductos()
        {
            lstProductos = new List<Producto>();
        }

        /// <summary>
        /// Método principal que ejecuta el ejercicio
        /// </summary>
        public void Ejecutar()
        {
            int opcion;
            bool continuar = true;

            Console.WriteLine("=== EJERCICIO 4: ELIMINAR Y ORDENAR PRODUCTOS ===");
            Console.WriteLine();

            while (continuar)
            {
                MostrarMenuProductos();

                try
                {
                    Console.Write("Seleccione una opción: ");
                    opcion = int.Parse(Console.ReadLine());

                    switch (opcion)
                    {
                        case 1:
                            AgregarProducto();
                            break;
                        case 2:
                            EliminarProducto();
                            break;
                        case 3:
                            MostrarProductosOrdenados();
                            break;
                        case 4:
                            MostrarCostoTotal();
                            break;
                        case 5:
                            MostrarTodosLosProductos();
                            break;
                        case 6:
                            continuar = false;
                            break;
                        default:
                            Console.WriteLine("Opción no válida. Intente nuevamente.");
                            break;
                    }

                    if (continuar && opcion != 6)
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
        /// Muestra el menú de opciones para el ejercicio de productos
        /// </summary>
        private void MostrarMenuProductos()
        {
            Console.WriteLine("\n=== MENÚ DE PRODUCTOS ===");
            Console.WriteLine("1. Agregar producto");
            Console.WriteLine("2. Eliminar producto por clave");
            Console.WriteLine("3. Mostrar productos ordenados por nombre");
            Console.WriteLine("4. Mostrar costo total de compra");
            Console.WriteLine("5. Mostrar todos los productos");
            Console.WriteLine("6. Volver al menú principal");
            Console.WriteLine();
        }

        /// <summary>
        /// Método para agregar un nuevo producto a la lista
        /// </summary>
        private void AgregarProducto()
        {
            try
            {
                Console.WriteLine("\n--- AGREGAR PRODUCTO ---");
                
                Console.Write("Ingrese la clave del producto: ");
                int clave = int.Parse(Console.ReadLine());

                // Verificar si la clave ya existe
                if (lstProductos.Any(p => p.Clave == clave))
                {
                    Console.WriteLine("Error: Ya existe un producto con esa clave.");
                    return;
                }

                Console.Write("Ingrese el nombre del producto: ");
                string nombre = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(nombre))
                {
                    Console.WriteLine("Error: El nombre no puede estar vacío.");
                    return;
                }

                Console.Write("Ingrese el precio del producto: $");
                decimal precio = decimal.Parse(Console.ReadLine());

                if (precio < 0)
                {
                    Console.WriteLine("Error: El precio no puede ser negativo.");
                    return;
                }

                // Crear y agregar el producto
                Producto nuevoProducto = new Producto(clave, nombre, precio);
                lstProductos.Add(nuevoProducto);

                Console.WriteLine("¡Producto agregado exitosamente!");
                Console.WriteLine($"Producto: {nuevoProducto}");
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Formato de número incorrecto.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Método para eliminar un producto por su clave
        /// </summary>
        private void EliminarProducto()
        {
            if (lstProductos.Count == 0)
            {
                Console.WriteLine("\nNo hay productos en la lista.");
                return;
            }

            try
            {
                Console.WriteLine("\n--- ELIMINAR PRODUCTO ---");
                Console.Write("Ingrese la clave del producto a eliminar: ");
                int clave = int.Parse(Console.ReadLine());

                // Buscar el producto por clave
                Producto productoAEliminar = lstProductos.FirstOrDefault(p => p.Clave == clave);

                if (productoAEliminar != null)
                {
                    Console.WriteLine($"Producto encontrado: {productoAEliminar}");
                    Console.Write("¿Está seguro de eliminar este producto? (s/n): ");
                    string confirmacion = Console.ReadLine().ToLower();

                    if (confirmacion == "s" || confirmacion == "si")
                    {
                        lstProductos.Remove(productoAEliminar);
                        Console.WriteLine("¡Producto eliminado exitosamente!");
                    }
                    else
                    {
                        Console.WriteLine("Eliminación cancelada.");
                    }
                }
                else
                {
                    Console.WriteLine("No se encontró un producto con esa clave.");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Debe ingresar un número válido.");
            }
        }

        /// <summary>
        /// Método para mostrar los productos ordenados alfabéticamente por nombre
        /// </summary>
        private void MostrarProductosOrdenados()
        {
            if (lstProductos.Count == 0)
            {
                Console.WriteLine("\nNo hay productos en la lista.");
                return;
            }

            Console.WriteLine("\n--- PRODUCTOS ORDENADOS POR NOMBRE ---");
            Console.WriteLine("────────────────────────────────────────────────────");

            // Ordenar productos por nombre usando LINQ
            var productosOrdenados = lstProductos.OrderBy(p => p.Nombre).ToList();

            foreach (Producto producto in productosOrdenados)
            {
                producto.MostrarInformacion();
            }

            Console.WriteLine("────────────────────────────────────────────────────");
            Console.WriteLine($"Total de productos: {productosOrdenados.Count}");
        }

        /// <summary>
        /// Método para calcular y mostrar el costo total de todos los productos
        /// </summary>
        private void MostrarCostoTotal()
        {
            if (lstProductos.Count == 0)
            {
                Console.WriteLine("\nNo hay productos en la lista.");
                return;
            }

            Console.WriteLine("\n--- COSTO TOTAL DE COMPRA ---");
            
            // Calcular el total usando LINQ
            decimal costoTotal = lstProductos.Sum(p => p.Precio);

            Console.WriteLine($"Número de productos: {lstProductos.Count}");
            Console.WriteLine($"Costo total de compra: ${costoTotal:F2}");
            Console.WriteLine($"Precio promedio: ${costoTotal / lstProductos.Count:F2}");
        }

        /// <summary>
        /// Método para mostrar todos los productos sin ordenar
        /// </summary>
        private void MostrarTodosLosProductos()
        {
            if (lstProductos.Count == 0)
            {
                Console.WriteLine("\nNo hay productos en la lista.");
                return;
            }

            Console.WriteLine("\n--- TODOS LOS PRODUCTOS ---");
            Console.WriteLine("────────────────────────────────────────────────────");

            foreach (Producto producto in lstProductos)
            {
                producto.MostrarInformacion();
            }

            Console.WriteLine("────────────────────────────────────────────────────");
            Console.WriteLine($"Total de productos: {lstProductos.Count}");
        }
    }
}