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

    public static void MostrarMenuOpciones()
    {
    Console.WriteLine("---------- Calculadora -----------\n");
    Console.WriteLine("Operaciones Disponibles:");
    Console.WriteLine("1. Suma (+)");
    Console.WriteLine("2. Resta (-)");
    Console.WriteLine("3. Multiplicación (x)");
    Console.WriteLine("4. División (/)");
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