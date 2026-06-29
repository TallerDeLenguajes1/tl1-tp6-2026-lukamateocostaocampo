namespace CalculadoraTp6;
public static class Calculadora
{
    public static int Sumar(int a, int b)
    {
        return a + b;
    }

    public static int Restar(int a, int b)
    {
        return a - b;
    }

    public static int Multiplicar(int a, int b)
    {
        return a * b;
    }

    public static int Dividir(int a, int b)
    {
        return a / b;
    }
    public static int Absoluto(int x) { return Math.Abs(x); }
    public static int Cuadrado(int x) { return x*x; }
    public static int Raiz(int x) { return (int)Math.Sqrt(x); }
    public static int Seno(int x) { return (int)Math.Sin(x); }
    public static int Coseno(int x) { return (int)Math.Cos(x); }
    public static int ParteEntera(double x) {return (int)x; }

    public static int Max(int x, int y)
    {
        return (x >= y) ? x : y;
    }
    public static int Min(int x, int y)
    {
        return (x <= y) ? x : y;
    }

    public static void MostrarMenuOpciones()
    {
    Console.WriteLine("\n---------- Calculadora -----------\n");
    Console.WriteLine("Operaciones Disponibles:");
    Console.WriteLine("1. Suma (+)");
    Console.WriteLine("2. Resta (-)");
    Console.WriteLine("3. Multiplicación (x)");
    Console.WriteLine("4. División (/)");

    Console.WriteLine("5. Valor Absoluto de un Numero");
    Console.WriteLine("6. Cuadrado de un Numero");
    Console.WriteLine("7. Raiz cuadrada de un Numero");
    Console.WriteLine("8. Seno de un Numero");
    Console.WriteLine("9. Coseno de un Numero");
    Console.WriteLine("10. Parte Entera de un Numero");
    Console.WriteLine("11. Minimo entre dos Numeros");
    Console.WriteLine("12. Maximo entre dos Numeros");
    Console.WriteLine("0. Salir de la Calculadora\n");
    Console.WriteLine("Seleccione la opción que desea realizar: ");
    }
    public static int Controlar(string? num)
    {
        int a;
        bool resultado = int.TryParse(num, out a);
                    while (!resultado) {
                        Console.WriteLine("Numero invalido. Ingrese nuevamente: ");
                        resultado = int.TryParse(Console.ReadLine(), out a);
                    }
                return a;
    }

}