using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TallerCsharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Escribir mensaje
            Console.WriteLine("Bienvenido a C#");

            //-- Definir Variables --
            int a, b, producto;

            //-- Entrada Datos -- 
            Console.WriteLine("Ingrese Primer Numero");
            //Guardar valor de la consola
            a = Convert.ToInt32(Console.ReadLine());
            //a = int.TryParse(Console.ReadLine()); //Boolean Trune o Falso 

            Console.WriteLine("Ingrese Segundo Numero");
            //Guardar valor de la consola
            b = Convert.ToInt32(Console.ReadLine());
            //a = int.TryParse(Console.ReadLine()); //Boolean Trune o Falso 

            //-- Proceso --
            producto = a * b;

            //-- Salida Datos --
            Console.WriteLine("El producto es: " + (producto+2));
            Console.WriteLine($"El producto de {a} * {b} = {producto}");

            //Detener pantalla para ,ostar el resultado
            Console.ReadKey();
           

        }
    }
}
