using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace registrosclc.clases
{
    class regisviajes
    {
        public regisviajes[] datos;
        public int registrados;
        public int cantidad;
        public string destino;
        public int valor;
        public regisviajes()
        {
            registrados = 0;
            cantidad = 200;
            datos = new regisviajes[cantidad];
        }
        public void AgregarDatos()
        {
            int i;
            string regis;
            Console.WriteLine("\nDigite la cantidad de clintes a registrar:  ");
            regis = Console.ReadLine();
            registrados = int.Parse(regis);

            for (i = 0; i < registrados; i++)
            {
                datos[i] = new regisviajes();

            }
            regisviajes registro = new regisviajes();
            for (i = 0; i < registrados; i++)
            {
                Console.Write("Ingrese el destino:   ");
                destino = Console.ReadLine();

                Console.Write("Ingrese el valor:   ");
                valor = int.Parse(Console.ReadLine());

                datos[i].destino = destino;
                datos[i].valor = valor;
            }
            Console.ReadKey();

        }
        public void ImprimirDatos()
        {
            int i;
            Console.WriteLine("\n\n\t\tImpresion de los registros\n");
            for (i = 0; i < registrados; i++)
            {
                Console.WriteLine("destino: " + datos[i].destino + "     valor: " + datos[i].valor);
            }
            Console.WriteLine("        ");
            Console.WriteLine("presione intro para regresar al menu");
            Console.ReadKey();
        }
    }
}

