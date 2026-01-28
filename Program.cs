using System;
using System.Xml;

namespace diasSemana
{
    class Program
    {
        static void main(string[] args)
        {
            Console.WriteLine("Este es un programa para los dias de la semana");
            Console.WriteLine("1 Lunes");
            Console.WriteLine("2 Martes");
            Console.WriteLine("3 Miercoles");
            Console.WriteLine("4 jueves");
            Console.WriteLine("5 Viernes");
            Console.WriteLine("6 Sabados");
            Console.WriteLine("7 Domingo");

            int option = int.Parse(Console.ReadLine());
            switch (option)
            {
                case 1: Console.WriteLine("Bienvenido a Lunes");
                    break;
                case 2:
                    Console.WriteLine("Bienvenido a Martes");
                    break;
                case 3:
                    Console.WriteLine("Bienvenido a Miercoles");
                    break;
                case 4:
                    Console.WriteLine("Bienvenido a Jueves");
                    break;
                case 5:
                    Console.WriteLine("Bienvenido a Viernes");
                    break;
                case 6:
                    Console.WriteLine("Bienvenido a Sabados");
                    break;
                case 7:
                    Console.WriteLine("Bienvenido a Domingo");
                    break;
                default:Console.WriteLine("Este dia no existe");
                    break;



            }


        }
    }
}
    