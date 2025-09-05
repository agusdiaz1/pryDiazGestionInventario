using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pryDiazGestionInventario
{
    public class Productos
    {
        public int Id { get; set; }
        public string codigo {  get; set; }
        public string nombre { get; set; }
        public string descripcion {  get; set; }
        public double precio { get; set; }
        public int stock { get; set; }

    }
}
