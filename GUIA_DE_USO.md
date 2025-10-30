# Guía de Uso - Proyecto de Listas

## Cómo ejecutar el proyecto

1. **Abrir terminal** en la carpeta del proyecto
2. **Ejecutar**: `dotnet run`
3. **Seguir el menú** que aparece en pantalla

## Ejercicio 4: Productos

### ¿Qué hace?
Maneja una lista de productos donde puedes agregar, eliminar, ordenar y calcular totales.

### Cómo usarlo:
1. **Agregar productos**: Ingresa clave (número único), nombre y precio
2. **Eliminar**: Usa la clave del producto para eliminarlo
3. **Ver ordenado**: Los productos se muestran ordenados alfabéticamente
4. **Ver total**: Calcula la suma de todos los precios

### Ejemplo paso a paso:
```
1. Agregar producto:
   - Clave: 101
   - Nombre: Laptop
   - Precio: 15000

2. Agregar producto:
   - Clave: 102  
   - Nombre: Mouse
   - Precio: 350

3. Ver productos ordenados:
   - Laptop - $15,000.00
   - Mouse - $350.00

4. Ver total: $15,350.00
```

## Ejercicio 5: Palabras por Letra

### ¿Qué hace?
Organiza palabras en listas separadas según su primera letra.

### Cómo usarlo:
1. **Agregar palabras**: Una por una o varias separadas por espacios/comas
2. **Ver clasificadas**: Muestra las listas organizadas por letra
3. **Ver estadísticas**: Cuenta palabras por letra

### Ejemplo paso a paso:
```
1. Agregar palabras: "Fresa, Fresca, Orilla, Oso, Peso, Pez"

2. Ver clasificadas:
   Lista 1 - Letra 'F': Fresa, Fresca
   Lista 2 - Letra 'O': Orilla, Oso
   Lista 3 - Letra 'P': Peso, Pez

3. Estadísticas:
   - Total palabras: 6
   - Total letras: 3 (F, O, P)
   - Promedio: 2 palabras por letra
```

## Conceptos que puedes explicar:

### Estructuras de datos:
- **List<T>**: Lista dinámica que crece según necesites
- **Dictionary**: Para organizar datos por clave (letra)

### Programación orientada a objetos:
- **Clase Producto**: Encapsula datos (clave, nombre, precio)
- **Métodos**: Funciones que hacen tareas específicas
- **Encapsulamiento**: Datos privados, métodos públicos

### Algoritmos:
- **Búsqueda**: Encontrar producto por clave
- **Ordenamiento**: OrderBy para ordenar alfabéticamente
- **Clasificación**: Agrupar palabras por primera letra

### Validaciones:
- **Try-catch**: Manejo de errores cuando usuario ingresa mal los datos
- **Validación de entrada**: Verificar que los datos sean correctos

## Comandos útiles:
- `dotnet run` - Ejecutar el programa
- `dotnet build` - Compilar y verificar errores
- `dotnet clean` - Limpiar archivos compilados