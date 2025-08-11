using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodMatchBackend.Modelo.Entidades
{
    public class PreferenciaUsuario
    {
        public int UsuarioID { get; set; }
        public int ComidaID { get; set; }
        public bool LeGusta { get; set; }
    }

}
