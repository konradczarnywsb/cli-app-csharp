using System;

class Program
{
    static void Calculator()
    {
        Console.WriteLine("KALKULATOR");

        Console.Write("PODAJ 1 LICZBE: ");
        double num1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("PODAJ 2 LICZBE: ");
        double num2 = Convert.ToDouble(Console.ReadLine());

        Console.Write("PODAJ OPERACJE +, -, *, /: ");
        string operation = Console.ReadLine()!;

        if (operation == "+")
        {
            Console.WriteLine($"{num1} + {num2} = {num1 + num2}");
        }
        else if (operation == "-")
        {
            Console.WriteLine($"{num1} - {num2} = {num1 - num2}");
        }
        else if (operation == "*")
        {
            Console.WriteLine($"{num1} * {num2} = {num1 * num2}");
        }
        else if (operation == "/")
        {
            Console.WriteLine($"{num1} / {num2} = {num1 / num2}");
        }
        else
        {
            Console.WriteLine("NIEPOPRAWNA OPERACJA");
        }
    }

    static void TempConverter()
    {
        Console.WriteLine("KONWERTER TEMPERATUR");

        Console.Write("WYBIERZ KIERUNEK KONWERSJI C/F: ");
        string conversion = Console.ReadLine()!;

        if (conversion.ToUpper() == "C")
        {
            Console.Write("PODAJ TEMPERATURE W °C: ");
            double c = Convert.ToDouble(Console.ReadLine());

            double f = c * 1.8 + 32;

            Console.WriteLine($"{c} °C = {f} °F");
        }
        else if (conversion.ToUpper() == "F")
        {
            Console.Write("PODAJ TEMPERATURE W °F: ");
            double f = Convert.ToDouble(Console.ReadLine());

            double c = (f - 32) / 1.8;

            Console.WriteLine($"{f} °F = {c} °C");
        }
        else
        {
            Console.WriteLine("NIEPOPRAWNY WYBÓR!");
        }
    }

    static void Main()
    {
        Console.WriteLine("WYBIERZ PROGRAM");
        Console.WriteLine("1. KALKULATOR");
        Console.WriteLine("2. KONWERTER TEMPERATURY");
        Console.WriteLine("3. SREDNIA OCEN");

        Console.Write("WYBIERZ PROGRAM 1/2/3: ");
        string choice = Console.ReadLine()!;

        if (choice == "1")
        {
            Calculator();
        }
        else if (choice == "2")
        {
            TempConverter();
        }
        else
        {
            Console.WriteLine("NIEPOPRAWNY WYBÓR");
        }
    }
}