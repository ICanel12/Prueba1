using System;
using System.Collections.Generic;
using System.Text;

namespace Calculadora_ICanel
{
    internal class Calculadora
    {
        // Método que me permite sumar dos números
        public double Sumar (double a, double b) 
        {
            return a + b;
        }


        public double Restar (double a, double b)
        {
            return a - b;
        }

        public double Multiplicar (double a, double b)
        {
            return a * b;
        }

        public double Dividir (double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("Error: No se puede dividir entre cero");
                return 0;
            }else
            {
                return a / b;
            }
            
        }

    }
}
