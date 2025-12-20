public static class Program
{
    public static void Main()

    {
        int cont1 = 0;
        int cont2 = 0;

        int num;

        Console.WriteLine("ingrese numeros");
        num = int.Parse(Console.ReadLine());

        while (num != 0)

        {
            if (num > 0)

            {
                cont1++;



            }
            else
            {
                cont2++;
            }

            Console.WriteLine("ingresa otro numero");
            num = int.Parse(Console.ReadLine());





        }

        Console.WriteLine("ingresaste" + cont1 + "numeros positivos");
        Console.WriteLine("ingresaste" + cont2 + "numeros Negativos");









    }
}
