using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodMatchBackend.Modelo.Response
{
    public class ResObtenerWishlists
    {
        public bool Resultado { get; set; }
        public string Error { get; set; }
        public List<WishlistDTO> ListaDeWishlists { get; set; } = new List<WishlistDTO>();
    }

    public class WishlistDTO
    {
        public int WishlistID { get; set; }
        public int UsuarioID { get; set; }
        public int ComidaID { get; set; }
    }
}
