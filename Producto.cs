using System;

namespace ListasProyecto
{
    /// <summary>
    /// Clase que representa un producto con clave, nombre y precio
    /// Utilizada en el ejercicio 4
    /// </summary>
    public class Producto
    {
        // Propiedades del producto
        public int Clave { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }

        /// <summary>
        /// Constructor de la clase Producto
        /// </summary>
        /// <param name="clave">Clave única del producto</param>
        /// <param name="nombre">Nombre del producto</param>
        /// <param name="precio">Precio del producto</param>
        public Producto(int clave, string nombre, decimal precio)
        {
            Clave = clave;
            Nombre = nombre;
            Precio = precio;
        }

        /// <summary>
        /// Constructor sin parámetros
        /// </summary>
        public Producto()
        {
            Clave = 0;
            Nombre = "";
            Precio = 0;
        }

        /// <summary>
        /// Método que devuelve una representación en texto del producto
        /// </summary>
        /// <returns>String con la información del producto</returns>
        public override string ToString()
        {
            return $"Clave: {Clave} | Nombre: {Nombre} | Precio: ${Precio:F2}";
        }

        /// <summary>
        /// Método para mostrar la información del producto de forma ordenada
        /// </summary>
        public void MostrarInformacion()
        {
            Console.WriteLine($"Clave: {Clave,-5} | Nombre: {Nombre,-20} | Precio: ${Precio,8:F2}");
        }
    }
}