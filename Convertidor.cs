class Program
{
    static void Main()
    {
        int opcion;
        double valor;
        double resultado;
        double DOLAR = 18.22;

        Console.WriteLine("MENU DE CONVERSIONES");
        Console.WriteLine("1. Convertir Celsius a Fahrenheit");
        Console.WriteLine("2. Convertir km/h a m/s");
        Console.WriteLine("3. Convertir pesos a dolares");
        Console.Write("Seleccione una opcion: ");
        opcion = int.Parse(Console.ReadLine());

        switch (opcion)
        {
            case 1:
                Console.Write("Ingrese grados Celsius: ");
                valor = double.Parse(Console.ReadLine());
                resultado = (valor * 1.8) + 32;
                Console.WriteLine("Fahrenheit: " + resultado);
                break;

            case 2:
                Console.Write("Ingrese velocidad en km/h: ");
                valor = double.Parse(Console.ReadLine());
                resultado = valor / 3.6;
                Console.WriteLine("m/s: " + resultado);
                break;

            case 3:
                Console.Write("Ingrese cantidad en pesos: ");
                valor = double.Parse(Console.ReadLine());
                resultado = valor / DOLAR;
                Console.WriteLine("Dolares: $" + resultado);
                break;

            default:
                Console.WriteLine("Opcion no valida.");
                break;
        }
    }
}
