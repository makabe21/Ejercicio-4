/*
using System;

class Programa
{
    // Método que devuelve el producto de dos números
    static int Producto(int a, int b)
    {
        return a * b;
    }

    static void Main()
    {
        Console.Write("Ingrese el primer número: ");
        int num1 = int.Parse(Console.ReadLine());

        Console.Write("Ingrese el segundo número: ");
        int num2 = int.Parse(Console.ReadLine());

        int resultado = Producto(num1, num2);
        Console.WriteLine("El producto es: " + resultado);
    }
}
*/
/*
using System;

class Programa
{
    // Método para calcular área
    static int CalcularArea(int ancho, int alto)
    {
        return ancho * alto;
    }

    static void Main()
    {
        Console.Write("Ingrese el ancho del rectángulo: ");
        int ancho = int.Parse(Console.ReadLine());

        Console.Write("Ingrese el alto del rectángulo: ");
        int alto = int.Parse(Console.ReadLine());

        int area = CalcularArea(ancho, alto);
        Console.WriteLine("El área del rectángulo es: " + area);
    }
}
*/

/*

using System;

class Programa
{
    // Método que determina si es par o impar
    static string ParImpar(int numero)
    {
        if (numero % 2 == 0)
            return "El número es PAR";
        else
            return "El número es IMPAR";
    }

    static void Main()
    {
        Console.Write("Ingrese un número: ");
        int num = int.Parse(Console.ReadLine());

        string resultado = ParImpar(num);
        Console.WriteLine(resultado);
    }
}

*/

using System;

class Programa
{
    // Método que calcula el total de un producto
    static double CalcularTotal(double precio, int cantidad)
    {
        return precio * cantidad;
    }

    static void Main()
    {
        Console.WriteLine("=== Registro de Producto ===");

        Console.Write("Ingrese la descripción del producto: ");
        string descripcion = Console.ReadLine();

        Console.Write("Ingrese el precio unitario: ");
        double precio = double.Parse(Console.ReadLine());

        Console.Write("Ingrese la cantidad: ");
        int cantidad = int.Parse(Console.ReadLine());

        double total = CalcularTotal(precio, cantidad);

        Console.WriteLine("\n=== Resumen del Producto ===");
        Console.WriteLine("Descripción: " + descripcion);
        Console.WriteLine("Precio Unitario: Q" + precio);
        Console.WriteLine("Cantidad: " + cantidad);
        Console.WriteLine("Valor Total: Q" + total);
    }
}
