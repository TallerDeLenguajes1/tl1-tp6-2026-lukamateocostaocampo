using Calculadora;

Console.WriteLine("Hello, World!");

int a;
int b;

a = 10;
b=a;

Console.WriteLine("valor de a:"+a);
Console.WriteLine("valor de b:"+b);

// ------------- Ejercicio 1 -------------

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

// ------------- Ejercicio 2 y 3 -------------


Calculadora.Calculadora.MostrarMenuOpciones();

lectura = Console.ReadLine();
resultado = int.TryParse(lectura, out int opcion);
while ( resultado && opcion != 0) {

    if (opcion >= 0 && opcion <=4)
    {
        switch(opcion)
        {
            case 1:
                Console.WriteLine("Seleccione el primer numero: ");
                a = Calculadora.Calculadora.Controlar(Console.ReadLine());

                Console.WriteLine("Seleccione el segundo numero: ");
                b = Calculadora.Calculadora.Controlar(Console.ReadLine());

                Console.WriteLine($"Resultado de la suma entre {a} y {b}: {Calculadora.Calculadora.Sumar(a, b)}");
                break;

            case 2:
                Console.WriteLine("Seleccione el primer numero: ");
                a = Calculadora.Calculadora.Controlar(Console.ReadLine());

                Console.WriteLine("Seleccione el segundo numero: ");
                b = Calculadora.Calculadora.Controlar(Console.ReadLine());

                Console.WriteLine($"Resultado de la resta entre {a} y {b}: {Calculadora.Calculadora.Restar(a, b)}");
                break;

            case 3:
                Console.WriteLine("Seleccione el primer numero: ");
                a = Calculadora.Calculadora.Controlar(Console.ReadLine());

                Console.WriteLine("Seleccione el segundo numero: ");
                b = Calculadora.Calculadora.Controlar(Console.ReadLine());

                Console.WriteLine($"Resultado de la multiplicacion entre {a} y {b}: {Calculadora.Calculadora.Multiplicar(a, b)}");
                break;

            case 4:
                Console.WriteLine("Seleccione el primer numero: ");
                a = Calculadora.Calculadora.Controlar(Console.ReadLine());

                Console.WriteLine("Seleccione el segundo numero: ");
                b = Calculadora.Calculadora.Controlar(Console.ReadLine());

                Console.WriteLine($"Resultado de la division entre {a} y {b}: {Calculadora.Calculadora.Dividir(a, b)}");
                break;
                
        }
        Calculadora.Calculadora.MostrarMenuOpciones();
        lectura = Console.ReadLine();
        resultado = int.TryParse(lectura, out opcion);

    }
}


