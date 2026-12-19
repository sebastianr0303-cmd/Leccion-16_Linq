using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        // Lista de productos de ejemplo para hacer la tarea.
        List<Producto> productos = new List<Producto>();
        productos.Add(new Producto("Laptop", "Electronica", 35000, 2));
        productos.Add(new Producto("Monitor", "Electronica", 8500, 3));
        productos.Add(new Producto("Teclado", "Electronica", 950, 5));
        productos.Add(new Producto("Mouse", "Electronica", 600, 10));
        productos.Add(new Producto("Mochila", "Accesorios", 1500, 4));
        productos.Add(new Producto("Audifonos", "Accesorios", 2200, 6));
        productos.Add(new Producto("Cuaderno", "Papeleria", 120, 20));
        productos.Add(new Producto("Resma de papel", "Papeleria", 450, 8));

        // Ejercicio 1: productos que cuestan mas de RD$1000.
        Console.WriteLine("1. PRODUCTOS CON PRECIO MAYOR DE RD$1000");
        List<string> nombres = productos.Where(p => p.Precio > 1000)
                                         .Select(p => p.Nombre).ToList();
        foreach (string nombre in nombres)
        {
            Console.WriteLine(nombre);
        }

        // Ejercicio 2: ordenar de mayor a menor y buscar el mas caro.
        Console.WriteLine("\n2. PRODUCTOS ORDENADOS POR PRECIO");
        List<Producto> ordenados = productos.OrderByDescending(p => p.Precio).ToList();
        foreach (Producto p in ordenados)
        {
            Console.WriteLine(p);
        }
        Producto? masCaro = productos.OrderByDescending(p => p.Precio).FirstOrDefault();
        if (masCaro != null)
        {
            Console.WriteLine($"Producto mas caro: {masCaro.Nombre} - RD${masCaro.Precio:F2}");
        }

        // Ejercicio 3: total de productos, valor y promedio.
        Console.WriteLine("\n3. DATOS DEL INVENTARIO");
        Console.WriteLine($"Productos diferentes: {productos.Count()}");
        Console.WriteLine($"Unidades en existencia: {productos.Sum(p => p.Cantidad)}");
        Console.WriteLine($"Valor total: RD${productos.Sum(p => p.Precio * p.Cantidad):F2}");
        Console.WriteLine($"Precio promedio: RD${productos.Average(p => p.Precio):F2}");

        // Ejercicio 4: ejemplos sencillos de lambda, Where, Select y Any.
        Console.WriteLine("\n4. EJEMPLOS DE LINQ");
        Console.WriteLine("Lambda: p => p.Precio > 1000 es una condicion corta.");
        List<Producto> baratos = productos.Where(p => p.Precio < 1000).ToList();
        Console.WriteLine($"Where: hay {baratos.Count} productos de menos de RD$1000.");
        List<string> mayusculas = productos.Select(p => p.Nombre.ToUpper()).ToList();
        Console.WriteLine("Select: " + string.Join(", ", mayusculas));
        Console.WriteLine("Any: hay algun producto sin unidades? " + productos.Any(p => p.Cantidad == 0));

        // Ejercicio 5: agrupar por categoria.
        Console.WriteLine("\n5. PRODUCTOS POR CATEGORIA");
        var grupos = productos.GroupBy(p => p.Categoria);
        foreach (var g in grupos)
        {
            Console.WriteLine($"{g.Key}: {g.Count()} productos - RD${g.Sum(p => p.Precio * p.Cantidad):F2}");
        }

        // La misma agrupacion usando sintaxis de consulta.
        Console.WriteLine("\nAGRUPACION CON SINTAXIS DE CONSULTA");
        var consulta = from p in productos
                       group p by p.Categoria into g
                       select g;
        foreach (var g in consulta)
        {
            Console.WriteLine($"{g.Key}: {g.Count()} productos - RD${g.Sum(p => p.Precio * p.Cantidad):F2}");
        }
    }
}
