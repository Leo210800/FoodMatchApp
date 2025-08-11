using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodMatchBackend.Modelo.Response
{
    public class ResObtenerRestriccionesDieteticas
    {
        public bool Resultado { get; set; }
        public string Error { get; set; }
        public List<RestriccionDieteticaDTO> ListaDeRestriccionesDieteticas { get; set; } = new List<RestriccionDieteticaDTO>();
    }

    public class RestriccionDieteticaDTO
    {
        public int RestriccionID { get; set; }
        public string Nombre { get; set; }
    }
}
