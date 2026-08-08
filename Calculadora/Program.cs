namespace Calculadora_ICanel
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Ejecutar();
           
        }

        static void MostrarMenu()
        {
            Console.Clear();
            Console.WriteLine("-------- CALCULADORA --------");
            Console.WriteLine();
            Console.WriteLine("Escriba el número de la opción que desea realizar");
            Console.WriteLine();
            Console.WriteLine(" 1. SUMA");
            Console.WriteLine(" 2. RESTA");
            Console.WriteLine(" 3. MULTIPLICACIÓN");
            Console.WriteLine(" 4. DIVISIÓN");
            Console.WriteLine(" 5. SALIR");
            Console.WriteLine();
        }

        static int SolicitarNumero(string texto)
        {
            int numero = 0;
            Console.Write(texto);
            numero = int.Parse(Console.ReadLine());
            return numero;
        }

        static void Ejecutar()
        {
            Calculadora calculadora = new Calculadora();
            int opcion = 0;

            do
            {
                MostrarMenu();
                opcion = SolicitarNumero("Seleccione opción: ");

                switch (opcion)
                {
                    case 1:
                        double a = SolicitarNumero("Ingrese el primer número: ");
                        double b = SolicitarNumero("Ingrese el segundo número: ");
                        double suma = calculadora.Sumar(a, b);
                        Console.WriteLine("El resultado de la suma es: " + suma);
                        Console.WriteLine();
                        Console.WriteLine("Presione una tecla para continuar...");
                        Console.ReadKey();
                        break;


                    case 5:
                        Environment.Exit(0);
                        break;
                }

            } while (opcion <= 5);

        }
    }
}
