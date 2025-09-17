using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoBebidas
{
    public class Bebida
    {
        public int ID { get; set; }
        public string NombreBebida { get; set; }
        public string TipoBebida { get; set; } //alcohólica, azucarada, etc.
        public double PorcentajeAlcohol { get; set; }
        public decimal Precio { get; set; }

        // Constructor opcional para facilitar la creación de objetos
        public Bebida(int id, string nombre, string tipo, double alcohol, decimal precio)
        {
            ID = id;
            NombreBebida = nombre;
            TipoBebida = tipo;
            PorcentajeAlcohol = alcohol;
            Precio = precio;
        }
    }
}
