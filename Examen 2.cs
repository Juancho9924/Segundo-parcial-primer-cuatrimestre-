public static class Program
{
    public static void Main()

    {
        int opcion;
        int numero;




        do

        {

            Console.WriteLine("MENÚ DE OPERACIONES");

            Console.WriteLine("1) Calcular el doble de un número");

            Console.WriteLine("2) Calcular el  triple de un número");

            Console.WriteLine("3) Calcular el cuadrado de un número");

            Console.WriteLine("4) Salir");

            Console.Write("Elige una opción: ");

            opcion = int.Parse(Console.ReadLine());

            switch (opcion)

            {
                case 1:
                    Console.Write("ingresa un numero");
                    numero = int.Parse(Console.ReadLine());
                    Console.WriteLine("el soble es" + numero * 2);
                    break;

                case 2:
                    Console.Write("ingresa un numero");
                    numero = int.Parse(Console.ReadLine());
                    Console.WriteLine("el triple es" + numero * 3);
                    break;

                case 3:
                    Console.Write("ingresa un numero");
                    numero = int.Parse(Console.ReadLine());
                    Console.WriteLine("el cuadrado es" + numero * numero);
                    break;

                case 4:
                    Console.WriteLine("Gracias chavo");
                    break;

                default:
                    Console.WriteLine("opcion no valida");

                    break;
            }

            Console.WriteLine();
        } while (opcion != 4);
    }

  
