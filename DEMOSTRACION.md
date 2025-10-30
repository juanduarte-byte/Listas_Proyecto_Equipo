# 🎮 DEMOSTRACIÓN DEL PROYECTO DE LISTAS

## ✅ El programa está funcionando correctamente!

### 📺 Vista del Menú Principal:
```
=== PROYECTO DE LISTAS ===
Ejercicios 4 y 5

=== MENÚ PRINCIPAL ===
1. Ejercicio 4 - Eliminar y ordenar productos
2. Ejercicio 5 - Listar palabras por letra
3. Salir

Seleccione una opción: 
```

## 🛒 EJERCICIO 4 - PRODUCTOS (Opción 1)

### Menú de Productos:
```
=== EJERCICIO 4: ELIMINAR Y ORDENAR PRODUCTOS ===

=== MENÚ DE PRODUCTOS ===
1. Agregar producto
2. Eliminar producto por clave
3. Mostrar productos ordenados por nombre
4. Mostrar costo total de compra
5. Mostrar todos los productos
6. Volver al menú principal
```

### Ejemplo de uso paso a paso:

#### 1️⃣ Agregar productos:
```
--- AGREGAR PRODUCTO ---
Ingrese la clave del producto: 101
Ingrese el nombre del producto: Laptop
Ingrese el precio del producto: $15000
¡Producto agregado exitosamente!
```

#### 2️⃣ Ver productos ordenados:
```
--- PRODUCTOS ORDENADOS POR NOMBRE ---
────────────────────────────────────────────────────
Clave: 101   | Nombre: Laptop             | Precio: $15000.00
Clave: 102   | Nombre: Mouse              | Precio:   $350.00
Clave: 103   | Nombre: Teclado            | Precio:   $750.00
────────────────────────────────────────────────────
Total de productos: 3
```

#### 3️⃣ Ver costo total:
```
--- COSTO TOTAL DE COMPRA ---
Número de productos: 3
Costo total de compra: $16100.00
Precio promedio: $5366.67
```

## 📝 EJERCICIO 5 - PALABRAS (Opción 2)

### Menú de Palabras:
```
=== EJERCICIO 5: LISTAR PALABRAS POR LETRA ===

=== MENÚ DE PALABRAS ===
1. Agregar una palabra
2. Agregar varias palabras
3. Mostrar palabras clasificadas por letra
4. Mostrar todas las palabras
5. Mostrar estadísticas
6. Limpiar todas las palabras
7. Volver al menú principal
```

### Ejemplo de uso paso a paso:

#### 1️⃣ Agregar varias palabras:
```
--- AGREGAR VARIAS PALABRAS ---
Ingrese las palabras separadas por espacios o comas:
Palabras: Fresa, Fresca, Orilla, Oso, Peso, Pez
¡Se agregaron 6 palabras exitosamente!
```

#### 2️⃣ Ver palabras clasificadas:
```
--- PALABRAS CLASIFICADAS POR LETRA ---
═══════════════════════════════════════════════════

Lista 1 - Letra 'F':
─────────────────────────────────
Fresa, Fresca
Total de palabras: 2

Lista 2 - Letra 'O':
─────────────────────────────────
Orilla, Oso
Total de palabras: 2

Lista 3 - Letra 'P':
─────────────────────────────────
Peso, Pez
Total de palabras: 2

═══════════════════════════════════════════════════
```

#### 3️⃣ Ver estadísticas:
```
--- ESTADÍSTICAS ---
═══════════════════════
Total de palabras almacenadas: 6
Total de letras diferentes: 3
Promedio de palabras por letra: 2.00
Letra con más palabras: 'F' (2 palabras)
Letra con menos palabras: 'F' (2 palabras)

Detalle por letra:
──────────────────
Letra 'F': 2 palabras
Letra 'O': 2 palabras
Letra 'P': 2 palabras
```

## 🎯 Para probar tú mismo:

1. **Abre una terminal** en la carpeta del proyecto
2. **Ejecuta**: `dotnet run`
3. **Selecciona** una opción del menú (1, 2, o 3)
4. **Sigue** las instrucciones en pantalla
5. **Experimenta** con diferentes datos

## 💡 Características que funcionen correctamente:
- ✅ Validación de datos de entrada
- ✅ Manejo de errores (try-catch)
- ✅ Menús interactivos
- ✅ Operaciones con listas
- ✅ Ordenamiento y clasificación
- ✅ Cálculos automáticos
- ✅ Programación orientada a objetos