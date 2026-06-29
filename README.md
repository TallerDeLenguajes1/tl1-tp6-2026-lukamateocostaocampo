# Ejercicio 4

### ¿String es una tipo por valor o un tipo por referencia?

es un tipo por referencia, ya que la memoria se reserva en el Heap; sin embargo, para las funciones y los usos que se le da en la práctica, se maneja como si fuese un tipo por valor. Por ejemplo, buscando en internet, encontré esto: "Una vez que creas un objeto string, no puedes cambiar su contenido en la memoria. Cualquier operación que parezca modificar la cadena (como .Replace(), .ToUpper(), o simplemente concatenar texto) en realidad crea un objeto string completamente nuevo y reasigna la referencia".  

### ¿Qué secuencias de escape tiene el tipo string?
Buscando en internet, encontré que:
Secuencia --- Representación
\' --- Comilla simple
\" --- Comilla doble (necesario para no cerrar el string accidentalmente)
\\ --- Barra invertida
\n --- Nueva línea (Line feed)
\r --- Retorno de carro (Carriage return)
\t --- Tabulación horizontal
\b --- Retroceso (Backspace)
\0 --- Carácter nulo
\a --- Alerta (emite un sonido en aplicaciones de consola)
\uXXXX --- Carácter Unicode (donde X son 4 dígitos hexadecimales)

### ¿Qué sucede cuando utiliza el carácter @ y $ antes de una cadena de texto? 

El caracter @ le indica al compilador que debe interpretar toda la cadena de forma literal: por ejemplo, que considere simbolos como \b o \0 como si se tratase de caracteres comunes y no de secuencias de escape.
    Por otro lado, el simbolo $ permite la interpolación de cadenas: esto queire decir que a una cadena se le pueden "incrustar" valores de variables o fragmentos de código mediante el uso de llaves {}.  