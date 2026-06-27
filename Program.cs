using Tp6;

Console.WriteLine("Hello, World!");

int a;
int b;

a = 10;
b=a;

Console.WriteLine("valor de a:"+a);
Console.WriteLine("valor de b:"+b);

// Ejercicio 1

a = 0;
string? lectura;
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

// Ejercicios 2 y 3

Calculadora.MostrarMenuOpciones();

resultado = int.TryParse(Console.ReadLine(), out int opcion);
while (resultado && opcion != 0)
{
    if (opcion >= 1 && opcion <= 6)
    {
        switch(opcion)
        {
            case 1:
                Console.WriteLine("Seleccione el numero: ");
                a = Calculadora.Controlar(Console.ReadLine());
                Console.WriteLine($"Valor absoluto de {a}: {Calculadora.Absoluto(a)}");
                break;
            case 2:
                Console.WriteLine("Seleccione el numero: ");
                a = Calculadora.Controlar(Console.ReadLine());
                Console.WriteLine($"Resultado de elevar {a} al cuadrado: {Calculadora.Cuadrado(a)}");
                break;
            case 3:
                Console.WriteLine("Seleccione el numero: ");
                a = Calculadora.Controlar(Console.ReadLine());
                Console.WriteLine($"Resultado de la raiz cuadrada de {a}: {Calculadora.Raiz(a)}");
                break;
            case 4:
                Console.WriteLine("Seleccione el numero: ");
                a = Calculadora.Controlar(Console.ReadLine());
                Console.WriteLine($"Resultado del seno de {a}: {Calculadora.Seno(a)}");
                break;
            case 5:
                Console.WriteLine("Seleccione el numero: ");
                a = Calculadora.Controlar(Console.ReadLine());
                Console.WriteLine($"Resultado del coseno de {a}: {Calculadora.Coseno(a)}");
                break;
            case 6:
                Console.WriteLine("Seleccione el numero: ");
                a = Calculadora.Controlar(Console.ReadLine());
                Console.WriteLine($"Parte entera de {a}: {Calculadora.ParteEntera(a)}");
                break;
        }
        Calculadora.MostrarMenuOpciones();
        resultado = int.TryParse(Console.ReadLine(), out opcion);
    }
}

