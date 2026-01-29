using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace pru1
{
    internal class Program
    {
        static void Main(string[] args)
        {
                Console.Write("Ingrese el primer número: ");
                double num1 = Convert.ToDouble(Console.ReadLine());

                Console.Write("Ingrese el segundo número: ");
                double num2 = Convert.ToDouble(Console.ReadLine());

                Console.WriteLine("Seleccione una operación:");
                Console.WriteLine("1 - Sumar");
                Console.WriteLine("2 - Restar");
                Console.WriteLine("3 - Multiplicar");
                Console.WriteLine("4 - Dividir");

                int opcion = Convert.ToInt32(Console.ReadLine());
                double resultado = 0;

                switch (opcion)
                {
                    case 1:
                        resultado = num1 + num2;
                        break;
                    case 2:
                        resultado = num1 - num2;
                        break;
                    case 3:
                        resultado = num1 * num2;
                        break;
                    case 4:
                        if (num2 != 0)
                            resultado = num1 / num2;
                        else
                        {
                            Console.WriteLine("Error: No se puede dividir entre cero.");
                            return;
                        }
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        return;
                }

                Console.WriteLine("El resultado es: " + resultado);
            }
        }


    }






   

