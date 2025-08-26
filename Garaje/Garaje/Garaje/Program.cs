using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Garaje
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("numero del garaje: ");
            int num = int.Parse(Console.ReadLine());

            Console.Write("descripción del garaje: ");
            string desc = Console.ReadLine();

            Console.Write("capacidad del gareje: ");
            int capacidad = int.Parse(Console.ReadLine());

            Console.Write("espacios ocupados: ");
            int ocupados = int.Parse(Console.ReadLine());

            Garaje garaje1 = new Garaje(num, desc, capacidad, ocupados);

            Console.WriteLine($"\nEspacios disponibles: {garaje1.espaciosdisponibles()}");

            Console.Write("\n¿Cuántos espacios desea ocupar? ");

            int solicitados = int.Parse(Console.ReadLine());

            garaje1.actualizarespaciosocupados(solicitados);

     Console.ReadLine();

        }
    }
}