using System;
using System.Linq;

namespace Calculadora_simple;

public static class Program
{
    public static void Main()

    {
        Console.WriteLine("elija la operacion que quieras realisar");
        Console.WriteLine("\nsuma");
        Console.WriteLine("resta");
        Console.WriteLine("multiplicacion");
        Console.WriteLine("Division\n");

        string ejecucucion = Console.ReadLine();

        int variable1 = 0;
        Console.WriteLine("ingrese el primer numero");
        variable1 = int.Parse(Console.ReadLine());

        int variable2 = 0;
        Console.WriteLine("\ningresa el segundo numero");
        variable2 = int.Parse(Console.ReadLine());


        switch (ejecucucion.ToLower())

        {
            case "multiplicacion":

                int multiplicacion = variable1 * variable2;
                Console.WriteLine("resultado=" + multiplicacion);
                break;

            case "suma":

                int suma = variable1 + variable2;
                Console.WriteLine("resultado=" + suma);
                break;


            case "resta":

                int resta = variable1 - variable2;
                Console.WriteLine("resultado=" + resta);
                break;


            case "division":

                int division = variable1 / variable2;
                Console.WriteLine("resultado=" + division);
                break;
