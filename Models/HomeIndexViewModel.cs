using System.Collections.Generic;

namespace SaiyaGymWeb.Models
{
    public class HomeIndexViewModel
    {
        public IEnumerable<Maquina> Maquinas { get; set; }
        public IEnumerable<Producto> Productos { get; set; }
    }
}
