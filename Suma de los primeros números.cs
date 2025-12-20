class Program
{
    static void Main()
    {
        int N = 0;
        int i = 1;
        int suma = 0;

        Console.Write("Ingrese un número entero N: ");
        N = int.Parse(Console.ReadLine());

        do
        {
            suma += i;
            i++;
        } while (i <= N);

        Console.WriteLine("La suma de 1 a " + N + " es: " + suma);
    }
}
