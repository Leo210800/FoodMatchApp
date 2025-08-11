using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodMatchBackend.Modelo.Entidades
{
    public class Wishlist
    {
        public int WishlistID { get; set; }
        public int UsuarioID { get; set; }
        public int ComidaID { get; set; }
    }

}
