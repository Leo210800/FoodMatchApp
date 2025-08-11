using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodMatchBackend.Modelo.Response
{
    public class ResObtenerUsuarios
    {
        public bool Resultado { get; set; }
        public string Error { get; set; }
        public List<UsuarioDTO> ListaDeUsuarios { get; set; } = new List<UsuarioDTO>();
    }

    public class UsuarioDTO
    {
        public int UsuarioID { get; set; }
        public string Nombre { get; set; }
        public string Email { get; set; }
    }
}
