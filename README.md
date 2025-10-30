# Proyecto de Listas - Ejercicios 4 y 5

Este proyecto implementa dos ejercicios de estructura de datos con listas en C#.

## Ejercicios Implementados

### Ejercicio 4: Eliminar y Ordenar Productos
- **Entrada**: Clave, nombre y precio de productos
- **Proceso**: Almacenar en lista, eliminar por clave, ordenar alfabéticamente
- **Salida**: Lista ordenada de productos y costo total

**Funcionalidades:**
- Agregar productos con validación de clave única
- Eliminar productos por clave
- Mostrar productos ordenados alfabéticamente
- Calcular costo total de compra
- Validación de datos de entrada

### Ejercicio 5: Listar Palabras por Letra
- **Entrada**: Palabras individuales o múltiples
- **Proceso**: Clasificar palabras por primera letra en listas separadas
- **Salida**: Listas organizadas por letra inicial

**Funcionalidades:**
- Agregar palabras individuales o múltiples
- Clasificar automáticamente por primera letra
- Mostrar palabras organizadas por letra
- Estadísticas de clasificación
- Validación de entrada (solo letras)

## Estructura del Proyecto

```
Listas_Proyecto_Equipo/
├── Program.cs              # Programa principal con menú
├── Producto.cs             # Clase Producto para ejercicio 4
├── EjercicioProductos.cs   # Implementación del ejercicio 4
├── EjercicioPalabras.cs    # Implementación del ejercicio 5
├── ListasProyecto.csproj   # Archivo de proyecto
└── README.md              # Este archivo
```

## Cómo Ejecutar

1. Abrir terminal en la carpeta del proyecto
2. Ejecutar: `dotnet run`
3. Seguir las opciones del menú

## Características Técnicas

- **Lenguaje**: C# .NET 6.0
- **Tipo**: Aplicación de consola
- **Paradigma**: Programación orientada a objetos
- **Estructuras**: List<T>, Dictionary<TKey, TValue>
- **Validaciones**: Manejo de excepciones y validación de entrada
- **LINQ**: Para ordenamiento y búsquedas eficientes

## Conceptos Aplicados

1. **Listas**: Uso de List<T> para almacenamiento dinámico
2. **Encapsulamiento**: Propiedades y métodos privados/públicos
3. **Validación**: Control de errores y entrada de datos
4. **LINQ**: Consultas y ordenamiento de datos
5. **Diccionarios**: Para clasificación eficiente por clave
6. **Manejo de excepciones**: Try-catch para robustez

## Ejemplos de Uso

### Ejercicio 4 - Productos:
```
Clave: 1001, Nombre: "Laptop", Precio: $15000.00
Clave: 1002, Nombre: "Mouse", Precio: $250.50
```

### Ejercicio 5 - Palabras:
```
Entrada: "Fresa, Fresca, Orilla, Oso, Peso, Pez"
Resultado:
Lista 1 - Letra 'F': Fresa, Fresca
Lista 2 - Letra 'O': Orilla, Oso  
Lista 3 - Letra 'P': Peso, Pez
```