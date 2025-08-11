using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodMatchBackend.Modelo.Entidades
{
    public class Comida
    {
        public int ComidaID { get; set; }
        public string Nombre { get; set; }
        public string Tipo { get; set; }
        public string DetallesPreparacion { get; set; }
        public string LinkPedido { get; set; }
    }

}
