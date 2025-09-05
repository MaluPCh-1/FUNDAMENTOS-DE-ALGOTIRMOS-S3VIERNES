using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SEMANA1_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ejerc1(); //Luego lo declaras (SEGUNDO PASO)
            Console.ReadKey(); //Realizando detenimiento de consola
        }

        static void ejerc1() //Para hacer mas ejercicios en un mismo programa sin crear nada mas. (PRIMER PASO)
        {
            string nombre, carrera;

            Console.WriteLine("Ingrese su nombre");
            nombre = Console.ReadLine();
            Console.WriteLine("Ingrese su carrera");
            carrera = Console.ReadLine();

            Console.WriteLine($"{nombre}, bienvenido al curso FA de {carrera}");

        }

        static void ejerc2()
        {
            Console.WriteLine("\"Marilu\"");
        }

    }
}
