using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodMatchBackend.Modelo.Response
{
    public class ResAgregarComida
    {
        public bool Resultado { get; set; }
        public string Error { get; set; }
        public int? ComidaID { get; set; } // Puedes devolver el ID de la comida agregada si es necesario
    }
}
