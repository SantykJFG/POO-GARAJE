using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace Garaje
{
    public class Garaje
    {
        private int numeroGaraje { get; set; }
        private string descripcion { get; set; }
        private int capacidadespacios { get; set; }
        private int espaciosocupados { get; set; }
        public Garaje(int numeroGaraje, string descripcion, int capacidadespacios, int espaciosocupados)
        {
            this.numeroGaraje = numeroGaraje;
            this.descripcion = descripcion;
            this.capacidadespacios = capacidadespacios;
            this.espaciosocupados = espaciosocupados;
        }
        public int espaciosdisponibles()
        {
            return capacidadespacios - espaciosocupados;
        }

        public void actualizarespaciosocupados(int solicitado)
        {
            if (espaciosocupados + solicitado <= capacidadespacios)
            {
                espaciosocupados += solicitado;
                Console.WriteLine($"ocupados {solicitado} espacios y ahora hay {espaciosocupados} ocupados");
            }
            else
            {
                Console.WriteLine("No hay espacios disponibles");
            }
        }
    }
}