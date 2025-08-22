// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
// int edad = 5;
Console.WriteLine("Ingresa edad");
int edad = int.Parse(Console.ReadLine());
// Condicionar edad 
if (edad >= 18 && edad <= 120)
{
    Console.WriteLine("Eres mayor de edad");
}
else if (edad < 18 && edad >= 13)
{
    Console.WriteLine("Eres adolecente");
}
else if (edad < 13 && edad >= 5)
{
    Console.WriteLine("Eres un niño");
}
else if (edad < 5 && edad >= 0)
{
    Console.WriteLine("eres una wawa");
}
else
{
    Console.WriteLine("Estas muerto wn");
}

//aprendiendo ciclos 
for (int inicio = 0; inicio < 5; inicio++)
{
    Console.WriteLine($"Datoo {inicio} ");
}

// Crear tabla de multiplicar
Console.WriteLine("Ingrese numero de la tabla");
int dato1 = int.Parse(Console.ReadLine());
for (int x = 0; x <= 12; x++)
{
    Console.WriteLine($"{dato1} X {x} = {dato1 * x} ");
}

// ciclo while 
Console.WriteLine("aqui inicia el while");
int partida = 1;
while (partida <= 12)
{
    Console.WriteLine($"{partida} x {dato1} = {partida * dato1}");
    partida += partida + 1;
}

// Crea un menu de opciones 
bool pasa = true;
while (true)
{
    Console.WriteLine("elije una opcion: ");
    Console.WriteLine("1. multiplicar");
    Console.WriteLine("2. dividir ");
    Console.WriteLine("3. sumar");
    Console.WriteLine("4. restar");
    Console.WriteLine("5. salir");
    int opcion = int.Parse(Console.ReadLine());
    if (opcion == 1)
    {
        Console.WriteLine("Bienvenido a multiplicar");
        Console.WriteLine("ingrese un numero:");
        int number1 = int.Parse(Console.ReadLine());
        Console.WriteLine("ingrese segundo numero:");
        int number2 = int.Parse(Console.ReadLine());
        int resultado = number1 * number2;
        Console.WriteLine($"El reultado es: {resultado}  ");
    }
    else if (opcion == 2)
    {
        Console.WriteLine("Bienvenido a dividir");
        Console.WriteLine("ingrese un numero:");
        int number3 = int.Parse(Console.ReadLine());
        Console.WriteLine("ingrese segundo numero:");
        int number4 = int.Parse(Console.ReadLine());
        double resultado = (double)number3 / number4;
        Console.WriteLine($"El reultado es: {resultado}  ");
    }
    else if (opcion == 3)
    {
        Console.WriteLine("Bienvenido a sumar");
        Console.WriteLine("ingrese un numero:");
        int number5 = int.Parse(Console.ReadLine());
        Console.WriteLine("ingrese segundo numero:");
        int number6 = int.Parse(Console.ReadLine());
        int resultado = number5 + number6;
        Console.WriteLine($"El reultado es: {resultado}  ");
    }
    else if (opcion == 4)
    {
        Console.WriteLine("Bienvenido a restar");
        Console.WriteLine("ingrese un numero:");
        int number7 = int.Parse(Console.ReadLine());
        Console.WriteLine("ingrese segundo numero:");
        int number8 = int.Parse(Console.ReadLine());
        int resultado = number7 - number8;
        Console.WriteLine($"El reultado es: {resultado}  ");
    }
    else if (opcion == 5)
    {
        Console.WriteLine("saliste del menu");
        break;
    }
    else
    {
            Console.WriteLine("vuelve a ingresar un dato ");
    }


}