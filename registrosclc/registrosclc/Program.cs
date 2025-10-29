using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace registrosclc
{
    class Program
    {
        static void Main(string[] args)
        {
            int intento = 1;
            string clavedeingreso = "1";
            string clave;

            Console.WriteLine("BIENVENIDO");
            Console.WriteLine("     ");
            Console.WriteLine(" PRESENTADO POR: Meyerson Stiven Alvarez Castro");
            Console.WriteLine("     ");
            do
            {
                Console.WriteLine(" escriba 1 para para proceder al menu");
                clave = Console.ReadLine();
                if (clave == clavedeingreso)
                {
                    clases.clsmenu menu = new clases.clsmenu();
                    menu.listarOpciones();
                    //Console.WriteLine("INICIANDO");
                    break;
                }
                else
                {
                    intento++;
                    Console.WriteLine("error de inicio");
                }
            } while (intento <= 5);

            Console.ReadKey();

        }
    }
}
    
