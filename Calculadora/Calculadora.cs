namespace Tp6;
public static class Calculadora
{
    public static int Absoluto(int x) { return Math.Abs(x); }
    public static int Cuadrado(int x) { return x*x; }
    public static int Raiz(int x) { return (int)Math.Sqrt(x); }
    public static int Seno(int x) { return (int)Math.Sin(x); }
    public static int Coseno(int x) { return (int)Math.Cos(x); }
    public static int ParteEntera(double x) {return (int)x; }

    public static int max(int x, int y)
    {
        return (x >= y) ? x : y;
    }
    public static int min(int x, int y)
    {
        return (x <= y) ? x : y;
    }

    public static void MostrarMenuOpciones()
    {
    Console.WriteLine("---------- Calculadora -----------\n");
    Console.WriteLine("Operaciones Disponibles:");
    Console.WriteLine("1. Valor Absoluto");
    Console.WriteLine("2. Elevar al Cuadrado");
    Console.WriteLine("3. Raiz Cuadrada");
    Console.WriteLine("4. Seno del Numero");
    Console.WriteLine("5. Coseno del Numero");
    Console.WriteLine("6. Parte Entera del Numero");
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