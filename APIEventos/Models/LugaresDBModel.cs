using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppFetchICA.Models
{
    public class LugaresDBModel
    {
        public int idSubzona { get; set; }
        public string subzona { get; set; }
        public string latitud { get; set; }
        public string longitud { get; set; }
        public string zona { get; set; }
        public string domicilio { get; set; }
        public string telefono { get; set; } = "1";
        public string lugar { get; set; }
        public int numeroFila { get; set; }
    }
}
