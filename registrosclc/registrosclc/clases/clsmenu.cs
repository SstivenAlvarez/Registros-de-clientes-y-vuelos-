using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace registrosclc.clases
{
    class clsmenu
    {
        public void listarOpciones()
        {


            string opciones = "0";

            do
            {
                Console.Clear();
                Console.WriteLine("Menu de registro:\n\nDigite el numero del registro que desea:\n" +
                    "\n1.- registrar clientes " +
                    "\n2.- registrar viajes " +
                    "\n0.- salir\n");
                opciones = Console.ReadLine();

                switch (opciones)
                {
                    case "1":
                        clases.regisclientes directoria = new clases.regisclientes();
                        directoria.AgregarDatos();
                        directoria.ImprimirDatos();
                        Console.ReadKey();
                        //Console.WriteLine("clientes");
                        //Console.ReadKey();
                        break;

                    case "2":
                        clases.regisviajes registro2 = new clases.regisviajes();
                        registro2.AgregarDatos();
                        registro2.ImprimirDatos();

                        Console.ReadKey();
                        break;

                }

            } while (opciones != "0");
        }

    }
}


