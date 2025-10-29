using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace registrosclc.clases
{
    class regisclientes
    {
        public regisclientes[] datos;
        public int registrados;
        public int cantidad;
        public int identificacion;
        public int habitacion;
        public regisclientes()
        {
            registrados = 0;
            cantidad = 200;
            datos = new regisclientes[cantidad];
        }
        public void AgregarDatos()
        {
            int i;
            string regis;
            Console.WriteLine("\nDigite la cantidad de clientes a registrar:  ");
            regis = Console.ReadLine();
            registrados = int.Parse(regis);

            for (i=0;i<registrados;i++)
            {
                datos[i] = new regisclientes();
 
            }
            regisclientes registro = new regisclientes();
            for (i=0;i<registrados;i++)
            {
                Console.Write("Ingrese la identificacion:   ");
                identificacion = int.Parse(Console.ReadLine());

                Console.Write("Ingrese la habitacion:   ");
                habitacion = int.Parse(Console.ReadLine());

                datos[i].identificacion = identificacion;
                datos[i].habitacion = habitacion;
            }
            Console.ReadKey();
           
        }
        public void ImprimirDatos()
        {
            int i;
            Console.WriteLine("\n\n\t\tImpresion de los registros\n");
            for (i = 0; i < registrados; i++)
            {
                Console.WriteLine("identificacion: "+datos[i].identificacion +"     habitacion: "+ datos[i].habitacion);
               
            }
            Console.WriteLine("        ");
            Console.WriteLine("presione intro para regresar al menu");
            Console.ReadKey();
        }
    }
}