using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppFetchICA.Models
{
    public class CategoryDBModel
    {
        public int? id_categoria { get; set; } = null;
        public string? nombre { get; set; }
        public string? descripcion { get; set; }
        public string? imagen { get; set; }
        public bool activo { get; set; }
        public DateTime? fecha { get; set; }

    }
}
