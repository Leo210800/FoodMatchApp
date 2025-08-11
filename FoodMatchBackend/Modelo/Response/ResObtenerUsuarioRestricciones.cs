using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodMatchBackend.Modelo.Response
{
    public class ResObtenerUsuarioRestricciones
    {
        public bool Resultado { get; set; }
        public string Error { get; set; }
        public List<UsuarioRestriccionDTO> ListaDeUsuarioRestricciones { get; set; } = new List<UsuarioRestriccionDTO>();
    }

    public class UsuarioRestriccionDTO
    {
        public int UsuarioRestriccionID { get; set; }
        public int UsuarioID { get; set; }
        public int RestriccionID { get; set; }
    }
}
