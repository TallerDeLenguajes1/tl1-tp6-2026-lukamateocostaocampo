Console.WriteLine("Hello, World!");

int a;
int b;

a = 10;
b=a;

Console.WriteLine("valor de a:"+a);
Console.WriteLine("valor de b:"+b);

// Ejercicio 1

a = 0;
string lectura;
Console.WriteLine("Ingrese un número a invertir (positivo):");
lectura = Console.ReadLine();
bool resultado = int.TryParse(lectura, out a);

if (resultado && a > 0) {
    int aux = 0;
    int i = 0;
    while (a  > 0)
    {
        aux = aux * 10 + a % 10;
        a /= 10;
        i++;
    }
    Console.WriteLine($"El numero invertido resultante es {aux}");
} else
{
    Console.WriteLine("El valor ingresado no es un número, o bien no es positivo.");
}
