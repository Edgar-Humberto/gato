using System;

class Animal
{
    public virtual string HacerSonido()
    {
        return "Sonido desconocido";
    }
}

class Perro : Animal
{
    public override string HacerSonido()
    {
        return "Guau";
    }
}

class Gato : Animal
{
    public override string HacerSonido()
    {
        return "Miau";
    }
}

class Vaca : Animal
{
    public override string HacerSonido()
    {
        return "Muuu";
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("¿Qué animal quieres escuchar?");
        Console.WriteLine("1. Perro");
        Console.WriteLine("2. Gato");
        Console.WriteLine("3. Vaca");

        Console.Write("Elige una opción (1-3): ");
        string opcion = Console.ReadLine()!;


        Animal animal;

        if (opcion == "1")
        {
            animal = new Perro();
        }
        else if (opcion == "2")
        {
            animal = new Gato();
        }
        else if (opcion == "3")
        {
            animal = new Vaca();
        }
        else
        {
            animal = new Animal();
        }

        Console.WriteLine("El animal hace: " + animal.HacerSonido());
    }
}

