using FoodMatchBackend.Modelo.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoodMatchBackend.Modelo.Request
{
    public class ReqAgregarComida
    {
        public Comida Comida { get; set; }
    }
}
