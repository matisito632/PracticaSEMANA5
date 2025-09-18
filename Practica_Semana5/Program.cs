using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;





namespace Practica_Semana5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ejer1();
            ejer2();
            Console.ReadKey();
        }

        static void ejer1()
        {
            Console.WriteLine("\n +Ejercicio 1+: Cálculo de precio con descuento ---");

            Console.Write(" Ingrese el precio del producto: ");
            double precio = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("\n Seleccione el tipo de descuento:");
            Console.WriteLine("1 = Estudiante (10%)");
            Console.WriteLine("2 = Empleado (15%)");
            Console.WriteLine("3 = Cliente frecuente (20%)");
            Console.Write(" Ingrese el número de opción: ");
            int codigo = Convert.ToInt32(Console.ReadLine());

            double descuento = 0;

            if (codigo == 1)
            {
                descuento = 0.10;
                Console.WriteLine(" Se aplicará un descuento de 10% (Estudiante).");
            }
            else if (codigo == 2)
            {
                descuento = 0.15;
                Console.WriteLine(" Se aplicará un descuento de 15% (Empleado).");
            }
            else if (codigo == 3)
            {
                descuento = 0.20;
                Console.WriteLine(" Se aplicará un descuento de 20% (Cliente frecuente).");
            }
            else
            {
                Console.WriteLine(" Código inválido. No se aplicará descuento.");
            }

            double precioFinal = precio - (precio * descuento);

            if (precio > 500)
            {
                Console.WriteLine(" ¡Felicidades! Por superar los $500, obtienes un 5% adicional.");
                precioFinal -= precioFinal * 0.05;
            }

            Console.WriteLine("\n--------------------------------------------------");
            Console.WriteLine($" El precio final de tu compra es: {precioFinal:F2}");
            Console.WriteLine(" ¡Gracias por tu compra! Vuelve pronto ");
        }

        static void ejer2()
        {
            Console.WriteLine("\n +Ejercicio 2+: Evaluación de nota ---");
            Console.Write("Ingrese una nota (0-20): ");
            int nota = Convert.ToInt32(Console.ReadLine());

            if (nota < 0 || nota > 20)
            {
                Console.WriteLine(" Error: La nota debe estar entre 0 y 20.");
                return;
            }

            switch (nota)
            {
                case int n when (n >= 0 && n <= 10):
                    Console.WriteLine(" Desaprobado");
                    break;
                case int n when (n >= 11 && n <= 13):
                    Console.WriteLine(" Regular");
                    break;
                case int n when (n >= 14 && n <= 17):
                    Console.WriteLine(" Bueno");
                    break;
                case int n when (n >= 18 && n <= 20):
                    Console.WriteLine(" Excelente");
                    break;
            }

            if (nota >= 14 && nota % 2 == 0)
                Console.WriteLine(" Buen desempeño con nota par");

            if (nota < 11 && nota % 2 != 0)
                Console.WriteLine(" Necesita reforzar");

            double raiz = Math.Sqrt(nota);
            double cubo = Math.Pow(nota, 3);

            Console.WriteLine($" Raíz cuadrada: {raiz:F1}");
            Console.WriteLine($" Potencia al cubo: {cubo}");

        }
    }
}
    